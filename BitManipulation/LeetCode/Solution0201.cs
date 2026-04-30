namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 201. Bitwise AND of Numbers Range
/// 連結：https://leetcode.com/problems/bitwise-and-of-numbers-range/
/// 難度：Medium
/// 標籤：Bit Manipulation
/// 思路：[left, right] 區間 AND 結果為 left 與 right 的「共同前綴」。
///       不斷將兩者同時右移直到相等，記錄移位次數後再左移回去即可。
/// 時間複雜度：O(log n)
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0201
{
    /// <summary>
    /// 計算區間 <c>[left, right]</c> 內所有整數的位元 AND。
    /// </summary>
    /// <param name="left">區間左端點。</param>
    /// <param name="right">區間右端點，需 ≥ <paramref name="left"/>。</param>
    /// <returns>區間 AND 結果。</returns>
    public int RangeBitwiseAnd(int left, int right)
    {
        int shift = 0;
        while (left != right)
        {
            left >>= 1;
            right >>= 1;
            shift++;
        }

        return left << shift;
    }
}
