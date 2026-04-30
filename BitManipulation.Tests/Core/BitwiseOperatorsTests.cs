using BitManipulation.Core;

namespace BitManipulation.Tests.Core;

public class BitwiseOperatorsTests
{
    [Theory]
    [InlineData(0b1100, 0b1010, 0b1000)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 0, 0)]
    [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)]
    [InlineData(-1, -1, -1)]
    public void And_VariousInputs_ReturnsExpected(int a, int b, int expected)
        => Assert.Equal(expected, BitwiseOperators.And(a, b));

    [Theory]
    [InlineData(0b1100, 0b1010, 0b1110)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 0, -1)]
    public void Or_VariousInputs_ReturnsExpected(int a, int b, int expected)
        => Assert.Equal(expected, BitwiseOperators.Or(a, b));

    [Theory]
    [InlineData(0b1100, 0b1010, 0b0110)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, -1, 0)]
    [InlineData(int.MaxValue, int.MinValue, -1)]
    public void Xor_VariousInputs_ReturnsExpected(int a, int b, int expected)
        => Assert.Equal(expected, BitwiseOperators.Xor(a, b));

    [Theory]
    [InlineData(0, -1)]
    [InlineData(-1, 0)]
    [InlineData(int.MaxValue, int.MinValue)]
    public void Not_VariousInputs_ReturnsExpected(int a, int expected)
        => Assert.Equal(expected, BitwiseOperators.Not(a));

    [Theory]
    [InlineData(1, 3, 8)]
    [InlineData(0, 0, 0)]
    [InlineData(1, 31, int.MinValue)]
    public void LeftShift_ValidShift_ReturnsExpected(int a, int n, int expected)
        => Assert.Equal(expected, BitwiseOperators.LeftShift(a, n));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    [InlineData(int.MinValue)]
    public void LeftShift_OutOfRange_Throws(int n)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitwiseOperators.LeftShift(1, n));

    [Theory]
    [InlineData(-8, 1, -4)]
    [InlineData(8, 1, 4)]
    [InlineData(0, 0, 0)]
    [InlineData(int.MinValue, 31, -1)]
    public void ArithmeticRightShift_ValidShift_ReturnsExpected(int a, int n, int expected)
        => Assert.Equal(expected, BitwiseOperators.ArithmeticRightShift(a, n));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void ArithmeticRightShift_OutOfRange_Throws(int n)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitwiseOperators.ArithmeticRightShift(1, n));

    [Theory]
    [InlineData(-1, 1, int.MaxValue)]
    [InlineData(8, 1, 4)]
    [InlineData(0, 0, 0)]
    [InlineData(int.MinValue, 31, 1)]
    public void LogicalRightShift_ValidShift_ReturnsExpected(int a, int n, int expected)
        => Assert.Equal(expected, BitwiseOperators.LogicalRightShift(a, n));

    [Theory]
    [InlineData(-1)]
    [InlineData(32)]
    public void LogicalRightShift_OutOfRange_Throws(int n)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitwiseOperators.LogicalRightShift(1, n));

    [Theory]
    [InlineData(5, 8, "00000101")]
    [InlineData(0, 1, "0")]
    [InlineData(0, 32, "00000000000000000000000000000000")]
    [InlineData(-1, 32, "11111111111111111111111111111111")]
    [InlineData(5, 4, "0101")]
    public void ToBinaryString_VariousInputs_ReturnsExpected(int a, int width, string expected)
        => Assert.Equal(expected, BitwiseOperators.ToBinaryString(a, width));

    [Theory]
    [InlineData(0)]
    [InlineData(33)]
    [InlineData(-1)]
    public void ToBinaryString_InvalidWidth_Throws(int width)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BitwiseOperators.ToBinaryString(1, width));
}
