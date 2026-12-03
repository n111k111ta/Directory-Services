using DirectoryService.Domain;
using DirectoryService.Domain.utilities;
using DirectoryService.Domain.valueObject;

namespace Test;

internal static class TestData
{
    public static NotEmptyString Text(string value) => NotEmptyString.Create(value);

    public static EntityLifeTime Life(bool archived = false)
    {
        var date = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return EntityLifeTime.Create(date, archived ? date.AddDays(1) : null, date);
    }

    public static Location Location(string address = "Улица 10", bool archived = false)
    {
        return DirectoryService.Domain.Location.Create(new LocationId(), Text("Офис"), Text(address),
            ianaTimezone.Create(Text("Europe/Moscow")), Life(archived));
    }

    public static Task<Position> Position(string name = "Должность 1", bool archived = false)
    {
        return DirectoryService.Domain.Position.Create(Text(name), Text("Описание"), new PositionId(),
            Life(archived), new PositionNameChecker([]));
    }

    public static Task<Department> Department(string name = "Отдел 1", bool archived = false)
    {
        return DirectoryService.Domain.Department.Create(new DepartmentId(), Text(name), Text(name),
            null, new DepartmentPath(Text(name)), 0, Life(archived), new DepartmentNameChecker([]));
    }
}
