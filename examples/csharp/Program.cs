using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanXML v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleanxml/cleanxml-sdk-1.0.0.zip
class Program
{
    [DllImport("cleanxml_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cleanxml_xpath_json([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "order.xml");
        Console.WriteLine("CleanXML v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleanxml/manual.html");
    }
}
