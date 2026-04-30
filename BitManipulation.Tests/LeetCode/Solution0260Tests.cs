using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0260Tests
{
    [Theory]
    [InlineData(new[] { 1, 2, 1, 3, 2, 5 }, new[] { 3, 5 })]
    [InlineData(new[] { -1, 0 }, new[] { -1, 0 })]
    [InlineData(new[] { 0, 1 }, new[] { 0, 1 })]
    public void SingleNumber_OfficialExamples_ReturnsTwoUniques(int[] nums, int[] expected)
    {
        int[] r = new Solution0260().SingleNumber(nums);
        Array.Sort(r);
        Array.Sort(expected);
        Assert.Equal(expected, r);
    }

    [Fact]
    public void SingleNumber_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0260().SingleNumber(null!));
}
