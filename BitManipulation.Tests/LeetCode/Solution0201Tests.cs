using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0201Tests
{
    [Theory]
    [InlineData(5, 7, 4)]
    [InlineData(0, 0, 0)]
    [InlineData(1, 2147483647, 0)]
    [InlineData(12, 15, 12)]
    public void RangeBitwiseAnd_OfficialExamples_ReturnsExpected(int left, int right, int expected)
        => Assert.Equal(expected, new Solution0201().RangeBitwiseAnd(left, right));
}
