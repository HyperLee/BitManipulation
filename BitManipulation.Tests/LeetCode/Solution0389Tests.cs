using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0389Tests
{
    [Theory]
    [InlineData("abcd", "abcde", 'e')]
    [InlineData("", "y", 'y')]
    [InlineData("a", "aa", 'a')]
    public void FindTheDifference_OfficialExamples_ReturnsExpected(string s, string t, char expected)
        => Assert.Equal(expected, new Solution0389().FindTheDifference(s, t));

    [Fact]
    public void FindTheDifference_NullInput_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0389().FindTheDifference(null!, "a"));
}
