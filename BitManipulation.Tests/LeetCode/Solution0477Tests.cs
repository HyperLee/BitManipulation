using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0477Tests
{
    [Theory]
    [InlineData(new[] { 4, 14, 2 }, 6)]
    [InlineData(new[] { 4, 14, 4 }, 4)]
    [InlineData(new[] { 0 }, 0)]
    [InlineData(new[] { 1, 1, 1 }, 0)]
    public void TotalHammingDistance_OfficialExamples_ReturnsExpected(int[] nums, int expected)
        => Assert.Equal(expected, new Solution0477().TotalHammingDistance(nums));

    [Fact]
    public void TotalHammingDistance_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0477().TotalHammingDistance(null!));
}
