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
// The module is loaded with the native LoadLibraryW only, because that maps it as an image and
// produces the image-load event (Sysmon Event ID 7). A managed Assembly.LoadFrom does not map an
// IL-only assembly as an image, so it would hide the problem that no event is produced. Loader and
// module must have the same bitness, both are built for x64.
//
// Build (done automatically by the tests' prereq step):
//   csc.exe /nologo /platform:x64 /target:exe /out:AtomicLoader_x64.exe T1574.001_sideload_loader.cs
//
using System;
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
        IntPtr handle = LoadLibraryW(module);
        if (handle == IntPtr.Zero)
        {
            Console.Error.WriteLine("[-] LoadLibrary failed for " + module + ", Windows error " + Marshal.GetLastWin32Error());
            return 1;
        }

        Console.WriteLine("[+] loaded: " + module);
        return 0;
    }
}
