using BitManipulation.Algorithms;

namespace BitManipulation.Tests.Algorithms;

public class AdvancedBitAlgorithmsTests
{
    [Theory]
    [InlineData(new[] { 2, 2, 1 }, 1)]
    [InlineData(new[] { 4, 1, 2, 1, 2 }, 4)]
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { -1, -1, -2 }, -2)]
    public void SingleNumber_ValidInput_ReturnsUnique(int[] nums, int expected)
        => Assert.Equal(expected, AdvancedBitAlgorithms.SingleNumber(nums));

    [Fact]
    public void SingleNumber_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => AdvancedBitAlgorithms.SingleNumber(null!));

    [Fact]
    public void SingleNumber_EmptyArray_Throws()
        => Assert.Throws<ArgumentException>(() => AdvancedBitAlgorithms.SingleNumber([]));

    [Theory]
    [InlineData(new[] { 2, 2, 3, 2 }, 3)]
    [InlineData(new[] { 0, 1, 0, 1, 0, 1, 99 }, 99)]
    [InlineData(new[] { 7 }, 7)]
    [InlineData(new[] { -1, -1, -1, -2 }, -2)]
    public void SingleNumberII_ValidInput_ReturnsUnique(int[] nums, int expected)
        => Assert.Equal(expected, AdvancedBitAlgorithms.SingleNumberII(nums));

    [Fact]
    public void SingleNumberII_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => AdvancedBitAlgorithms.SingleNumberII(null!));

    [Fact]
    public void SingleNumberII_EmptyArray_Throws()
        => Assert.Throws<ArgumentException>(() => AdvancedBitAlgorithms.SingleNumberII([]));

    [Theory]
    [InlineData(new[] { 1, 2, 1, 3, 2, 5 }, new[] { 3, 5 })]
    [InlineData(new[] { -1, 0 }, new[] { -1, 0 })]
    [InlineData(new[] { 1, 2 }, new[] { 1, 2 })]
    public void SingleNumberIII_ValidInput_ReturnsTwoUniques(int[] nums, int[] expected)
    {
        var result = AdvancedBitAlgorithms.SingleNumberIII(nums);
        Array.Sort(result);
        Array.Sort(expected);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void SingleNumberIII_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => AdvancedBitAlgorithms.SingleNumberIII(null!));

    [Fact]
    public void SingleNumberIII_TooShort_Throws()
        => Assert.Throws<ArgumentException>(() => AdvancedBitAlgorithms.SingleNumberIII([1]));

    [Fact]
    public void Subsets_EmptyArray_ReturnsSingleEmptySet()
    {
        var result = AdvancedBitAlgorithms.Subsets([]);
        Assert.Single(result);
        Assert.Empty(result[0]);
    }

    [Fact]
    public void Subsets_ThreeElements_Returns8Subsets()
    {
        var result = AdvancedBitAlgorithms.Subsets([1, 2, 3]);
        Assert.Equal(8, result.Count);
        var asSets = result.Select(s => string.Join(",", s)).ToHashSet();
        Assert.Contains("", asSets);
        Assert.Contains("1,2,3", asSets);
        Assert.Contains("1,3", asSets);
    }

    [Fact]
    public void Subsets_NullArray_Throws()
        => Assert.Throws<ArgumentNullException>(() => AdvancedBitAlgorithms.Subsets(null!));

    [Fact]
    public void Subsets_TooLarge_Throws()
        => Assert.Throws<ArgumentException>(() => AdvancedBitAlgorithms.Subsets(new int[21]));

    [Theory]
    [InlineData(0, new[] { 0 })]
    [InlineData(1, new[] { 0, 1 })]
    [InlineData(2, new[] { 0, 1, 3, 2 })]
    public void GrayCode_ValidN_ReturnsExpectedSequence(int n, int[] expected)
        => Assert.Equal(expected, AdvancedBitAlgorithms.GrayCode(n));

    [Theory]
    [InlineData(-1)]
    [InlineData(17)]
    public void GrayCode_OutOfRange_Throws(int n)
        => Assert.Throws<ArgumentOutOfRangeException>(() => AdvancedBitAlgorithms.GrayCode(n));

    [Fact]
    public void GrayCode_AdjacentDifferByOneBit()
    {
        var codes = AdvancedBitAlgorithms.GrayCode(4);
        for (int i = 1; i < codes.Count; i++)
        {
            int diff = codes[i] ^ codes[i - 1];
            Assert.True((diff & (diff - 1)) == 0 && diff != 0, "相鄰格雷碼必須恰好差一位");
        }
    }

    [Theory]
    [InlineData(new[] { true, false, true }, 0b101L)]
    [InlineData(new bool[0], 0L)]
    [InlineData(new[] { false, false, false }, 0L)]
    public void Compress_ValidBits_ReturnsExpected(bool[] bits, long expected)
        => Assert.Equal(expected, AdvancedBitAlgorithms.Compress(bits));

    [Fact]
    public void Compress_NullBits_Throws()
        => Assert.Throws<ArgumentNullException>(() => AdvancedBitAlgorithms.Compress(null!));

    [Fact]
    public void Compress_TooLong_Throws()
        => Assert.Throws<ArgumentException>(() => AdvancedBitAlgorithms.Compress(new bool[65]));
}
