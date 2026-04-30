namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 78. Subsets
/// 連結：https://leetcode.com/problems/subsets/
/// 難度：Medium
/// 標籤：Array, Backtracking, Bit Manipulation
/// 思路：以 0 ~ 2^n - 1 的每個 mask 對應一個子集，mask 的第 i 位為 1 表示包含 nums[i]。
/// 時間複雜度：O(n * 2^n)
/// 空間複雜度：O(n * 2^n)
/// </summary>
public sealed class Solution0078
{
    /// <summary>
    /// 回傳 <paramref name="nums"/> 的所有子集。
    /// </summary>
    /// <param name="nums">輸入陣列（互異元素）。</param>
    /// <returns>所有子集。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 null。</exception>
    public IList<IList<int>> Subsets(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int n = nums.Length;
        int total = 1 << n;
        List<IList<int>> result = new(total);
        for (int mask = 0; mask < total; mask++)
        {
            List<int> subset = [];
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    subset.Add(nums[i]);
                }
            }

            result.Add(subset);
        }

        return result;
    }
}
