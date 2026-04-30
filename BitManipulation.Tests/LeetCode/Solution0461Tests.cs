using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0461Tests
{
    [Theory]
    [InlineData(1, 4, 2)]
    [InlineData(3, 1, 1)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 0, 32)]
    public void HammingDistance_VariousInputs_ReturnsExpected(int x, int y, int expected)
        => Assert.Equal(expected, new Solution0461().HammingDistance(x, y));
}
