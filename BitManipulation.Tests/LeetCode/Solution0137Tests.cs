using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0137Tests
{
    [Theory]
    [InlineData(new[] { 2, 2, 3, 2 }, 3)]
    [InlineData(new[] { 0, 1, 0, 1, 0, 1, 99 }, 99)]
    [InlineData(new[] { -2, -2, 1, 1, -3, 1, -3, -3, -4, -2 }, -4)]
    [InlineData(new[] { 5 }, 5)]
    public void SingleNumber_OfficialExamples_ReturnsExpected(int[] nums, int expected)
        => Assert.Equal(expected, new Solution0137().SingleNumber(nums));

    [Fact]
    public void SingleNumber_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0137().SingleNumber(null!));
}
