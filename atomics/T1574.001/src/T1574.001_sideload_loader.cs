// Atomic Red Team - T1574.001 (Hijack Execution Flow: DLL Side-Loading)
//
// Minimal, harmless loader. It loads the module whose path is given on the command line and
// then exits. It does NOTHING else - no files, no network, no registry, no child processes.
//
// A copy of this program is renamed to impersonate the legitimate program each test needs
// (e.g. arubanetsvc.exe, fxssvc.exe, vmmap.exe, SystemResetPlatform.exe). The rename only
// changes the file name/path the OS records as the loading image; the program's behaviour is
// unchanged (load the given module, exit). This is the "dummy executable that impersonates the
// expected program" the test design calls for.
//
// It first tries a native LoadLibraryW (so real signed system DLLs load normally); if that
// returns NULL (e.g. for the managed dummy module) it falls back to a managed Assembly.LoadFrom.
// Either way an image-load (Sysmon Event ID 7) event is produced for the loaded module.
//
// Build (done automatically by the tests' prereq step):
//   csc.exe /nologo /target:exe /out:AtomicLoader.exe T1574.001_sideload_loader.cs
//
using System;
using System.Reflection;
using System.Runtime.InteropServices;

internal static class AtomicLoader
{
    [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryW(string lpLibFileName);

    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: <loader>.exe <path-to-module>");
            return 2;
        }

        string module = args[0];
        IntPtr handle = LoadLibraryW(module);   // native load (real system DLLs load here)
        if (handle == IntPtr.Zero)
        {
            // Managed dummy module (or anything the native loader rejects): load it into the
            // process via the CLR so the image-load event is still emitted.
            try { Assembly.LoadFrom(module); }
            catch (Exception ex) { Console.Error.WriteLine("load fallback failed: " + ex.Message); }
        }

        Console.WriteLine("[+] load attempted for: " + module);
        return 0;
    }
}
