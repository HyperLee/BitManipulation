using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0231Tests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(16, true)]
    [InlineData(3, false)]
    [InlineData(0, false)]
    [InlineData(-16, false)]
    [InlineData(int.MinValue, false)]
    public void IsPowerOfTwo_VariousInputs_ReturnsExpected(int n, bool expected)
        => Assert.Equal(expected, new Solution0231().IsPowerOfTwo(n));
}
