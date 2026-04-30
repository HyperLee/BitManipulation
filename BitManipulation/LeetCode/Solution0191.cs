namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 191. Number of 1 Bits
/// 連結：https://leetcode.com/problems/number-of-1-bits/
/// 難度：Easy
/// 標籤：Bit Manipulation
/// 思路：Brian Kernighan 演算法，每次以 n &amp; (n - 1) 消除最低位 1，迭代次數即為 1 的個數。
/// 時間複雜度：O(k)，k 為 1 的個數
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0191
{
    /// <summary>
    /// 計算無號整數二進位表示中 <c>1</c> 的個數。
    /// </summary>
    /// <param name="n">無號整數。</param>
    /// <returns><c>1</c> 的個數。</returns>
    public int HammingWeight(uint n)
    {
        int count = 0;
        while (n != 0)
        {
            n &= n - 1;
            count++;
        }

        return count;
    }
}
