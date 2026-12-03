using DirectoryService.Domain.valueObject;
using static Test.TestData;

namespace Test;

public class IanaTimezoneTests
{
    [Theory]
    [InlineData("Europe/Moscow")]
    [InlineData("Asia/Krasnoyarsk")]
    public void Should_Create_When_Format_Is_Valid(string value)
    {
        Assert.Equal(value, ianaTimezone.Create(Text(value)).Value.Value);
    }

    [Theory]
    [InlineData("Ru")]
    [InlineData("Europe/")]
    [InlineData("/Moscow")]
    public void Should_Throw_When_Format_Is_Invalid(string value)
    {
        Assert.Throws<ArgumentException>(() => ianaTimezone.Create(Text(value)));
    }
}
