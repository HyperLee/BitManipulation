using System.Diagnostics.CodeAnalysis;
using BitManipulation.Algorithms;
using BitManipulation.Core;
using BitManipulation.LeetCode;

namespace BitManipulation.UI;

/// <summary>
/// 主選單分派器：依規格 §6 提供互動 Console UI。
/// </summary>
[ExcludeFromCodeCoverage]
internal static class MenuRunner
{
    /// <summary>進入主選單迴圈，直到使用者選擇離開。</summary>
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("  BitManipulation 位元運算示範");
            Console.WriteLine("============================================");
            Console.WriteLine("  [1] 核心運算子（Bitwise Operators）");
            Console.WriteLine("  [2] 實戰技巧（Bit Tricks）");
            Console.WriteLine("  [3] 進階演算法（Advanced Algorithms）");
            Console.WriteLine("  [4] LeetCode 題集");
            Console.WriteLine("  [0] 離開");
            Console.WriteLine("--------------------------------------------");
            string input = ConsoleHelper.ReadLine("請選擇：");

            switch (input)
            {
                case "0":
                case "q":
                case "Q":
                case "exit":
                    Console.WriteLine("Goodbye");
                    return;
                case "1":
                    RunBitwiseOperatorsMenu();
                    break;
                case "2":
                    RunBitTricksMenu();
                    break;
                case "3":
                    RunAdvancedAlgorithmsMenu();
                    break;
                case "4":
                    RunLeetCodeMenu();
                    break;
                default:
                    Console.WriteLine("無此選項");
                    ConsoleHelper.PressEnterToContinue();
                    break;
            }
        }
    }

    private static void RunBitwiseOperatorsMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("[ 核心運算子 ]");
            Console.WriteLine("  [1] AND (a & b)");
            Console.WriteLine("  [2] OR  (a | b)");
            Console.WriteLine("  [3] XOR (a ^ b)");
            Console.WriteLine("  [4] NOT (~a)");
            Console.WriteLine("  [5] LeftShift (a << n)");
            Console.WriteLine("  [6] ArithmeticRightShift (a >> n)");
            Console.WriteLine("  [7] LogicalRightShift (a >>> n)");
            Console.WriteLine("  [0] 返回");
            string input = ConsoleHelper.ReadLine("請選擇：");
            if (input is "0" || ConsoleHelper.IsExitCommand(input))
            {
                return;
            }

            switch (input)
            {
                case "1": DoBinary("AND", BitwiseOperators.And); break;
                case "2": DoBinary("OR", BitwiseOperators.Or); break;
                case "3": DoBinary("XOR", BitwiseOperators.Xor); break;
                case "4": DoUnary("NOT", BitwiseOperators.Not); break;
                case "5": DoShift("LeftShift", BitwiseOperators.LeftShift); break;
                case "6": DoShift("ArithmeticRightShift", BitwiseOperators.ArithmeticRightShift); break;
                case "7": DoShift("LogicalRightShift", BitwiseOperators.LogicalRightShift); break;
                default: Console.WriteLine("無此選項"); ConsoleHelper.PressEnterToContinue(); break;
            }
        }
    }

    private static void DoBinary(string name, Func<int, int, int> op)
    {
        int? a = ConsoleHelper.ReadInt32("a = ");
        if (a is null) { return; }

        int? b = ConsoleHelper.ReadInt32("b = ");
        if (b is null) { return; }

        int r = op(a.Value, b.Value);
        ConsoleHelper.WriteSeparator();
        Console.WriteLine($"a    = {BitwiseOperators.ToBinaryString(a.Value)} ({a.Value})");
        Console.WriteLine($"b    = {BitwiseOperators.ToBinaryString(b.Value)} ({b.Value})");
        Console.WriteLine($"{name,-4} = {BitwiseOperators.ToBinaryString(r)} ({r})");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void DoUnary(string name, Func<int, int> op)
    {
        int? a = ConsoleHelper.ReadInt32("a = ");
        if (a is null) { return; }

        int r = op(a.Value);
        ConsoleHelper.WriteSeparator();
        Console.WriteLine($"a    = {BitwiseOperators.ToBinaryString(a.Value)} ({a.Value})");
        Console.WriteLine($"{name,-4} = {BitwiseOperators.ToBinaryString(r)} ({r})");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void DoShift(string name, Func<int, int, int> op)
    {
        int? a = ConsoleHelper.ReadInt32("a = ");
        if (a is null) { return; }

        int? n = ConsoleHelper.ReadShiftCount("n (0-31) = ");
        if (n is null) { return; }

        int r = op(a.Value, n.Value);
        ConsoleHelper.WriteSeparator();
        Console.WriteLine($"a      = {BitwiseOperators.ToBinaryString(a.Value)} ({a.Value})");
        Console.WriteLine($"{name} = {BitwiseOperators.ToBinaryString(r)} ({r})");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void RunBitTricksMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("[ 實戰技巧 ]");
            Console.WriteLine("  [1] IsOdd");
            Console.WriteLine("  [2] IsPowerOfTwo");
            Console.WriteLine("  [3] Swap");
            Console.WriteLine("  [4] HammingWeight");
            Console.WriteLine("  [5] SetBit");
            Console.WriteLine("  [6] ClearBit");
            Console.WriteLine("  [7] ToggleBit");
            Console.WriteLine("  [8] GetBit");
            Console.WriteLine("  [9] LowestSetBit");
            Console.WriteLine("  [10] ClearLowestSetBit");
            Console.WriteLine("  [0] 返回");
            string input = ConsoleHelper.ReadLine("請選擇：");
            if (input is "0" || ConsoleHelper.IsExitCommand(input))
            {
                return;
            }

            switch (input)
            {
                case "1": ShowResult(n => BitTricks.IsOdd(n).ToString()); break;
                case "2": ShowResult(n => BitTricks.IsPowerOfTwo(n).ToString()); break;
                case "3":
                    int? a = ConsoleHelper.ReadInt32("a = ");
                    if (a is null) { break; }
                    int? b = ConsoleHelper.ReadInt32("b = ");
                    if (b is null) { break; }
                    var (sa, sb) = BitTricks.Swap(a.Value, b.Value);
                    Console.WriteLine($"swapped: a = {sa}, b = {sb}");
                    ConsoleHelper.PressEnterToContinue();
                    break;
                case "4":
                    int? hw = ConsoleHelper.ReadInt32("n (uint, 將以 unchecked 轉型) = ");
                    if (hw is null) { break; }
                    Console.WriteLine($"HammingWeight = {BitTricks.HammingWeight(unchecked((uint)hw.Value))}");
                    ConsoleHelper.PressEnterToContinue();
                    break;
                case "5": ShowBitOp("SetBit", BitTricks.SetBit); break;
                case "6": ShowBitOp("ClearBit", BitTricks.ClearBit); break;
                case "7": ShowBitOp("ToggleBit", BitTricks.ToggleBit); break;
                case "8": ShowBitOpBool("GetBit", BitTricks.GetBit); break;
                case "9": ShowResult(n => BitwiseOperators.ToBinaryString(BitTricks.LowestSetBit(n))); break;
                case "10": ShowResult(n => BitwiseOperators.ToBinaryString(BitTricks.ClearLowestSetBit(n))); break;
                default: Console.WriteLine("無此選項"); ConsoleHelper.PressEnterToContinue(); break;
            }
        }
    }

    private static void ShowResult(Func<int, string> op)
    {
        int? n = ConsoleHelper.ReadInt32("n = ");
        if (n is null) { return; }

        Console.WriteLine($"binary = {BitwiseOperators.ToBinaryString(n.Value)}");
        Console.WriteLine($"result = {op(n.Value)}");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void ShowBitOp(string name, Func<int, int, int> op)
    {
        int? v = ConsoleHelper.ReadInt32("value = ");
        if (v is null) { return; }

        int? idx = ConsoleHelper.ReadShiftCount("index (0-31) = ");
        if (idx is null) { return; }

        int r = op(v.Value, idx.Value);
        Console.WriteLine($"input  = {BitwiseOperators.ToBinaryString(v.Value)}");
        Console.WriteLine($"{name} = {BitwiseOperators.ToBinaryString(r)} ({r})");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void ShowBitOpBool(string name, Func<int, int, bool> op)
    {
        int? v = ConsoleHelper.ReadInt32("value = ");
        if (v is null) { return; }

        int? idx = ConsoleHelper.ReadShiftCount("index (0-31) = ");
        if (idx is null) { return; }

        Console.WriteLine($"input  = {BitwiseOperators.ToBinaryString(v.Value)}");
        Console.WriteLine($"{name} = {op(v.Value, idx.Value)}");
        ConsoleHelper.PressEnterToContinue();
    }

    private static void RunAdvancedAlgorithmsMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("[ 進階演算法 ]");
            Console.WriteLine("  [1] SingleNumber I");
            Console.WriteLine("  [2] SingleNumber II");
            Console.WriteLine("  [3] SingleNumber III");
            Console.WriteLine("  [4] Subsets");
            Console.WriteLine("  [5] GrayCode");
            Console.WriteLine("  [6] Compress");
            Console.WriteLine("  [0] 返回");
            string input = ConsoleHelper.ReadLine("請選擇：");
            if (input is "0" || ConsoleHelper.IsExitCommand(input))
            {
                return;
            }

            try
            {
                switch (input)
                {
                    case "1":
                    {
                        int[]? arr = ConsoleHelper.ReadInt32Array("nums (空白分隔) = ");
                        if (arr is null) { break; }
                        Console.WriteLine($"SingleNumber = {AdvancedBitAlgorithms.SingleNumber(arr)}");
                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    case "2":
                    {
                        int[]? arr = ConsoleHelper.ReadInt32Array("nums (空白分隔) = ");
                        if (arr is null) { break; }
                        Console.WriteLine($"SingleNumberII = {AdvancedBitAlgorithms.SingleNumberII(arr)}");
                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    case "3":
                    {
                        int[]? arr = ConsoleHelper.ReadInt32Array("nums (空白分隔) = ");
                        if (arr is null) { break; }
                        int[] r = AdvancedBitAlgorithms.SingleNumberIII(arr);
                        Console.WriteLine($"SingleNumberIII = [{string.Join(", ", r)}]");
                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    case "4":
                    {
                        int[]? arr = ConsoleHelper.ReadInt32Array("nums (空白分隔，長度 ≤ 20) = ");
                        if (arr is null) { break; }
                        var subsets = AdvancedBitAlgorithms.Subsets(arr);
                        foreach (var s in subsets)
                        {
                            Console.WriteLine($"  [{string.Join(", ", s)}]");
                        }

                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    case "5":
                    {
                        int? n = ConsoleHelper.ReadInt32("n (0-16) = ");
                        if (n is null) { break; }
                        var codes = AdvancedBitAlgorithms.GrayCode(n.Value);
                        Console.WriteLine($"GrayCode = [{string.Join(", ", codes)}]");
                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    case "6":
                    {
                        string raw = ConsoleHelper.ReadLine("bits (例如 1011，最多 64 位) = ");
                        if (ConsoleHelper.IsExitCommand(raw)) { break; }
                        bool[] bits = new bool[raw.Length];
                        bool ok = true;
                        for (int i = 0; i < raw.Length; i++)
                        {
                            if (raw[i] is '0') { bits[i] = false; }
                            else if (raw[i] is '1') { bits[i] = true; }
                            else { ok = false; break; }
                        }

                        if (!ok)
                        {
                            Console.WriteLine("僅接受 0 / 1。");
                        }
                        else
                        {
                            Console.WriteLine($"Compress = {AdvancedBitAlgorithms.Compress(bits)}");
                        }

                        ConsoleHelper.PressEnterToContinue();
                        break;
                    }
                    default:
                        Console.WriteLine("無此選項");
                        ConsoleHelper.PressEnterToContinue();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行錯誤：{ex.Message}");
                ConsoleHelper.PressEnterToContinue();
            }
        }
    }

    private static void RunLeetCodeMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("[ LeetCode 題集 ]");
            Console.WriteLine("  [1]  136. Single Number");
            Console.WriteLine("  [2]  137. Single Number II");
            Console.WriteLine("  [3]  260. Single Number III");
            Console.WriteLine("  [4]  191. Number of 1 Bits");
            Console.WriteLine("  [5]  231. Power of Two");
            Console.WriteLine("  [6]  338. Counting Bits");
            Console.WriteLine("  [7]  389. Find the Difference");
            Console.WriteLine("  [8]  371. Sum of Two Integers");
            Console.WriteLine("  [9]  461. Hamming Distance");
            Console.WriteLine("  [10] 477. Total Hamming Distance");
            Console.WriteLine("  [11] 201. Bitwise AND of Numbers Range");
            Console.WriteLine("  [12] 693. Binary Number with Alternating Bits");
            Console.WriteLine("  [13] 762. Prime Number of Set Bits");
            Console.WriteLine("  [14] 1009. Complement of Base 10 Integer");
            Console.WriteLine("  [15] 78.  Subsets");
            Console.WriteLine("  [0] 返回");
            string input = ConsoleHelper.ReadLine("請選擇：");
            if (input is "0" || ConsoleHelper.IsExitCommand(input))
            {
                return;
            }

            try
            {
                ExecuteLeetCode(input);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"執行錯誤：{ex.Message}");
                ConsoleHelper.PressEnterToContinue();
            }
        }
    }

    private static void ExecuteLeetCode(string input)
    {
        switch (input)
        {
            case "1":
            {
                int[]? arr = ConsoleHelper.ReadInt32Array("nums = ");
                if (arr is null) { return; }
                Console.WriteLine(new Solution0136().SingleNumber(arr));
                break;
            }
            case "2":
            {
                int[]? arr = ConsoleHelper.ReadInt32Array("nums = ");
                if (arr is null) { return; }
                Console.WriteLine(new Solution0137().SingleNumber(arr));
                break;
            }
            case "3":
            {
                int[]? arr = ConsoleHelper.ReadInt32Array("nums = ");
                if (arr is null) { return; }
                int[] r = new Solution0260().SingleNumber(arr);
                Console.WriteLine($"[{string.Join(", ", r)}]");
                break;
            }
            case "4":
            {
                int? n = ConsoleHelper.ReadInt32("n = ");
                if (n is null) { return; }
                Console.WriteLine(new Solution0191().HammingWeight(unchecked((uint)n.Value)));
                break;
            }
            case "5":
            {
                int? n = ConsoleHelper.ReadInt32("n = ");
                if (n is null) { return; }
                Console.WriteLine(new Solution0231().IsPowerOfTwo(n.Value));
                break;
            }
            case "6":
            {
                int? n = ConsoleHelper.ReadInt32("n (>=0) = ");
                if (n is null) { return; }
                int[] r = new Solution0338().CountBits(n.Value);
                Console.WriteLine($"[{string.Join(", ", r)}]");
                break;
            }
            case "7":
            {
                string s = ConsoleHelper.ReadLine("s = ");
                if (ConsoleHelper.IsExitCommand(s)) { return; }
                string t = ConsoleHelper.ReadLine("t = ");
                if (ConsoleHelper.IsExitCommand(t)) { return; }
                Console.WriteLine(new Solution0389().FindTheDifference(s, t));
                break;
            }
            case "8":
            {
                int? a = ConsoleHelper.ReadInt32("a = ");
                if (a is null) { return; }
                int? b = ConsoleHelper.ReadInt32("b = ");
                if (b is null) { return; }
                Console.WriteLine(new Solution0371().GetSum(a.Value, b.Value));
                break;
            }
            case "9":
            {
                int? x = ConsoleHelper.ReadInt32("x = ");
                if (x is null) { return; }
                int? y = ConsoleHelper.ReadInt32("y = ");
                if (y is null) { return; }
                Console.WriteLine(new Solution0461().HammingDistance(x.Value, y.Value));
                break;
            }
            case "10":
            {
                int[]? arr = ConsoleHelper.ReadInt32Array("nums = ");
                if (arr is null) { return; }
                Console.WriteLine(new Solution0477().TotalHammingDistance(arr));
                break;
            }
            case "11":
            {
                int? l = ConsoleHelper.ReadInt32("left = ");
                if (l is null) { return; }
                int? r = ConsoleHelper.ReadInt32("right = ");
                if (r is null) { return; }
                Console.WriteLine(new Solution0201().RangeBitwiseAnd(l.Value, r.Value));
                break;
            }
            case "12":
            {
                int? n = ConsoleHelper.ReadInt32("n = ");
                if (n is null) { return; }
                Console.WriteLine(new Solution0693().HasAlternatingBits(n.Value));
                break;
            }
            case "13":
            {
                int? l = ConsoleHelper.ReadInt32("left = ");
                if (l is null) { return; }
                int? r = ConsoleHelper.ReadInt32("right = ");
                if (r is null) { return; }
                Console.WriteLine(new Solution0762().CountPrimeSetBits(l.Value, r.Value));
                break;
            }
            case "14":
            {
                int? n = ConsoleHelper.ReadInt32("n = ");
                if (n is null) { return; }
                Console.WriteLine(new Solution1009().BitwiseComplement(n.Value));
                break;
            }
            case "15":
            {
                int[]? arr = ConsoleHelper.ReadInt32Array("nums = ");
                if (arr is null) { return; }
                var sets = new Solution0078().Subsets(arr);
                foreach (var s in sets)
                {
                    Console.WriteLine($"  [{string.Join(", ", s)}]");
                }

                break;
            }
            default:
                Console.WriteLine("無此選項");
                break;
        }

        ConsoleHelper.PressEnterToContinue();
    }
}
