namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 338. Counting Bits
/// 連結：https://leetcode.com/problems/counting-bits/
/// 難度：Easy
/// 標籤：Dynamic Programming, Bit Manipulation
/// 思路：DP 公式 <c>dp[i] = dp[i &gt;&gt; 1] + (i &amp; 1)</c>。
///       將 i 右移一位後其 1 的個數已在前面計算過，再依最低位是否為 1 加上修正項。
/// 時間複雜度：O(n)
/// 空間複雜度：O(n)（輸出陣列）
/// </summary>
public sealed class Solution0338
{
    /// <summary>
    /// 回傳 0 至 <paramref name="n"/> 每個整數二進位中 1 的個數。
    /// </summary>
    /// <param name="n">非負整數。</param>
    /// <returns>長度為 <c>n + 1</c> 的陣列。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> 為負值。</exception>
    public int[] CountBits(int n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), n, "n 不得為負值。");
        }

        int[] dp = new int[n + 1];
        for (int i = 1; i <= n; i++)
        {
            dp[i] = dp[i >> 1] + (i & 1);
        }

        return dp;
    }
}
