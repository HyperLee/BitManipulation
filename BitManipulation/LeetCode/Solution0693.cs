namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 693. Binary Number with Alternating Bits
/// 連結：https://leetcode.com/problems/binary-number-with-alternating-bits/
/// 難度：Easy
/// 標籤：Bit Manipulation
/// 思路：若 n 的相鄰位元交替，則 <c>n ^ (n &gt;&gt; 1)</c> 為全 1，加 1 後恰為 2 的冪次，
///       因此 <c>(x &amp; (x + 1)) == 0</c> 即可判定。
/// 時間複雜度：O(1)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0693
{
    /// <summary>
    /// 判斷正整數 <paramref name="n"/> 的二進位表示是否相鄰位元交替（1010... 或 0101...）。
    /// </summary>
    /// <param name="n">正整數。</param>
    /// <returns>若交替則回傳 <see langword="true"/>。</returns>
    public bool HasAlternatingBits(int n)
    {
        int x = n ^ (n >> 1);
        return (x & (x + 1)) == 0;
    }
}
