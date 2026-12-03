using DirectoryService.Domain;
using static Test.TestData;

namespace Test;

public class DepartmentTests
{
    [Fact]
    public async Task Should_Update_Department()
    {
        var department = await Department();
        await department.Update(new(Text("Отдел 2"), Text("test2")), new DepartmentNameChecker([department]));

        Assert.Equal("Отдел 2", department.Name.Value);
        Assert.Equal("test2", department.Identifier.Value);
        Assert.True(department.EntityLifeTime.UpdatedAt > Life().UpdatedAt);
    }

    [Fact]
    public async Task Should_Throw_When_Creating_Duplicate_Name()
    {
        var existing = await Department();
        await Assert.ThrowsAsync<InvalidOperationException>(() => DirectoryService.Domain.Department.Create(
            new DepartmentId(), existing.Name, Text("test"), null,
            new DepartmentPath(Text("test")), 0, Life(), new DepartmentNameChecker([existing])));
    }

    [Fact]
    public async Task Should_Throw_When_Updating_To_Duplicate_Name()
    {
        var department = await Department();
        var existing = await Department("Отдел 2");
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            department.Update(new(existing.Name, null), new DepartmentNameChecker([department, existing])));
    }

    [Fact]
    public async Task Should_Throw_When_Department_Is_Archived()
    {
        var department = await Department(archived: true);
        await Assert.ThrowsAsync<Exception>(() =>
            department.Update(new(Text("Новое"), null), new DepartmentNameChecker([])));
    }

    [Fact]
    public async Task Should_Attach_Child_To_Parent()
    {
        var parent = await Department("parent");
        var child = await Department("child");
        parent.AddChilde(child);

        Assert.Equal(parent.Id, child.ParentId);
        Assert.Equal("parent.child", child.Path.Path.Value);
        Assert.Equal(1, child.Depth);
        Assert.Single(parent.Children);
    }

    [Fact]
    public async Task Should_Throw_When_Attaching_To_Self()
    {
        var department = await Department();
        Assert.Throws<InvalidOperationException>(() => department.AddChilde(department));
    }

    [Fact]
    public async Task Should_Throw_When_Attaching_Child_Twice()
    {
        var parent = await Department("parent");
        var child = await Department("child");
        parent.AddChilde(child);
        Assert.Throws<InvalidOperationException>(() => parent.AddChilde(child));
    }
}
