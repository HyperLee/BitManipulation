using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0762Tests
{
    [Theory]
    [InlineData(6, 10, 4)]
    [InlineData(10, 15, 5)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 10, 6)]
    public void CountPrimeSetBits_OfficialExamples_ReturnsExpected(int left, int right, int expected)
        => Assert.Equal(expected, new Solution0762().CountPrimeSetBits(left, right));
}
