using DirectoryService.Domain.utilities;

namespace Test;

public class NotEmptyStringTests
{
    [Theory]
    [InlineData("Название")]
    [InlineData("Name")]
    public void Should_Create_When_ValidData(string value)
    {
        Assert.Equal(value, NotEmptyString.Create(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Should_Throw_When_String_Is_Empty(string value)
    {
        Assert.Throws<ArgumentException>(() => NotEmptyString.Create(value));
    }

    [Fact]
    public void Should_Throw_When_String_Is_Too_Long()
    {
        Assert.Throws<ArgumentException>(() => NotEmptyString.Create("Офис", 3));
    }
}
