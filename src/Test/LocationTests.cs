using DirectoryService.Domain.valueObject;
using static Test.TestData;

namespace Test;

public class LocationTests
{
    [Fact]
    public void Should_Update_Location()
    {
        var location = Location();
        location.UpdateLocation(new(ianaTimezone.Create(Text("Asia/Krasnoyarsk")), Text("Склад"), Text("Улица 20")));

        Assert.Equal("Склад", location.Name.Value);
        Assert.Equal("Улица 20", location.Address.Value);
        Assert.Equal("Asia/Krasnoyarsk", location.Timezone.Value.Value);
        Assert.True(location.EntityLifeTime.UpdatedAt > Life().UpdatedAt);
    }

    [Fact]
    public void Should_Throw_When_Location_Is_Archived()
    {
        var location = Location(archived: true);
        Assert.Throws<Exception>(() => location.UpdateLocation(new(null, Text("Новое"), null)));
        Assert.Equal("Офис", location.Name.Value);
    }

    [Fact]
    public void Should_Throw_When_Update_Is_Empty()
    {
        var location = Location();
        Assert.Throws<Exception>(() => location.UpdateLocation(new(null, null, null)));
    }
}
