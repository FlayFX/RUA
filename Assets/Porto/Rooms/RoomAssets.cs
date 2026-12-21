using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    // One owner per district. Reused meshes survive moving/deleting an inventory item.
    internal sealed class RoomAssets : MonoBehaviour
    {
        public Material surface, glass;
        internal Mesh loose;
        internal MarketBrand market;
        readonly Dictionary<int, Material> lettering = new();
        Shader signShader;
        Texture2D glow;
        public readonly Mesh[] items = new Mesh[World.Names.Length];
        readonly List<Object> owned = new();
        readonly Dictionary<int, Vector2> pigments = new();
        internal const int Tile = 96, Side = 20;
        Texture2D atlas;

        public T Keep<T>(T resource) where T : Object
        {
            owned.Add(resource);
            return resource;
        }

        public void Begin()
        {
            atlas = Keep(new Texture2D(Tile * Side, Tile * Side, TextureFormat.RGBA32, 5, false));
            glow = Keep(new Texture2D(Side, Side, TextureFormat.RGBA32, false));
            glow.filterMode = FilterMode.Point;
            glow.name = "Porto · éclairage";
            atlas.name = "Porto · plâtre, bois et tissus";
            var lit = Resources.Load<Material>("Glow");
            surface = Keep(lit ? new Material(lit) : new Material(Shader.Find("Universal Render Pipeline/Lit")));
            surface.EnableKeyword("_EMISSION");
            surface.SetTexture("_EmissionMap", glow);
            surface.SetColor("_EmissionColor", Color.white * .95f);
            var pane = Resources.Load<Material>("Glass");
            if (pane)
            {
                glass = Keep(new Material(pane));
                glass.SetColor("_BaseColor", new Color(.54f, .78f, .87f, .106f));
                glass.SetFloat("_Smoothness", .79f);
            }
            signShader = Resources.Load<Shader>("Enseigne");
            market = new MarketBrand(this, signShader);
            Font.textureRebuilt += RefreshFont;
            surface.name = "Porto · intérieurs";
            surface.SetTexture("_BaseMap", atlas);
            surface.SetFloat("_Smoothness", ArtPass.Level == 0 ? .22f : .16f - ArtPass.Level * .02f);
        }

        public void Finish()
        {
            atlas.Apply(true, true);
            glow.Apply(false, true);
        }

        // Each tone receives a little texture. Reserve a gutter to prevent colour bleed at distance.
        public Vector2 Pigment(int key)
        {
            key = Rooms.RoomTone(key) | (key & Rooms.Grain);
            if (pigments.TryGetValue(key, out Vector2 uv)) return uv;
            if(pigments.Count>=Side*Side)throw new System.InvalidOperationException("Nuancier des intérieurs rempli");
            int x = pigments.Count % Side * Tile, y = pigments.Count / Side * Tile;
            var rgb = new Color32((byte)(key >> 16), (byte)(key >> 8), (byte)key, 255);
            var pixels = new Color32[Tile * Tile];
            RoomSurface.Paint(key, rgb, pixels);
            atlas.SetPixels32(x, y, Tile, Tile, pixels);
            glow.SetPixel(x / Tile, y / Tile, (key & Rooms.Glow) != 0 ? (Color)rgb : Color.black);
            uv = new Vector2(x + Tile * .5f, y + Tile * .5f) / (Tile * Side);
            pigments.Add(key, uv);
            return uv;
        }

        // The font atlas stores glyph coverage in alpha. Its RGB is black on some players.
        public Material Letters(Font font, int color)
        {
            if (!signShader) return font.material;
            if (!lettering.TryGetValue(color, out var ink))
            {
                ink = Keep(new Material(signShader));
                ink.SetColor("_Ink", new Color32((byte)(color >> 16), (byte)(color >> 8), (byte)color, 255));
                ink.mainTexture = font.material.mainTexture;
                lettering.Add(color, ink);
            }
            return ink;
        }

        void RefreshFont(Font font)
        {
            if (font != GameType.Bold) return;
            foreach (var ink in lettering.Values) ink.mainTexture = font.material.mainTexture;
        }

        void OnDestroy()
        {
            Font.textureRebuilt -= RefreshFont;
            foreach (var asset in owned)
                if (asset) Destroy(asset);
        }
    }
}
