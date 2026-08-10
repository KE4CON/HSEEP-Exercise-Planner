namespace ExercisePlanner.Domain.Tests;

public class ExerciseTypeTests
{
    [Theory]
    [InlineData(ExerciseType.Seminar)]
    [InlineData(ExerciseType.Workshop)]
    [InlineData(ExerciseType.TabletopExercise)]
    [InlineData(ExerciseType.Game)]
    public void Discussion_based_types_are_classified_as_discussion_based(ExerciseType type)
    {
        Assert.Equal(ExerciseDeliveryFamily.DiscussionBased, type.Family());
        Assert.True(type.IsDiscussionBased());
        Assert.False(type.IsOperationsBased());
    }

    [Theory]
    [InlineData(ExerciseType.Drill)]
    [InlineData(ExerciseType.FunctionalExercise)]
    [InlineData(ExerciseType.FullScaleExercise)]
    public void Operations_based_types_are_classified_as_operations_based(ExerciseType type)
    {
        Assert.Equal(ExerciseDeliveryFamily.OperationsBased, type.Family());
        Assert.True(type.IsOperationsBased());
        Assert.False(type.IsDiscussionBased());
    }

    [Fact]
    public void All_lists_every_exercise_type()
    {
        Assert.Equal(Enum.GetValues<ExerciseType>().Length, ExerciseTypes.All.Count);
        Assert.Equal(Enum.GetValues<ExerciseType>().ToHashSet(), ExerciseTypes.All.ToHashSet());
    }

    [Fact]
    public void Every_type_has_a_doctrine_name_and_a_family()
    {
        foreach (var type in ExerciseTypes.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(type.DoctrineName()));
            Assert.True(Enum.IsDefined(type.Family()));
        }
    }

    [Fact]
    public void Only_the_three_abbreviated_types_have_an_abbreviation()
    {
        Assert.Equal("TTX", ExerciseType.TabletopExercise.DoctrineAbbreviation());
        Assert.Equal("FE", ExerciseType.FunctionalExercise.DoctrineAbbreviation());
        Assert.Equal("FSE", ExerciseType.FullScaleExercise.DoctrineAbbreviation());

        Assert.Null(ExerciseType.Seminar.DoctrineAbbreviation());
        Assert.Null(ExerciseType.Workshop.DoctrineAbbreviation());
        Assert.Null(ExerciseType.Game.DoctrineAbbreviation());
        Assert.Null(ExerciseType.Drill.DoctrineAbbreviation());
    }
}
