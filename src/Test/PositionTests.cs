using DirectoryService.Domain;
using static Test.TestData;

namespace Test;

public class PositionTests
{
    [Fact]
    public async Task Should_Create_When_Name_Is_Unique()
    {
        var position = await Position("Должность 1");
        Assert.Equal("Должность 1", position.Name.Value);
    }

    [Fact]
    public async Task Should_Throw_When_Creating_Duplicate_Name()
    {
        var existing = await Position();
        await Assert.ThrowsAsync<InvalidOperationException>(() => DirectoryService.Domain.Position.Create(
            existing.Name, Text("Описание"), new PositionId(), Life(), new PositionNameChecker([existing])));
    }

    [Fact]
    public async Task Should_Update_Position()
    {
        var position = await Position();
        await position.Update(new(Text("Должность 2"), Text("Новое описание")), new PositionNameChecker([position]));

        Assert.Equal("Должность 2", position.Name.Value);
        Assert.Equal("Новое описание", position.Description.Value);
        Assert.True(position.EntityLifeTime.UpdatedAt > Life().UpdatedAt);
    }

    [Fact]
    public async Task Should_Throw_When_Updating_To_Duplicate_Name()
    {
        var position = await Position();
        var existing = await Position("Должность 2");
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            position.Update(new(existing.Name, null), new PositionNameChecker([position, existing])));
        Assert.Equal("Должность 1", position.Name.Value);
    }

    [Fact]
    public async Task Should_Throw_When_Position_Is_Archived()
    {
        var position = await Position(archived: true);
        var checker = new PositionNameChecker([]);
        await Assert.ThrowsAsync<Exception>(() => position.Update(new(Text("Новое"), null), checker));
        await Assert.ThrowsAsync<Exception>(() => position.ChangeName(Text("Новое"), checker));
    }
}
