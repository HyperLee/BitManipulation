namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 389. Find the Difference
/// 連結：https://leetcode.com/problems/find-the-difference/
/// 難度：Easy
/// 標籤：Hash Table, Bit Manipulation, String
/// 思路：將兩字串所有字元 XOR 累加，相同字元抵消，最後留下被新增的那個字元。
/// 時間複雜度：O(n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0389
{
    /// <summary>
    /// 找出 <paramref name="t"/> 比 <paramref name="s"/> 多出的單一字元。
    /// </summary>
    /// <param name="s">原字串。</param>
    /// <param name="t">被加入一個字元並打亂順序後的字串。</param>
    /// <returns>多出的字元。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> 或 <paramref name="t"/> 為 null。</exception>
    public char FindTheDifference(string s, string t)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(t);
        int xor = 0;
        foreach (char c in s)
        {
            xor ^= c;
        }

        foreach (char c in t)
        {
            xor ^= c;
        }

        return (char)xor;
    }
}
