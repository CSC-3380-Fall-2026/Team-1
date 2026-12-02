using NUnit.Framework;
using UnityEngine;

public class HoleScoreCalculationTest
{
    // this will allow  a small difference when comparing floating point scores
    private const float Tolerance = 0.5f;

    // these are the objects needed to test the gamemaster scoring function
    private GameMaster _gameMaster;
    private Course _course;
    private Hole _hole;

    // creates a test hole and gmemaster before each of test
    [SetUp]
    public void SetUp()
    {
        // creates a hole with the known scoring values
        _hole = ScriptableObject.CreateInstance<Hole>();
        _hole.BaseScore = 100000f;
        _hole.ShotCountScoreFactor = 0.9f;
        _hole.TimeSpentScoreFactor = 0.99f;

        // creates a course containing the test hole
        _course = ScriptableObject.CreateInstance<Course>();
        _course.Holes = new Hole[] { _hole };

        // creates a gamemaster object for testing
        _gameMaster = new GameObject("GameMaster").AddComponent<GameMaster>();

        // gives the gamemaster the course containing the test hole
        var courseField = typeof(GameMaster).GetField(
            "_currentCourse",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        courseField.SetValue(_gameMaster, _course);
    }

    // deletes the test objects after each test
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_gameMaster.gameObject);
        Object.DestroyImmediate(_course);
        Object.DestroyImmediate(_hole);
    }

    // checks that none of the shots and no time spent return the base score
    [Test]
    public void CalculateScore_NoShotsNoTime_ReturnsBaseScore()
    {
        Assert.AreEqual(100000f, _gameMaster.CalculateScore(0, 0f), Tolerance);
    }

    // checks that one shot applies the shot score factor only once
    [Test]
    public void CalculateScore_OneShot_AppliesShotFactorOnce()
    {
        Assert.AreEqual(90000f, _gameMaster.CalculateScore(1, 0f), Tolerance);
    }

    // checks that one second applies the time score factor
    [Test]
    public void CalculateScore_Time_AppliesTimeFactor()
    {
        Assert.AreEqual(99000f, _gameMaster.CalculateScore(0, 1f), Tolerance);
    }

    // checks that both shots and time affect the final score
    [Test]
    public void CalculateScore_ShotsAndTime_AppliesBothFactors()
    {
        Assert.AreEqual(79388.1f, _gameMaster.CalculateScore(2, 2f), Tolerance);
    }

    // checks that taking more time results in a lower score
    [Test]
    public void CalculateScore_MoreTime_GivesLowerScore()
    {
        float quick = _gameMaster.CalculateScore(1, 5f);
        float slow = _gameMaster.CalculateScore(1, 30f);

        Assert.Less(slow, quick);
    }
}