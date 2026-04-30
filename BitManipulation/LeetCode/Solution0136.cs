namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 136. Single Number
/// 連結：https://leetcode.com/problems/single-number/
/// 難度：Easy
/// 標籤：Array, Bit Manipulation
/// 思路：利用 XOR 自反性 (a ^ a == 0, a ^ 0 == a) 將陣列全部 XOR 一輪，
///       成對元素相互抵消，最後保留下來的就是唯一只出現一次的元素。
/// 時間複雜度：O(n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0136
{
    /// <summary>
    /// 找出陣列中只出現一次的元素，其餘元素皆出現兩次。
    /// </summary>
    /// <param name="nums">輸入陣列。</param>
    /// <returns>只出現一次的元素。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 null。</exception>
    public int SingleNumber(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int result = 0;
        foreach (int n in nums)
        {
            result ^= n;
        }

        return result;
    }
}
