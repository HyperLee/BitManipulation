using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0338Tests
{
    [Theory]
    [InlineData(2, new[] { 0, 1, 1 })]
    [InlineData(5, new[] { 0, 1, 1, 2, 1, 2 })]
    [InlineData(0, new[] { 0 })]
    public void CountBits_OfficialExamples_ReturnsExpected(int n, int[] expected)
        => Assert.Equal(expected, new Solution0338().CountBits(n));

    [Fact]
    public void CountBits_NegativeN_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Solution0338().CountBits(-1));
}
