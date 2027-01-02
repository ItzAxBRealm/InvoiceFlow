using InvoiceFlow.Domain.Validation;

namespace InvoiceFlow.Tests;

public class AbnTests
{
    [Theory]
    [InlineData("51824753556", true)]
    [InlineData("51 824 753 556", true)]
    [InlineData("53004085616", true)]
    [InlineData("51824753557", false)]
    [InlineData("5182475355", false)]
    [InlineData("518247535566", false)]
    [InlineData("5182475355A", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_checks_length_digits_and_checksum(string? value, bool expected) =>
        Assert.Equal(expected, Abn.IsValid(value));

    [Theory]
    [InlineData(" 51 824 753 556 ", "51824753556")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void Normalise_removes_spaces_and_turns_blank_into_null(string? value, string? expected) =>
        Assert.Equal(expected, Abn.Normalise(value));
}
