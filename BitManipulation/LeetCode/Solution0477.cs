namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 477. Total Hamming Distance
/// 連結：https://leetcode.com/problems/total-hamming-distance/
/// 難度：Medium
/// 標籤：Bit Manipulation, Math
/// 思路：對 32 位元中的每一位，統計陣列中該位為 1 的個數 c，則該位貢獻 c * (n - c) 對距離。
/// 時間複雜度：O(32 * n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0477
{
    /// <summary>
    /// 計算陣列中所有元素兩兩漢明距離的總和。
    /// </summary>
    /// <param name="nums">輸入陣列。</param>
    /// <returns>總漢明距離。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 null。</exception>
    public int TotalHammingDistance(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int total = 0;
        int n = nums.Length;
        for (int bit = 0; bit < 32; bit++)
        {
            int ones = 0;
            foreach (int v in nums)
            {
                ones += (v >> bit) & 1;
            }

            total += ones * (n - ones);
        }

        return total;
    }
}
