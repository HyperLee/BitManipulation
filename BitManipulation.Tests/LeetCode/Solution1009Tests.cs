using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution1009Tests
{
    [Theory]
    [InlineData(5, 2)]
    [InlineData(7, 0)]
    [InlineData(10, 5)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void BitwiseComplement_OfficialExamples_ReturnsExpected(int n, int expected)
        => Assert.Equal(expected, new Solution1009().BitwiseComplement(n));
}
