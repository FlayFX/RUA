using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace Porto
{
    // Transport de développement, limité au PC local. Le client ne fournit jamais de solde.
    // Un double clic ne vise que la même ligne et le même mode de remise.
    public struct PurchaseGuard
    {
        float until;
        int kind, mode;
        public bool Repeats(int product,int delivery,float time)
            => time<until && product==kind && delivery==mode;
        public void Remember(int product,int delivery,float time)
        {
            kind=product;mode=delivery;until=time+.4f;
        }
    }
    [Serializable] public sealed class Request
    {
        public string verb, text;
        public int a,b,c,number;
        public float angle;
        public Vector3 point;
        public List<Decal> decals;
    }
    [Serializable] public sealed class Presence
    {
        public string id;
        public bool asleep, seated, crouched;
        // Zéro pour la main vide, puis les neuf touches du joueur. Jamais enregistré sur disque.
        public int pocket;
    }
    [Serializable] public sealed class Snapshot
    {
        public World world;
        public List<Presence> online;
        public string note;
        public int sequence, ticket;
    }
    public sealed class LocalParty : IDisposable
    {
        readonly int port;
        // Un lecteur historique (port 43872) ne connaît ni la gare ni le sac à 18 cases.
        // Les portes de visite comportent quatre transitions depuis les séjours T2.
        internal const int Protocol=4; // Catalogue des Serres, objets 10 à 14.
        public LocalParty(int localPort=43875) { port=localPort; }
        public sealed class Peer
        {
            readonly TcpClient client;
            readonly byte[] buf=new byte[131072];
            int end;
            public string id;
            public int last;
            public PurchaseGuard purchases;
            public Peer(TcpClient c) { client=c; c.NoDelay=true; c.SendTimeout=125; c.ReceiveTimeout=125; }
            public void Close() => client.Close();
            public void Send(object data)
            {
                byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(data)+"\n");
                if(bytes.Length>=buf.Length) throw new InvalidOperationException();
                client.GetStream().Write(bytes,0,bytes.Length);
            }
            public void Read(Action<string> process)
            {
                if(client.Client.Poll(0,SelectMode.SelectRead) && client.Available==0) throw new SocketException();
                if(client.Available==0) return;
                int count=client.GetStream().Read(buf,end,Math.Min(client.Available,buf.Length-end));
                if(count==0) throw new SocketException();
                int offset=0,frames=0;
                end+=count;
                for(int i=0;i<end;i++) if(buf[i]==10)
                {
                    if(++frames>64) throw new InvalidOperationException();
                    process(Encoding.UTF8.GetString(buf,offset,i-offset)); offset=i+1;
                }
                if(offset>0) { Buffer.BlockCopy(buf,offset,buf,0,end-offset); end-=offset; }
                if(end>=buf.Length) throw new InvalidOperationException();
            }
        }
        TcpListener listener;
        Peer server;
        readonly List<Peer> guests=new List<Peer>();
        public bool Hosting => listener!=null;
        public bool Visiting => server!=null;
        public void Host()
        {
            var l=new TcpListener(IPAddress.Loopback,port);
            l.Start(4); listener=l;
        }
        public void Connect(string id)
        {
            var c=new TcpClient();
            try {
                c.Connect(IPAddress.Loopback,port);
                server=new Peer(c);
                Send(new Request {verb="join",a=Protocol,text=id});
            } catch { c.Close(); server=null; throw; }
        }
        public void Send(Request r) => server.Send(r);
        public void Tick(Action<Peer,Request> command, Action<Snapshot> sync,Action<string> left,Snapshot state)
        {
            if(server!=null) server.Read(s=>sync(JsonUtility.FromJson<Snapshot>(s)));
            if(listener==null) return;
            if(listener.Pending())
            {
                var c=listener.AcceptTcpClient();
                if(guests.Count>=3) c.Close(); else guests.Add(new Peer(c));
            }
            for(int j=guests.Count-1;j>=0;j--)
            {
                var peer=guests[j];
                try
                {
                    peer.Read(s=>command(peer,JsonUtility.FromJson<Request>(s)));
                    if(peer.id!=null && state!=null) peer.Send(state);
                }
                catch(Exception ex)
                {
                    Debug.Log("Départ local • "+ex.Message);
                    guests.RemoveAt(j);
                    peer.Close(); if(peer.id!=null) left(peer.id);
                }
            }
        }
        public void Dispose()
        {
            foreach(var peer in guests) peer.Close();
            guests.Clear();
            server?.Close(); server=null;
            listener?.Stop(); listener=null;
        }
    }
}
