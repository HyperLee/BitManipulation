namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 461. Hamming Distance
/// 連結：https://leetcode.com/problems/hamming-distance/
/// 難度：Easy
/// 標籤：Bit Manipulation
/// 思路：兩數 XOR 後計算 1 的個數即為漢明距離；使用 Brian Kernighan 演算法。
/// 時間複雜度：O(k)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0461
{
    /// <summary>
    /// 計算兩個整數之間的漢明距離。
    /// </summary>
    /// <param name="x">第一個整數。</param>
    /// <param name="y">第二個整數。</param>
    /// <returns>不同位元的個數。</returns>
    public int HammingDistance(int x, int y)
    {
        uint diff = (uint)(x ^ y);
        int count = 0;
        while (diff != 0)
        {
            diff &= diff - 1;
            count++;
        }

        return count;
    }
}
