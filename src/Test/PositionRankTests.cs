using static Test.TestData;

namespace Test;

public class PositionRankTests
{
    [Fact]
    public async Task Should_Assign_Next_Rank()
    {
        var department = await Department();
        department.AddPosition(await Position("Должность 1"));
        department.AddPosition(await Position("Должность 2"));

        Assert.Equal(new[] { 1, 2 }, department.Positions.Select(x => x.Rank));
    }

    [Fact]
    public async Task Should_Throw_When_Rank_Is_Already_Taken()
    {
        var department = await Department();
        department.AddPosition(await Position("Должность 1"), 1);
        var position = await Position("Должность 2");

        Assert.Throws<InvalidOperationException>(() => department.AddPosition(position, 1));
        Assert.Single(department.Positions);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2)]
    public async Task Should_Throw_When_Rank_Is_Invalid(int rank)
    {
        var department = await Department();
        var position = await Position();
        Assert.Throws<ArgumentOutOfRangeException>(() => department.AddPosition(position, rank));
    }

    [Theory]
    [InlineData(0, 3, 3, 1, 2)]
    [InlineData(2, 1, 2, 3, 1)]
    public async Task Should_Shift_Ranks_When_Moving(int index, int rank, int firstRank, int secondRank, int thirdRank)
    {
        var department = await Department();
        var first = await Position("Должность 1");
        var second = await Position("Должность 2");
        var third = await Position("Должность 3");
        department.AddPosition(first);
        department.AddPosition(second);
        department.AddPosition(third);
        var positions = department.Positions.ToArray();

        department.MovePosition(positions[index].PositionId, rank);

        Assert.Equal(new[] { firstRank, secondRank, thirdRank }, positions.Select(x => x.Rank));
    }

    [Fact]
    public async Task Should_Keep_Ranks_In_Other_Department()
    {
        var first = await Department("Отдел 1");
        var second = await Department("Отдел 2");
        var position1 = await Position("Должность 1");
        var position2 = await Position("Должность 2");
        first.AddPosition(position1);
        first.AddPosition(position2);
        second.AddPosition(position1);
        second.AddPosition(position2);

        first.MovePosition(position1.Id, 2);

        Assert.Equal(new[] { 2, 1 }, first.Positions.Select(x => x.Rank));
        Assert.Equal(new[] { 1, 2 }, second.Positions.Select(x => x.Rank));
    }
}
