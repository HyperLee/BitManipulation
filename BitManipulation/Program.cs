using System.Diagnostics.CodeAnalysis;
using BitManipulation.UI;

namespace BitManipulation;

[ExcludeFromCodeCoverage]
internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            MenuRunner.Run();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"未預期的錯誤：{ex.Message}");
            return 1;
        }
    }
}

