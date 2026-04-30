namespace BitManipulation.LeetCode;

/// <summary>
/// LeetCode 371. Sum of Two Integers
/// 連結：https://leetcode.com/problems/sum-of-two-integers/
/// 難度：Medium
/// 標籤：Math, Bit Manipulation
/// 思路：不使用 + - 運算子。XOR 為「不帶進位」的加法，AND 左移一位為「進位」，
///       反覆迭代直到進位為 0；使用 unchecked 允許 32 位元溢位。
/// 時間複雜度：O(1)（最多 32 次）
/// 空間複雜度：O(1)
/// </summary>
public sealed class Solution0371
{
    /// <summary>
    /// 不使用 <c>+</c> / <c>-</c> 計算兩整數之和。
    /// </summary>
    /// <param name="a">第一個整數。</param>
    /// <param name="b">第二個整數。</param>
    /// <returns><c>a + b</c>。</returns>
    public int GetSum(int a, int b)
    {
        unchecked
        {
            while (b != 0)
            {
                int carry = (a & b) << 1;
                a ^= b;
                b = carry;
            }

            return a;
        }
    }
}
