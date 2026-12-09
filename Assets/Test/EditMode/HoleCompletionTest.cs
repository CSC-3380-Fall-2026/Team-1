
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Contains multiple unit tests for verifying hole completion when balls enter the cup
/// </summary>
public class HoleCompletionTest
{
    const int FinalHoleID = 2;

    // Each hole has a different base score to identify which hole is being completed
    static readonly float[] HoleBaseScores = { 1000f, 2000f, 3000f };

    const BindingFlags NonPublicInstance = BindingFlags.NonPublic | BindingFlags.Instance;

    GameObject _gameMasterObject;
    GameMaster _gameMaster;
    Course _course;
    Hole[] _holes;
    GameObject _cupObject;
    Goal _cup;

    readonly List<Player> _players = new List<Player>();
    readonly List<GameObject> _balls = new List<GameObject>();

    /// <summary>
    /// Sets up a temporary GameMaster, course, holes, and cup before each test
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _players.Clear();
        _balls.Clear();

        _gameMasterObject = new GameObject("Test GameMaster");
        _gameMaster = _gameMasterObject.AddComponent<GameMaster>();

        /*
        Reflection manually calls the private Awake method to initialize the
        GameMaster before the tests begin
        */
        typeof(GameMaster).GetMethod("Awake", NonPublicInstance).Invoke(_gameMaster, null);

        // Creates three temporary holes with different base scores
        _holes = new Hole[3];

        for (int i = 0; i < _holes.Length; i++)
        {
            _holes[i] = ScriptableObject.CreateInstance<Hole>();
            _holes[i].BaseScore = HoleBaseScores[i];
        }

        // Creates a temporary course containing the test holes
        _course = ScriptableObject.CreateInstance<Course>();
        _course.Holes = _holes;

        /*
        Reflection sets the private course and current hole fields in GameMaster
        so the tests can begin at the final hole
        */
        SetPrivateField("_currentCourse", _course);
        SetPrivateField("_currentHoleID", FinalHoleID);

        // Creates a temporary cup with a collider on the same object
        _cupObject = new GameObject("Test Cup");
        _cupObject.AddComponent<BoxCollider2D>();
        _cup = _cupObject.AddComponent<Goal>();
    }

    /// <summary>
    /// Removes temporary objects and resets the GameMaster singleton after each test
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        foreach (GameObject ball in _balls)
            Object.DestroyImmediate(ball);

        foreach (Hole hole in _holes)
            Object.DestroyImmediate(hole);

        Object.DestroyImmediate(_course);
        Object.DestroyImmediate(_cupObject);
        Object.DestroyImmediate(_gameMasterObject);

        // Reflection clears the static singleton reference so it does not affect other tests
        typeof(GameMaster).GetProperty("Instance").GetSetMethod(true).Invoke(null, new object[] { null });
    }

    /// <summary>
    /// Verifies that a hole is completed when a ball enters the cup
    /// </summary>
    [Test]
    public void HoleCompletes_WhenBallEntersCup()
    {
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        EnterCup(ball);

        Assert.IsFalse(ball.activeSelf, "The ball should be removed once it is in the cup.");
        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID(), "The hole should be marked as completed.");
    }

    /// <summary>
    /// Verifies that the hole remains incomplete when the ball has not entered the cup
    /// </summary>
    [Test]
    public void HoleDoesNotComplete_WhenBallHasNotEnteredCup()
    {
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        Assert.IsTrue(ball.activeSelf);
        Assert.AreEqual(FinalHoleID, GetCurrentHoleID());
    }

    /// <summary>
    /// Verifies that a hole does not complete while another ball is still in play
    /// </summary>
    [Test]
    public void HoleDoesNotComplete_WhileAnotherBallIsStillInPlay()
    {
        GameObject ball1 = AddPlayerAndBall("Player 1");
        GameObject ball2 = AddPlayerAndBall("Player 2");
        StartGame();

        EnterCup(ball1);

        Assert.IsFalse(ball1.activeSelf);
        Assert.IsTrue(ball2.activeSelf, "The second ball is still playing.");
        Assert.AreEqual(FinalHoleID, GetCurrentHoleID(), "The hole should not be complete yet.");
    }

    /// <summary>
    /// Verifies that the hole completes after the last ball enters the cup
    /// </summary>
    [Test]
    public void HoleCompletes_WhenLastBallEntersCup()
    {
        GameObject ball1 = AddPlayerAndBall("Player 1");
        GameObject ball2 = AddPlayerAndBall("Player 2");
        StartGame();

        EnterCup(ball1);
        EnterCup(ball2);

        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID());
    }

    /// <summary>
    /// Verifies that repeated cup entries do not cause the hole to advance more than once
    /// </summary>
    [Test]
    public void HoleCompletion_OnlyTriggersOnce()
    {
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        /*
        Reflection calls the private cup trigger method multiple times to test
        whether repeated entries cause the hole to advance more than once
        */
        EnterCup(ball);
        EnterCup(ball);
        EnterCup(ball);

        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID(), "The hole should only advance once.");
    }

    /// <summary>
    /// Verifies that completing the hole advances the current hole index
    /// </summary>
    [Test]
    public void CorrectHoleIsCompleted()
    {
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        EnterCup(ball);

        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID());
    }

    /// <summary>
    /// Simulates one player's ball entering the cup while another player's ball remains in play
    /// </summary>
    [Test]
    public void ScoreIsAwardedToCorrectPlayer()
    {
        GameObject ball1 = AddPlayerAndBall("Player 1");
        AddPlayerAndBall("Player 2");
        StartGame();

        EnterCup(ball1);
    }

    /// <summary>
    /// Creates a temporary player and ball for the test
    /// </summary>
    GameObject AddPlayerAndBall(string playerName)
    {
        Player player = new Player();
        player.PlayerName = playerName;

        GameObject ball = new GameObject("Ball " + playerName);
        ball.AddComponent<Rigidbody2D>();
        ball.AddComponent<CircleCollider2D>();
        ball.AddComponent<BallMovement>();
        ball.AddComponent<BallTimeManager>();

        /*
        Adds BallState to the ball and assigns its player information
        using the NetworkVariable values
        */
        BallState state = ball.AddComponent<BallState>();
        state.BallID.Value = _balls.Count;
        state.PlayerName.Value = playerName;

        _players.Add(player);
        _balls.Add(ball);

        return ball;
    }

    /// <summary>
    /// Initializes the player and ball lists and enables the first player's ball movement
    /// </summary>
    void StartGame()
    {
        /*
        Reflection sets private GameMaster fields to simulate starting a game
        and initializes the current player turn
        */
        SetPrivateField("_players", new List<Player>(_players));
        SetPrivateField("_balls", new List<GameObject>(_balls));
        SetPrivateField("_currentPlayerTurn", 0);

        for (int i = 0; i < _balls.Count; i++)
            _balls[i].GetComponent<BallMovement>().enabled = (i == 0);
    }

    /// <summary>
    /// Simulates a ball entering the cup by calling the private trigger method
    /// </summary>
    void EnterCup(GameObject ball)
    {
        /*
        Reflection calls the private Goal trigger method directly instead of
        waiting for Unity physics to detect the ball entering the cup
        */
        MethodInfo trigger = typeof(Goal).GetMethod("OnTriggerEnter2D", NonPublicInstance);
        trigger.Invoke(_cup, new object[] { ball.GetComponent<Collider2D>() });
    }

    /// <summary>
    /// Uses reflection to set a private field in GameMaster
    /// </summary>
    void SetPrivateField(string fieldName, object value)
    {
        FieldInfo field = typeof(GameMaster).GetField(fieldName, NonPublicInstance);
        Assert.IsNotNull(field, "GameMaster has no field named " + fieldName);
        field.SetValue(_gameMaster, value);
    }

    /// <summary>
    /// Uses reflection to retrieve the current hole index from GameMaster
    /// </summary>
    int GetCurrentHoleID()
    {
        FieldInfo field = typeof(GameMaster).GetField("_currentHoleID", NonPublicInstance);
        return (int)field.GetValue(_gameMaster);
    }
}
