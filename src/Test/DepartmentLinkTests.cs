using static Test.TestData;

namespace Test;

public class DepartmentLinkTests
{
    [Fact]
    public async Task Should_Allow_Sharing_Locations_And_Positions()
    {
        var first = await Department("Отдел 1");
        var second = await Department("Отдел 2");
        var location = Location();
        var position = await Position();

        first.AddLocation(location);
        second.AddLocation(location);
        first.AddPosition(position);
        second.AddPosition(position);
        first.AddLocation(Location("Улица 20"));
        first.AddPosition(await Position("Должность 2"));

        Assert.Equal(2, first.Locations.Count);
        Assert.Equal(2, first.Positions.Count);
        Assert.Equal(location.Id, Assert.Single(second.Locations).LocationId);
        Assert.Equal(position.Id, Assert.Single(second.Positions).PositionId);
    }

    [Fact]
    public async Task Should_Throw_When_Adding_Duplicate_Location()
    {
        var department = await Department();
        var location = Location();
        department.AddLocation(location);

        Assert.Throws<InvalidOperationException>(() => department.AddLocation(location));
        Assert.Throws<InvalidOperationException>(() => department.AddLocation(Location()));
        Assert.Single(department.Locations);
    }

    [Fact]
    public async Task Should_Throw_When_Adding_Duplicate_Position()
    {
        var department = await Department();
        var position = await Position();
        var sameName = await Position();
        department.AddPosition(position);

        Assert.Throws<InvalidOperationException>(() => department.AddPosition(position));
        Assert.Throws<InvalidOperationException>(() => department.AddPosition(sameName));
        Assert.Single(department.Positions);
    }

    [Fact]
    public async Task Should_Throw_When_Adding_To_Archived_Department()
    {
        var department = await Department(archived: true);
        var position = await Position();

        Assert.Throws<Exception>(() => department.AddLocation(Location()));
        Assert.Throws<Exception>(() => department.AddPosition(position));
    }
}
