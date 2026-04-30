using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0191Tests
{
    [Theory]
    [InlineData(0b00000000000000000000000000001011u, 3)]
    [InlineData(0b00000000000000000000000010000000u, 1)]
    [InlineData(0b11111111111111111111111111111101u, 31)]
    [InlineData(0u, 0)]
    [InlineData(uint.MaxValue, 32)]
    public void HammingWeight_OfficialExamples_ReturnsExpected(uint n, int expected)
        => Assert.Equal(expected, new Solution0191().HammingWeight(n));
}
