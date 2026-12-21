using EscoSeller.Domain;

namespace EscoSeller.Domain.Tests;

public sealed class SingleLineTextTests
{
    [Theory]
    [InlineData("Cookie Red Velvet")]
    [InlineData("Pão de mel com limão")]
    [InlineData("Brownie 🍫 de chef 👩‍🍳")]
    public void HasInvalidCharacters_WithVisibleText_IsFalse(string text)
    {
        SingleLineText.HasInvalidCharacters(text).ShouldBeFalse();
    }

    [Theory]
    [InlineData("Recon\0tagem")]
    [InlineData("Recon\ntagem")]
    [InlineData("Recon\u0085tagem")]
    public void HasInvalidCharacters_WithAControlCharacter_IsTrue(string text)
    {
        SingleLineText.HasInvalidCharacters(text).ShouldBeTrue();
    }

    [Theory]
    [InlineData("Recon\u2028tagem")]
    [InlineData("Recon\u2029tagem")]
    public void HasInvalidCharacters_WithAUnicodeLineBreak_IsTrue(string text)
    {
        SingleLineText.HasInvalidCharacters(text).ShouldBeTrue();
    }

    [Theory]
    [InlineData("Ana\u061CSouza")]
    [InlineData("Ana\u200ESouza")]
    [InlineData("Ana\u200FSouza")]
    [InlineData("Ana\u202ASouza")]
    [InlineData("\u202EazuoS anA")]
    [InlineData("Ana\u2066Souza")]
    [InlineData("Ana\u2069Souza")]
    public void HasInvalidCharacters_WithADirectionMark_IsTrue(string text)
    {
        SingleLineText.HasInvalidCharacters(text).ShouldBeTrue();
    }
}
