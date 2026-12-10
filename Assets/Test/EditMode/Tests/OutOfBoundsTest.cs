
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using System.Reflection;

/// <summary>
/// Tests the OutOfBounds system to verify that balls are reset correctly
/// when they leave the playable area.
/// </summary>
public class OutOfBoundsTests
{
    // our test objects
    private GameObject gameMasterObject;
    private GameObject outOfBoundsObject;
    private GameObject resetPoint;
    private GameObject holeDataObject;
    private GameObject ball;
    private OutOfBounds outOfBounds;

    // physics settings
    private float originalTimeScale;
    private float originalFixedDeltaTime;

    /// <summary>
    /// Creates and initializes the GameMaster, HoleData, reset point,
    /// OutOfBounds object, and test ball needed for each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;
        originalFixedDeltaTime = Time.fixedDeltaTime;

        gameMasterObject = Object.Instantiate(
            Resources.Load<GameObject>("GameMaster")
        );

        GameMaster gameMaster = gameMasterObject.GetComponent<GameMaster>();
        gameMaster.enabled = false;

        // manually initialize the game master singleton
        typeof(GameMaster)
            .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(gameMaster, null);

        // load the reset point prefab
        resetPoint = Object.Instantiate(
            Resources.Load<GameObject>("Reset Point")
        );

        resetPoint.transform.position = new Vector2(5f, 5f);

        // initialize holedata and assign the reset location
        holeDataObject = new GameObject("Test Hole Data");
        HoleData holeData = holeDataObject.AddComponent<HoleData>();

        typeof(HoleData)
            .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(holeData, null);

        holeData.ResetLocationObjects = new GameObject[] { resetPoint };

        // create the out of bounds object
        outOfBoundsObject = new GameObject("Test Out Of Bounds");
        outOfBounds = outOfBoundsObject.AddComponent<OutOfBounds>();

        // use reset point id 0
        typeof(OutOfBounds)
            .GetField("_resetPointsIDs", BindingFlags.NonPublic | BindingFlags.Instance)
            .SetValue(outOfBounds, new int[] { 0 });

        // create the test ball
        ball = new GameObject("Test Ball");
        ball.tag = "Ball";
        ball.AddComponent<CircleCollider2D>();
        ball.AddComponent<Rigidbody2D>();

        gameMaster.ResetObstructionLayers = 0;
    }

    /// <summary>
    /// Restores the original physics settings, destroys the test objects,
    /// and resets the GameMaster and HoleData singletons after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Time.timeScale = originalTimeScale;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        if (ball != null)
            Object.DestroyImmediate(ball);

        if (resetPoint != null)
            Object.DestroyImmediate(resetPoint);

        if (holeDataObject != null)
            Object.DestroyImmediate(holeDataObject);

        if (outOfBoundsObject != null)
            Object.DestroyImmediate(outOfBoundsObject);

        if (gameMasterObject != null)
            Object.DestroyImmediate(gameMasterObject);

        // reset singletons between tests
        typeof(GameMaster)
            .GetProperty("Instance")
            .GetSetMethod(true)
            .Invoke(null, new object[] { null });

        typeof(HoleData)
            .GetProperty("Instance")
            .GetSetMethod(true)
            .Invoke(null, new object[] { null });
    }

    /// <summary>
    /// Finds and invokes the private OutOfBounds trigger method
    /// to simulate a collider entering the out-of-bounds area.
    /// </summary>
    private void TriggerOutOfBounds(Collider2D collider)
    {
        MethodInfo triggerMethod = typeof(OutOfBounds).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        Assert.IsNotNull(triggerMethod, "OutOfBounds trigger method was not found");

        triggerMethod.Invoke(outOfBounds, new object[] { collider });
    }

    /// <summary>
    /// Tests that a ball entering the out-of-bounds area
    /// is moved to the designated reset point.
    /// </summary>
    [Test]
    public void BallEnteringOutOfBoundsIsReset()
    {
        ball.transform.position = new Vector2(20f, 20f);

        TriggerOutOfBounds(ball.GetComponent<Collider2D>());

        Assert.AreEqual(
            resetPoint.transform.position,
            ball.transform.position,
            "The ball should be moved to the reset point"
        );
    }

    /// <summary>
    /// Tests that an object without the Ball tag
    /// is not moved to the reset point.
    /// </summary>
    [Test]
    public void NonBallObjectIsNotReset()
    {
        GameObject otherObject = new GameObject("Test Other Object");
        otherObject.transform.position = new Vector2(20f, 20f);
        CircleCollider2D otherCollider = otherObject.AddComponent<CircleCollider2D>();

        Vector3 originalPosition = otherObject.transform.position;

        TriggerOutOfBounds(otherCollider);

        Assert.AreEqual(
            originalPosition,
            otherObject.transform.position,
            "An object without the Ball tag should not be reset"
        );

        Object.DestroyImmediate(otherObject);
    }

    /// <summary>
    /// Tests that resetting a ball clears its linear
    /// and angular velocity.
    /// </summary>
    [Test]
    public void ResetBallClearsVelocity()
    {
        Rigidbody2D ballRigidbody = ball.GetComponent<Rigidbody2D>();

        ballRigidbody.linearVelocity = new Vector2(10f, 5f);
        ballRigidbody.angularVelocity = 10f;

        TriggerOutOfBounds(ball.GetComponent<Collider2D>());

        Assert.AreEqual(
            Vector2.zero,
            ballRigidbody.linearVelocity,
            "The ball's linear velocity should be cleared"
        );

        Assert.AreEqual(
            0f,
            ballRigidbody.angularVelocity,
            "The ball's angular velocity should be cleared"
        );
    }

    /// <summary>
    /// Tests that repeatedly triggering the out-of-bounds event
    /// does not cause errors and continues to reset the ball correctly.
    /// </summary>
    [Test]
    public void RepeatedOutOfBoundsEventsDoNotThrowErrors()
    {
        Collider2D ballCollider = ball.GetComponent<Collider2D>();

        Assert.DoesNotThrow(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                ball.transform.position = new Vector2(20f + i, 20f + i);
                TriggerOutOfBounds(ballCollider);
            }
        });

        Assert.AreEqual(
            resetPoint.transform.position,
            ball.transform.position,
            "The ball should still reset correctly after repeated events"
        );
    }
}
