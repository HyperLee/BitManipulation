namespace BitManipulation.Algorithms;

/// <summary>
/// 常見位元運算實戰技巧集合：奇偶判斷、2 的冪、變數交換、漢明重量、位元遮罩等。
/// </summary>
public static class BitTricks
{
    private const int IntBitWidth = 32;

    /// <summary>
    /// 判斷 <paramref name="n"/> 是否為奇數。
    /// </summary>
    /// <param name="n">輸入整數。</param>
    /// <returns>奇數回傳 <see langword="true"/>，否則 <see langword="false"/>。</returns>
    /// <example>
    /// <code>BitTricks.IsOdd(3); // true</code>
    /// </example>
    public static bool IsOdd(int n) => (n & 1) == 1;

    /// <summary>
    /// 判斷 <paramref name="n"/> 是否為 2 的冪次（n &gt; 0 且二進位中只有一個 1）。
    /// </summary>
    /// <param name="n">輸入整數；零或負數一律回傳 <see langword="false"/>。</param>
    /// <returns>是 2 的冪次回傳 <see langword="true"/>。</returns>
    /// <example>
    /// <code>BitTricks.IsPowerOfTwo(8); // true</code>
    /// </example>
    public static bool IsPowerOfTwo(int n) => n > 0 && (n & (n - 1)) == 0;

    /// <summary>
    /// 利用 XOR 交換兩個整數，不使用暫存變數。
    /// </summary>
    /// <param name="a">第一個整數。</param>
    /// <param name="b">第二個整數。</param>
    /// <returns>交換後的 (a, b) 元組。</returns>
    /// <example>
    /// <code>var (a, b) = BitTricks.Swap(1, 2); // a == 2, b == 1</code>
    /// </example>
    public static (int a, int b) Swap(int a, int b)
    {
        a ^= b;
        b ^= a;
        a ^= b;
        return (a, b);
    }

    /// <summary>
    /// 計算二進位中 <c>1</c> 的個數（漢明重量），採用 Brian Kernighan 演算法。
    /// </summary>
    /// <param name="n">無號整數。</param>
    /// <returns><c>1</c> 的個數。</returns>
    /// <example>
    /// <code>BitTricks.HammingWeight(0b1011); // 3</code>
    /// </example>
    public static int HammingWeight(uint n)
    {
        int count = 0;
        while (n != 0)
        {
            n &= n - 1;
            count++;
        }

        return count;
    }

    /// <summary>
    /// 將 <paramref name="value"/> 第 <paramref name="index"/> 位設為 1。
    /// </summary>
    /// <param name="value">原始整數。</param>
    /// <param name="index">位元索引，範圍 [0, 31]。</param>
    /// <returns>結果整數。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> 超出 [0, 31]。</exception>
    public static int SetBit(int value, int index)
    {
        EnsureBitIndex(index);
        return value | (1 << index);
    }

    /// <summary>
    /// 將 <paramref name="value"/> 第 <paramref name="index"/> 位設為 0。
    /// </summary>
    /// <param name="value">原始整數。</param>
    /// <param name="index">位元索引，範圍 [0, 31]。</param>
    /// <returns>結果整數。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> 超出 [0, 31]。</exception>
    public static int ClearBit(int value, int index)
    {
        EnsureBitIndex(index);
        return value & ~(1 << index);
    }

    /// <summary>
    /// 將 <paramref name="value"/> 第 <paramref name="index"/> 位翻轉。
    /// </summary>
    /// <param name="value">原始整數。</param>
    /// <param name="index">位元索引，範圍 [0, 31]。</param>
    /// <returns>結果整數。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> 超出 [0, 31]。</exception>
    public static int ToggleBit(int value, int index)
    {
        EnsureBitIndex(index);
        return value ^ (1 << index);
    }

    /// <summary>
    /// 取得 <paramref name="value"/> 第 <paramref name="index"/> 位的布林值。
    /// </summary>
    /// <param name="value">原始整數。</param>
    /// <param name="index">位元索引，範圍 [0, 31]。</param>
    /// <returns>該位元為 1 時回傳 <see langword="true"/>。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> 超出 [0, 31]。</exception>
    public static bool GetBit(int value, int index)
    {
        EnsureBitIndex(index);
        return ((value >> index) & 1) == 1;
    }

    /// <summary>
    /// 取得最低位的 1（公式 <c>n &amp; -n</c>）。
    /// </summary>
    /// <param name="n">輸入整數。</param>
    /// <returns>只保留最低位 1 的結果。</returns>
    /// <example>
    /// <code>BitTricks.LowestSetBit(0b1010); // 0b0010</code>
    /// </example>
    public static int LowestSetBit(int n) => unchecked(n & -n);

    /// <summary>
    /// 清除最低位的 1（公式 <c>n &amp; (n-1)</c>）。
    /// </summary>
    /// <param name="n">輸入整數。</param>
    /// <returns>清除最低位 1 之後的結果。</returns>
    /// <example>
    /// <code>BitTricks.ClearLowestSetBit(0b1010); // 0b1000</code>
    /// </example>
    public static int ClearLowestSetBit(int n) => n & (n - 1);

    private static void EnsureBitIndex(int index)
    {
        if (index is < 0 or >= IntBitWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "index 需介於 0 至 31。");
        }
    }
}
