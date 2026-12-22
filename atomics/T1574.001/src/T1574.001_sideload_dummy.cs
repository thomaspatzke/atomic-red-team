// Atomic Red Team - T1574.001 (Hijack Execution Flow: DLL Side-Loading)
//
// Harmless dummy module. It does NOTHING: no files, no network, no registry, no process
// creation, no side effects of any kind. Its only purpose is to be *loaded* under an
// attacker-controlled name/path so that an image-load event (Sysmon Event ID 7) is produced,
// which is what the DLL side-loading detection rules look for.
//
// It is compiled as an unsigned .NET assembly with csc.exe (ships with the .NET Framework,
// so no Visual Studio / C compiler is required). The same compiled file is copied under the
// various DLL names the tests need (log.dll, 7za.dll, dbghelp.dll, appwiz.cpl, ...).
// It must be built for x64: LoadLibrary rejects an "any CPU" assembly in a 64-bit process.
//
// Build (done automatically by the tests' prereq step):
//   csc.exe /nologo /platform:x64 /target:library /out:AtomicDummy_x64.dll T1574.001_sideload_dummy.cs
//
using System.Reflection;

[assembly: AssemblyTitle("AtomicDummyModule")]
[assembly: AssemblyProduct("Atomic Red Team T1574.001 Dummy Module")]
[assembly: AssemblyCompany("Atomic Red Team")]
[assembly: AssemblyDescription("Harmless placeholder module used only to generate image-load telemetry for DLL side-loading detection tests")]

namespace AtomicRedTeam
{
    // Deliberately inert. Loading the module maps its image (that is all the tests need).
    public static class DummyModule
    {
        public static int Ping()
        {
            return 0;
        }
    }
}
