namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 1009. Complement of Base 10 Integer
/// 連結：https://leetcode.com/problems/complement-of-base-10-integer/
/// 難度：Easy
/// 標籤：Bit Manipulation
/// 思路：取得 n 最高位 1 之後的位寬 w，建構遮罩 <c>(1 &lt;&lt; w) - 1</c>，再 XOR 取反。
///       n == 0 時須特別處理：補數為 1。
/// 時間複雜度：O(log n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution1009
{
    /// <summary>
    /// 計算 <paramref name="n"/> 的二進位表示在最高位範圍內的位元補數。
    /// </summary>
    /// <param name="n">非負整數。</param>
    /// <returns>位元補數。</returns>
    public int BitwiseComplement(int n)
    {
        if (n == 0)
        {
            return 1;
        }

        int mask = 1;
        while (mask <= n)
        {
            mask <<= 1;
        }

        return (mask - 1) ^ n;
    }
}
