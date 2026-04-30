using BitManipulation.Algorithms;

namespace BitManipulation.Tests.Algorithms;

public class BitTricksTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(0, false)]
    [InlineData(-1, true)]
    [InlineData(int.MaxValue, true)]
    [InlineData(int.MinValue, false)]
    public void IsOdd_VariousInputs_ReturnsExpected(int n, bool expected)
        => Assert.Equal(expected, BitTricks.IsOdd(n));

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(1024, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(int.MinValue, false)]
    [InlineData(3, false)]
    public void IsPowerOfTwo_VariousInputs_ReturnsExpected(int n, bool expected)
        => Assert.Equal(expected, BitTricks.IsPowerOfTwo(n));

    [Theory]
    [InlineData(1, 2)]
    [InlineData(0, 0)]
    [InlineData(-1, int.MaxValue)]
    [InlineData(int.MinValue, int.MaxValue)]
    public void Swap_VariousInputs_SwapsValues(int a, int b)
    {
        var (sa, sb) = BitTricks.Swap(a, b);
        Assert.Equal(b, sa);
        Assert.Equal(a, sb);
    }

    [Theory]
    [InlineData(0u, 0)]
    [InlineData(1u, 1)]
    [InlineData(0b1011u, 3)]
    [InlineData(uint.MaxValue, 32)]
    public void HammingWeight_VariousInputs_ReturnsExpected(uint n, int expected)
        => Assert.Equal(expected, BitTricks.HammingWeight(n));

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(0, 31, int.MinValue)]
    [InlineData(0b1010, 0, 0b1011)]
    public void SetBit_ValidIndex_ReturnsExpected(int value, int index, int expected)
        => Assert.Equal(expected, BitTricks.SetBit(value, index));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void SetBit_InvalidIndex_Throws(int index)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitTricks.SetBit(0, index));

    [Theory]
    [InlineData(0b1011, 0, 0b1010)]
    [InlineData(0b1011, 2, 0b1011)]
    [InlineData(-1, 0, -2)]
    public void ClearBit_ValidIndex_ReturnsExpected(int value, int index, int expected)
        => Assert.Equal(expected, BitTricks.ClearBit(value, index));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void ClearBit_InvalidIndex_Throws(int index)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitTricks.ClearBit(0, index));

    [Theory]
    [InlineData(0b1010, 0, 0b1011)]
    [InlineData(0b1011, 0, 0b1010)]
    public void ToggleBit_ValidIndex_ReturnsExpected(int value, int index, int expected)
        => Assert.Equal(expected, BitTricks.ToggleBit(value, index));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void ToggleBit_InvalidIndex_Throws(int index)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitTricks.ToggleBit(0, index));

    [Theory]
    [InlineData(0b1010, 0, false)]
    [InlineData(0b1010, 1, true)]
    [InlineData(-1, 31, true)]
    public void GetBit_ValidIndex_ReturnsExpected(int value, int index, bool expected)
        => Assert.Equal(expected, BitTricks.GetBit(value, index));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void GetBit_InvalidIndex_Throws(int index)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitTricks.GetBit(0, index));

    [Theory]
    [InlineData(0b1010, 0b0010)]
    [InlineData(0, 0)]
    [InlineData(int.MinValue, int.MinValue)]
    public void LowestSetBit_VariousInputs_ReturnsExpected(int n, int expected)
        => Assert.Equal(expected, BitTricks.LowestSetBit(n));

    [Theory]
    [InlineData(0b1010, 0b1000)]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(int.MinValue, 0)]
    public void ClearLowestSetBit_VariousInputs_ReturnsExpected(int n, int expected)
        => Assert.Equal(expected, BitTricks.ClearLowestSetBit(n));
}
