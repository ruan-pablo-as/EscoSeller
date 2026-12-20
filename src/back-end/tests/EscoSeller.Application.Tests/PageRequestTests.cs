namespace EscoSeller.Application.Tests;

public sealed class PageRequestTests
{
    [Theory]
    [InlineData(null, null, 0, 20)]
    [InlineData(3, 10, 20, 10)]
    [InlineData(0, 0, 0, 1)]
    [InlineData(-1, 500, 0, 100)]
    public void PageRequest_StaysInsideTheLimits(int? number, int? size, int expectedItemsToSkip, int expectedSize)
    {
        var page = new PageRequest(number, size);

        page.ItemsToSkip.ShouldBe(expectedItemsToSkip);
        page.Size.ShouldBe(expectedSize);
    }
}
