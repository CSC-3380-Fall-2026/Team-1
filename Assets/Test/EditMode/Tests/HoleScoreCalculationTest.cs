
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Contains multiple unit tests for the GameMaster scoring calculations
/// </summary>
public class HoleScoreCalculationTest
{
    // allows a small difference when comparing floating point scores
    private const float Tolerance = 0.5f;

    // objects needed to test the gamemaster scoring function
    private GameMaster _gameMaster;
    private Course _course;
    private Hole _hole;

    /// <summary>
    /// Creates a temporary hole, course, and gamemaster before each test
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        // creates a hole with known scoring values
        _hole = ScriptableObject.CreateInstance<Hole>();
        _hole.BaseScore = 100000f;
        _hole.ShotCountScoreFactor = 0.9f;
        _hole.TimeSpentScoreFactor = 0.99f;

        // creates a course containing the test hole
        _course = ScriptableObject.CreateInstance<Course>();
        _course.Holes = new Hole[] { _hole };

        // creates a gamemaster object for testing
        _gameMaster = new GameObject("GameMaster").AddComponent<GameMaster>();

        /*
        Reflection is used here to access the private _currentCourse field in
        GameMaster. This allows the test to assign a temporary course without
        changing the accessibility of the original GameMaster variable.
        */

        FieldInfo courseField = typeof(GameMaster).GetField(
            "_currentCourse",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        courseField.SetValue(_gameMaster, _course);
    }

    /// <summary>
    /// Removes temporary test objects after each test
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_gameMaster.gameObject);
        Object.DestroyImmediate(_course);
        Object.DestroyImmediate(_hole);
    }

    /// <summary>
    /// Verifies that no shots and no time spent return the base score
    /// </summary>
    [Test]
    public void CalculateScore_NoShotsNoTime_ReturnsBaseScore()
    {
        Assert.AreEqual(100000f, _gameMaster.CalculateScore(0, 0f), Tolerance);
    }

    /// <summary>
    /// Verifies that one shot applies the shot score factor once
    /// </summary>
    [Test]
    public void CalculateScore_OneShot_AppliesShotFactorOnce()
    {
        Assert.AreEqual(90000f, _gameMaster.CalculateScore(1, 0f), Tolerance);
    }

    /// <summary>
    /// Verifies that one second applies the time score factor
    /// </summary>
    [Test]
    public void CalculateScore_Time_AppliesTimeFactor()
    {
        Assert.AreEqual(99000f, _gameMaster.CalculateScore(0, 1f), Tolerance);
    }

    /// <summary>
    /// Verifies that both shots and time affect the final score
    /// </summary>
    [Test]
    public void CalculateScore_ShotsAndTime_AppliesBothFactors()
    {
        Assert.AreEqual(79388.1f, _gameMaster.CalculateScore(2, 2f), Tolerance);
    }

    /// <summary>
    /// Verifies that taking more time results in a lower score
    /// </summary>
    [Test]
    public void CalculateScore_MoreTime_GivesLowerScore()
    {
        /*
        The scoring function is called twice with the same number of shots
        but different completion times to verify that taking longer reduces
        the final score.
        */

        float quick = _gameMaster.CalculateScore(1, 5f);
        float slow = _gameMaster.CalculateScore(1, 30f);

        Assert.Less(slow, quick);
    }
}
