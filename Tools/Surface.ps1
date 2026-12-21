param([ValidateSet("Windows","Preview","Atelier")][string]$Player="Windows", [ValidateSet("ruaCheck","ruaBench","ruaArt","ruaStation","ruaVille","ruaFut","ruaSerres")][string]$Role="ruaCheck", [ValidatePattern('^\d{3,4} \d{3,4}$')][string]$Size="1440 810", [int]$Timeout=120, [ValidateSet("Auto","D3D11","D3D12")][string]$Graphics="D3D11")
$ErrorActionPreference="Stop"
if($Role -eq 'ruaBench' -and !$PSBoundParameters.ContainsKey('Timeout')){$Timeout=240}
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$exe=(Resolve-Path -LiteralPath (Join-Path $project "Builds/$Player/RUA.exe")).Path
$log=Join-Path $project "Logs/$Role.log"
$w,$h=$Size.Split(' ')
$api=if($Graphics -eq "Auto"){""}else{"-force-"+$Graphics.ToLowerInvariant()}
$cmd="""$exe"" -$Role $api -screen-width $w -screen-height $h -screen-fullscreen 0 -logFile ""$log"""
# Bureau de rendu hors écran, isolé de l'écran et des entrées de l'utilisateur.
# Le lecteur a ainsi une surface de dessin pour le HUD même en session distante.
Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
using System.ComponentModel;
public static class RuaSurface {
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct Startup {
        internal int cb;
        internal string reserved,desktop,title;
        internal int x,y,cx,cy,cols,rows,fill,flags;
        internal short show,cbReserved;
        internal IntPtr bytes,input,output,error;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Info { internal IntPtr process,thread; internal int id,tid; }
    [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern IntPtr CreateDesktop(string name,string device, IntPtr mode,int flags,int access,IntPtr attrib);
    [DllImport("user32.dll")] static extern bool CloseDesktop(IntPtr desktop);
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern bool CreateProcess(string exe,StringBuilder cmd,IntPtr pa,IntPtr ta,bool handles,int flags,IntPtr env,string cwd,ref Startup si,out Info pi);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll")] static extern int WaitForSingleObject(IntPtr process,int timeout);
    [DllImport("kernel32.dll")] static extern bool GetExitCodeProcess(IntPtr process,out int result);
    [DllImport("kernel32.dll")] static extern bool TerminateProcess(IntPtr process,int result);
    public static int Render(string exe, string command, string folder, int timeout) {
        string tag="RUA_Test_"+Guid.NewGuid().ToString("N");
        IntPtr d=CreateDesktop(tag,null,IntPtr.Zero,0,0x00C3,IntPtr.Zero);
        if (d==IntPtr.Zero) throw new Win32Exception();
        try {
            Startup si=new Startup();
            si.cb=Marshal.SizeOf(typeof(Startup));
            si.desktop=tag;
            Info info;
            if(!CreateProcess(exe,new StringBuilder(command),IntPtr.Zero,IntPtr.Zero,false,0,IntPtr.Zero,folder,ref si,out info))
                throw new Win32Exception();
            CloseHandle(info.thread);
            try {
                if(WaitForSingleObject(info.process,timeout)!=0) {TerminateProcess(info.process,3);return 3;}
                int result;
                if(!GetExitCodeProcess(info.process,out result))throw new Win32Exception();
                return result;
            }
            finally {CloseHandle(info.process);}
        }
        finally {CloseDesktop(d);}
    }
}
"@
$result=[RuaSurface]::Render($exe,$cmd,(Split-Path $exe),1000*$Timeout)
Write-Output "RUA exit $result"
Get-Content $log |Select-String 'Exception|Error|Render|Version:\s*Direct3D|RUA_CAPTURE|RUA_ROUTE|RUA_FAIL|Capture hors' | Select-Object -First 28 | ForEach-Object Line
if($result -ne 0){throw "Echec du rendu de test."}
if($Role -in @("ruaVille","ruaStation")) {
    $end=if($Role -eq "ruaVille"){"RUA_VILLE_OK"}else{"RUA_STATION_OK"}
    if(!(Select-String -LiteralPath $log -Pattern $end -Quiet) -or (Select-String -LiteralPath $log -Pattern "RUA_FAIL|RUA_SAVE_ERROR|RUA_WALK_BLOCKED|Unhandled Exception" -Quiet)){
        throw "Controle incomplet : $Role"
    }
}
