using System.Runtime.InteropServices;

namespace RustCpfWinUI;

internal static class NativeCore
{
    private const string DllName = "rust_cpf_core.dll";

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int cpf_init();

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int cpf_is_initialized();

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern nint cpf_process(nint input);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void cpf_free_string(nint s);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern nint cpf_version();

    public static void Init()
    {
        cpf_init();
    }

    public static bool IsInitialized => cpf_is_initialized() != 0;

    public static string Process(string input)
    {
        var inputPtr = Marshal.StringToCoTaskMemAnsi(input);
        var resultPtr = cpf_process(inputPtr);
        Marshal.FreeCoTaskMem(inputPtr);

        var result = Marshal.PtrToStringAnsi(resultPtr) ?? string.Empty;
        cpf_free_string(resultPtr);
        return result;
    }

    public static string GetVersion()
    {
        var ptr = cpf_version();
        var version = Marshal.PtrToStringAnsi(ptr) ?? "unknown";
        cpf_free_string(ptr);
        return version;
    }
}
