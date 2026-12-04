
using NUnit.Framework;
using UnityEngine;


// tests the launch count system in the ballmovement file

public class BallMovementLaunchCountTest
{
    // these are the objects needed to test the ball's launch count
    private GameObject _ball;
    private BallMovement _ballMovement;

    // creates a new ball before each test
    [SetUp]
    public void SetUp()
    {
        _ball = new GameObject("Test Ball");
        _ball.AddComponent<Rigidbody2D>();
        _ball.AddComponent<CircleCollider2D>();
        _ballMovement = _ball.AddComponent<BallMovement>();
    }

    // removes the temporary ball after each test
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_ball);
    }

    // verifies that a new ball starts with 0 strokes
    [Test]
    public void NewGame_StartsWithZeroStrokes()
    {
        Assert.AreEqual(0, _ballMovement.LaunchCount);
    }

    // verifies that one launch increases the stroke count to 1
    [Test]
    public void OneShot_IncreasesStrokeCountToOne()
    {
        _ballMovement.LaunchCount++;

        Assert.AreEqual(1, _ballMovement.LaunchCount);
    }

    // verifies that two launches increase the stroke count to 2
    [Test]
    public void TwoShots_IncreaseStrokeCountToTwo()
    {
        _ballMovement.LaunchCount++;
        _ballMovement.LaunchCount++;

        Assert.AreEqual(2, _ballMovement.LaunchCount);
    }
}
