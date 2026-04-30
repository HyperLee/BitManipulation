using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0693Tests
{
    [Theory]
    [InlineData(5, true)]   // 101
    [InlineData(7, false)]  // 111
    [InlineData(11, false)] // 1011
    [InlineData(10, true)]  // 1010
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void HasAlternatingBits_VariousInputs_ReturnsExpected(int n, bool expected)
        => Assert.Equal(expected, new Solution0693().HasAlternatingBits(n));
}
