namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 260. Single Number III
/// 連結：https://leetcode.com/problems/single-number-iii/
/// 難度：Medium
/// 標籤：Bit Manipulation
/// 思路：先全 XOR 得到 a ^ b，取出最低位 1 (lowbit) 將陣列依該位元分為兩組，
///       兩組各自 XOR 即可分別得到 a 與 b。
/// 時間複雜度：O(n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0260
{
    /// <summary>
    /// 找出陣列中恰好出現一次的兩個元素，其餘元素皆出現兩次。
    /// </summary>
    /// <param name="nums">輸入陣列。</param>
    /// <returns>長度為 2 的陣列，包含兩個唯一元素（順序不保證）。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 null。</exception>
    public int[] SingleNumber(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int xorAll = 0;
        foreach (int n in nums)
        {
            xorAll ^= n;
        }

        int diffBit = unchecked(xorAll & -xorAll);
        int a = 0, b = 0;
        foreach (int n in nums)
        {
            if ((n & diffBit) == 0)
            {
                a ^= n;
            }
            else
            {
                b ^= n;
            }
        }

        return [a, b];
    }
}
