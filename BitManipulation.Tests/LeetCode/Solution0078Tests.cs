using BitManipulation.LeetCode;

namespace BitManipulation.Tests.LeetCode;

public class Solution0078Tests
{
    [Fact]
    public void Subsets_ThreeElements_Returns8Subsets()
    {
        var result = new Solution0078().Subsets([1, 2, 3]);
        Assert.Equal(8, result.Count);
        var asSets = result.Select(s => string.Join(",", s)).ToHashSet();
        Assert.Contains("", asSets);
        Assert.Contains("1", asSets);
        Assert.Contains("2", asSets);
        Assert.Contains("3", asSets);
        Assert.Contains("1,2", asSets);
        Assert.Contains("1,3", asSets);
        Assert.Contains("2,3", asSets);
        Assert.Contains("1,2,3", asSets);
    }

    [Fact]
    public void Subsets_SingleElement_ReturnsTwoSubsets()
    {
        var result = new Solution0078().Subsets([0]);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Subsets_EmptyArray_ReturnsSingleEmptySet()
    {
        var result = new Solution0078().Subsets([]);
        Assert.Single(result);
        Assert.Empty(result[0]);
    }

    [Fact]
    public void Subsets_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => new Solution0078().Subsets(null!));
}
