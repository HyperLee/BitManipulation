namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 137. Single Number II
/// 連結：https://leetcode.com/problems/single-number-ii/
/// 難度：Medium
/// 標籤：Bit Manipulation
/// 思路：每位元出現次數對 3 取餘。使用 ones 與 twos 兩個變數模擬三進位狀態機：
///       ones 紀錄出現 1 次的位元，twos 紀錄出現 2 次的位元，三次時同時清零。
/// 時間複雜度：O(n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0137
{
    /// <summary>
    /// 找出陣列中只出現一次的元素，其餘元素皆出現三次。
    /// </summary>
    /// <param name="nums">輸入陣列。</param>
    /// <returns>只出現一次的元素。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 null。</exception>
    public int SingleNumber(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int ones = 0, twos = 0;
        foreach (int n in nums)
        {
            ones = (ones ^ n) & ~twos;
            twos = (twos ^ n) & ~ones;
        }

        return ones;
    }
}
