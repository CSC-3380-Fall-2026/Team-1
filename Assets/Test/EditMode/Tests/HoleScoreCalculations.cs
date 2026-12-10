
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Contains multiple unit tests for verifying the hole score calculation
/// </summary>
public class HoleScoreCalculationTest
{
    private const float Tolerance = 0.5f;

    private Hole _hole;

    /// <summary>
    /// Creates a temporary hole with known scoring values before each test
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _hole = ScriptableObject.CreateInstance<Hole>();
        _hole.BaseScore = 100000f;
        _hole.ShotCountScoreFactor = 0.9f;
        _hole.TimeSpentScoreFactor = 0.99f;
        _hole.TimeScoreInterval = 1.0f;
        
    }

    /// <summary>
    /// Removes the temporary hole after each test
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_hole);
    }

    /// <summary>
    /// Verifies that the base score remains unchanged when no shots or time are used
    /// </summary>
    [Test]
    public void CalculateScore_NoShotsNoTime_ReturnsBaseScore()
    {
        Assert.AreEqual(100000f, _hole.CalculateScore(0, 0f), Tolerance);
    }

    /// <summary>
    /// Verifies that taking one shot applies the shot count score factor once
    /// </summary>
    [Test]
    public void CalculateScore_OneShot_AppliesShotFactorOnce()
    {
        Assert.AreEqual(90000f, _hole.CalculateScore(1, 0f), Tolerance);
    }

    /// <summary>
    /// Verifies that the time factor decreases the score once for each elapsed second
    /// </summary>
    [Test]
    public void CalculateScore_DefaultInterval_AppliesTimeFactorPerSecond()
    {
        /*
        The default time interval is one second, so the score is multiplied
        by the time factor once for every second that passes
        */
        Assert.AreEqual(99000f, _hole.CalculateScore(0, 1f), Tolerance);
        Assert.AreEqual(97029.9f, _hole.CalculateScore(0, 3f), Tolerance);
    }

    /// <summary>
    /// Verifies that both the shot count and time factors decrease the score
    /// </summary>
    [Test]
    public void CalculateScore_ShotsAndTime_AppliesBothFactors()
    {
        // Applies the shot count factor twice and the time factor twice
        Assert.AreEqual(79388.1f, _hole.CalculateScore(2, 2f), Tolerance);
    }

    /// <summary>
    /// Verifies that a longer time interval causes the score to decrease less often
    /// </summary>
    [Test]
    public void CalculateScore_LongerInterval_DecreasesLessOften()
    {
        // Changes the time interval so the score decreases once every five seconds
        _hole.TimeScoreInterval = 5.0f;

        Assert.AreEqual(99000f, _hole.CalculateScore(0, 5f), Tolerance);
        Assert.AreEqual(98010f, _hole.CalculateScore(0, 10f), Tolerance);
    }

    /// <summary>
    /// Verifies that taking more time to complete a hole results in a lower score
    /// </summary>
    [Test]
    public void CalculateScore_MoreTime_GivesLowerScore()
    {
        float quick = _hole.CalculateScore(1, 5f);
        float slow = _hole.CalculateScore(1, 30f);

        Assert.Less(slow, quick);
    }

    /// <summary>
    /// Verifies that an invalid time interval falls back to one second without producing an invalid score
    /// </summary>
    [Test]
    public void CalculateScore_InvalidInterval_FallsBackToOneSecond()
    {
        // Sets the interval to zero to test the fallback behavior
        _hole.TimeScoreInterval = 0f;

        float score = _hole.CalculateScore(0, 2f);

        // Verifies that the calculation does not produce NaN or infinity
        Assert.IsFalse(float.IsNaN(score));
        Assert.IsFalse(float.IsInfinity(score));
        Assert.AreEqual(98010f, score, Tolerance);
    }
}
