namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 231. Power of Two
/// 連結：https://leetcode.com/problems/power-of-two/
/// 難度：Easy
/// 標籤：Bit Manipulation, Math
/// 思路：2 的冪次必為正數且二進位中只有一個 1，故 <c>n &gt; 0 &amp;&amp; (n &amp; (n - 1)) == 0</c>。
/// 時間複雜度：O(1)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0231
{
    /// <summary>
    /// 判斷 <paramref name="n"/> 是否為 2 的冪次。
    /// </summary>
    /// <param name="n">輸入整數。</param>
    /// <returns>是 2 的冪次回傳 <see langword="true"/>。</returns>
    public bool IsPowerOfTwo(int n) => n > 0 && (n & (n - 1)) == 0;
}
