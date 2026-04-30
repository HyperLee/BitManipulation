namespace BitManipulation.Core;

/// <summary>
/// 提供 C# 六大位元運算子的封裝示範：AND、OR、XOR、NOT、左移、算術右移、邏輯右移。
/// 所有方法均為 O(1) 時間複雜度。
/// </summary>
public static class BitwiseOperators
{
    private const int IntBitWidth = 32;

    /// <summary>
    /// 按位元 AND（<c>a &amp; b</c>）。
    /// </summary>
    /// <param name="a">第一個運算元。</param>
    /// <param name="b">第二個運算元。</param>
    /// <returns><c>a &amp; b</c> 的結果。</returns>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.And(0b1100, 0b1010); // r == 0b1000
    /// </code>
    /// </example>
    public static int And(int a, int b) => a & b;

    /// <summary>
    /// 按位元 OR（<c>a | b</c>）。
    /// </summary>
    /// <param name="a">第一個運算元。</param>
    /// <param name="b">第二個運算元。</param>
    /// <returns><c>a | b</c> 的結果。</returns>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.Or(0b1100, 0b1010); // r == 0b1110
    /// </code>
    /// </example>
    public static int Or(int a, int b) => a | b;

    /// <summary>
    /// 按位元 XOR（<c>a ^ b</c>）。
    /// </summary>
    /// <param name="a">第一個運算元。</param>
    /// <param name="b">第二個運算元。</param>
    /// <returns><c>a ^ b</c> 的結果。</returns>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.Xor(0b1100, 0b1010); // r == 0b0110
    /// </code>
    /// </example>
    public static int Xor(int a, int b) => a ^ b;

    /// <summary>
    /// 按位元 NOT（一補數，<c>~a</c>）。
    /// </summary>
    /// <param name="a">運算元。</param>
    /// <returns><c>~a</c> 的結果。</returns>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.Not(0); // r == -1
    /// </code>
    /// </example>
    public static int Not(int a) => ~a;

    /// <summary>
    /// 左移 <paramref name="n"/> 位（<c>a &lt;&lt; n</c>）。
    /// </summary>
    /// <param name="a">運算元。</param>
    /// <param name="n">位移量，必須介於 0 至 31。</param>
    /// <returns><c>a &lt;&lt; n</c> 的結果。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> 超出 [0, 31]。</exception>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.LeftShift(1, 3); // r == 8
    /// </code>
    /// </example>
    public static int LeftShift(int a, int n)
    {
        EnsureShiftCount(n);
        return a << n;
    }

    /// <summary>
    /// 算術右移 <paramref name="n"/> 位（<c>a &gt;&gt; n</c>），保留符號位。
    /// </summary>
    /// <param name="a">運算元。</param>
    /// <param name="n">位移量，必須介於 0 至 31。</param>
    /// <returns><c>a &gt;&gt; n</c> 的結果。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> 超出 [0, 31]。</exception>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.ArithmeticRightShift(-8, 1); // r == -4
    /// </code>
    /// </example>
    public static int ArithmeticRightShift(int a, int n)
    {
        EnsureShiftCount(n);
        return a >> n;
    }

    /// <summary>
    /// 邏輯右移 <paramref name="n"/> 位（<c>a &gt;&gt;&gt; n</c>，C# 11+），不保留符號位。
    /// </summary>
    /// <param name="a">運算元。</param>
    /// <param name="n">位移量，必須介於 0 至 31。</param>
    /// <returns><c>a &gt;&gt;&gt; n</c> 的結果。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> 超出 [0, 31]。</exception>
    /// <example>
    /// <code>
    /// int r = BitwiseOperators.LogicalRightShift(-1, 1); // r == int.MaxValue
    /// </code>
    /// </example>
    public static int LogicalRightShift(int a, int n)
    {
        EnsureShiftCount(n);
        return a >>> n;
    }

    /// <summary>
    /// 將整數轉為定寬二進位字串，方便 Console 顯示。
    /// </summary>
    /// <param name="a">要轉換的整數。</param>
    /// <param name="width">字串寬度，必須為 1 至 32，預設 32。</param>
    /// <returns>長度為 <paramref name="width"/> 的二進位字串（不足前置補零）。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> 超出 [1, 32]。</exception>
    /// <example>
    /// <code>
    /// string s = BitwiseOperators.ToBinaryString(5, 8); // s == "00000101"
    /// </code>
    /// </example>
    public static string ToBinaryString(int a, int width = 32)
    {
        if (width is < 1 or > IntBitWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "width 必須介於 1 至 32。");
        }

        string raw = Convert.ToString(a, 2);
        if (raw.Length >= width)
        {
            return raw[^width..];
        }

        return raw.PadLeft(width, '0');
    }

    private static void EnsureShiftCount(int n)
    {
        if (n is < 0 or >= IntBitWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(n), n, "位移量需介於 0 至 31。");
        }
    }
}
