using EscoSeller.Domain;

namespace EscoSeller.Domain.Tests;

public sealed class MultilineTextTests
{
    [Fact]
    public void HasInvalidCharacters_WithLineBreaksAndTabs_IsFalse()
    {
        MultilineText.HasInvalidCharacters("Massa vermelha\r\ncom\tgotas").ShouldBeFalse();
    }

    [Theory]
    [InlineData("Massa\0vermelha")]
    [InlineData("Massa\u202Evermelha")]
    public void HasInvalidCharacters_WithAnInvisibleCharacter_IsTrue(string text)
    {
        MultilineText.HasInvalidCharacters(text).ShouldBeTrue();
    }
}
