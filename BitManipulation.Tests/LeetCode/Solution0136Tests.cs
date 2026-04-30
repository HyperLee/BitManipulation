using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0136Tests
{
    [Theory]
    [InlineData(new[] { 2, 2, 1 }, 1)]
    [InlineData(new[] { 4, 1, 2, 1, 2 }, 4)]
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { -1, -1, -3 }, -3)]
    public void SingleNumber_OfficialExamples_ReturnsExpected(int[] nums, int expected)
        => Assert.Equal(expected, new Solution0136().SingleNumber(nums));

    [Fact]
    public void SingleNumber_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0136().SingleNumber(null!));
}
