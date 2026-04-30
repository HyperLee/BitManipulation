using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0371Tests
{
    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(int.MaxValue, 1, int.MinValue)]
    [InlineData(-100, 50, -50)]
    public void GetSum_VariousInputs_ReturnsExpected(int a, int b, int expected)
        => Assert.Equal(expected, new Solution0371().GetSum(a, b));
}
