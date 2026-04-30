using System.Diagnostics.CodeAnalysis;

namespace BitManipulation.UI;

/// <summary>
/// Console 互動共用工具：整數讀取、是否退出辨識、二進位視覺化。
/// </summary>
[ExcludeFromCodeCoverage]
internal static class ConsoleHelper
{
    /// <summary>使用者輸入退回上一層或結束程式的關鍵字。</summary>
    public static readonly string[] ExitKeywords = ["q", "Q", "exit"];

    /// <summary>
    /// 讀取一行輸入（Trim 後）。若輸入結束（Ctrl+D / Ctrl+Z）則回傳 <see cref="ExitKeywords"/> 的首個值。
    /// </summary>
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        return line?.Trim() ?? ExitKeywords[0];
    }

    /// <summary>判斷輸入是否為退出指令。</summary>
    public static bool IsExitCommand(string input) =>
        input.Equals("q", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("exit", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 反覆提示輸入直至取得有效 <see cref="int"/>，或使用者輸入退出指令。
    /// </summary>
    /// <returns>解析後的整數；若使用者退出則回傳 <see langword="null"/>。</returns>
    public static int? ReadInt32(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt);
            if (IsExitCommand(input))
            {
                return null;
            }

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            if (long.TryParse(input, out _))
            {
                Console.WriteLine("超出 Int32 範圍，請重新輸入。");
                continue;
            }

            Console.WriteLine("請輸入有效整數。");
        }
    }

    /// <summary>
    /// 反覆提示輸入直至取得 [0, 31] 範圍的位移量，或使用者退出。
    /// </summary>
    public static int? ReadShiftCount(string prompt)
    {
        while (true)
        {
            int? value = ReadInt32(prompt);
            if (value is null)
            {
                return null;
            }

            if (value is >= 0 and < 32)
            {
                return value;
            }

            Console.WriteLine("位移量需介於 0–31。");
        }
    }

    /// <summary>
    /// 讀取一組以空白或逗號分隔的整數陣列。
    /// </summary>
    /// <returns>解析後的陣列；使用者退出則回傳 <see langword="null"/>。</returns>
    public static int[]? ReadInt32Array(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt);
            if (IsExitCommand(input))
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("請輸入至少一個整數。");
                continue;
            }

            string[] parts = input.Split([' ', ',', '\t'], StringSplitOptions.RemoveEmptyEntries);
            int[] result = new int[parts.Length];
            bool ok = true;
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out result[i]))
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
            {
                return result;
            }

            Console.WriteLine("輸入含有非有效整數的元素，請重新輸入。");
        }
    }

    /// <summary>顯示分隔線，方便輸出視覺化。</summary>
    public static void WriteSeparator() =>
        Console.WriteLine(new string('-', 44));

    /// <summary>暫停等待使用者按 Enter。</summary>
    public static void PressEnterToContinue()
    {
        Console.WriteLine();
        Console.Write("按 Enter 返回...");
        Console.ReadLine();
    }
}
