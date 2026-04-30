using System.Numerics;

namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 762. Prime Number of Set Bits in Binary Representation
/// 連結：https://leetcode.com/problems/prime-number-of-set-bits-in-binary-representation/
/// 難度：Easy
/// 標籤：Math, Bit Manipulation
/// 思路：在題目限制（right ≤ 10^6 &lt; 2^20）內 popcount 不會超過 19，
///       因此預先以 bitmask 紀錄 [2,3,5,7,11,13,17,19] 是否為質數即可 O(1) 判斷。
/// 時間複雜度：O(n * α)，n = right - left + 1
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0762
{
    // 質數遮罩：第 i 位為 1 表示 i 是質數（涵蓋至 19，已涵蓋題目範圍 right ≤ 10^6 的最大 popcount）。
    // 包含的質數：2, 3, 5, 7, 11, 13, 17, 19。
    private const int PrimeMask =
        (1 << 2) | (1 << 3) | (1 << 5) | (1 << 7) |
        (1 << 11) | (1 << 13) | (1 << 17) | (1 << 19);

    /// <summary>
    /// 計算區間 <c>[left, right]</c> 中 popcount 為質數的整數個數。
    /// </summary>
    /// <param name="left">區間左端點，需 ≥ 1。</param>
    /// <param name="right">區間右端點，需 ≥ <paramref name="left"/>。</param>
    /// <returns>符合條件的整數個數。</returns>
    public int CountPrimeSetBits(int left, int right)
    {
        int count = 0;
        for (int i = left; i <= right; i++)
        {
            int bits = BitOperations.PopCount((uint)i);
            if (((PrimeMask >> bits) & 1) == 1)
            {
                count++;
            }
        }

        return count;
    }
}
