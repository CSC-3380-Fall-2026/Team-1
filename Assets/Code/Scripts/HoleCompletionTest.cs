
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests that holes complete correctly when players reach the goal
/// and that scores are awarded to the correct players
/// </summary>
public class HoleCompletionTest
{
    // The index of the final hole in the course
    const int FinalHoleID = 2;

    // Different base scores are used to verify that the correct hole is completed
    static readonly float[] HoleBaseScores = { 1000f, 2000f, 3000f };

    // Binding flags used to access private GameMaster fields and methods
    const BindingFlags NonPublicInstance = BindingFlags.NonPublic | BindingFlags.Instance;

    // References to the GameMaster and temporary course objects
    GameObject _gameMasterObject;
    GameMaster _gameMaster;
    Course _course;
    Hole[] _holes;

    // References to the test cup and its Goal component
    GameObject _cupObject;
    Goal _cup;

    // Lists that keep track of the players and balls created during testing
    readonly List<Player> _players = new List<Player>();
    readonly List<GameObject> _balls = new List<GameObject>();

    /// <summary>
    /// Creates the GameMaster, course, holes, and cup before each test
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        // Clears the player and ball lists before each test
        _players.Clear();
        _balls.Clear();

        // Creates a GameMaster object and initializes its singleton reference
        _gameMasterObject = new GameObject("Test GameMaster");
        _gameMaster = _gameMasterObject.AddComponent<GameMaster>();
        typeof(GameMaster).GetMethod("Awake", NonPublicInstance).Invoke(_gameMaster, null);

        // Creates three temporary holes with different base scores
        _holes = new Hole[3];
        for (int i = 0; i < _holes.Length; i++)
        {
            _holes[i] = ScriptableObject.CreateInstance<Hole>();
            _holes[i].BaseScore = HoleBaseScores[i];
        }

        // Creates a course containing the three test holes
        _course = ScriptableObject.CreateInstance<Course>();
        _course.Holes = _holes;

        // Assigns the course and sets the current hole to the final hole
        SetPrivateField("_currentCourse", _course);
        SetPrivateField("_currentHoleID", FinalHoleID);

        // Creates a cup with a collider so the Goal component can detect a ball
        _cupObject = new GameObject("Test Cup");
        _cupObject.AddComponent<BoxCollider2D>();
        _cup = _cupObject.AddComponent<Goal>();
    }

    /// <summary>
    /// Destroys the temporary objects after each test
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        // Destroys all balls created during the test
        foreach (GameObject ball in _balls)
            Object.DestroyImmediate(ball);

        // Destroys all players created during the test
        foreach (Player player in _players)
            Object.DestroyImmediate(player);

        // Destroys all temporary holes and the course
        foreach (Hole hole in _holes)
            Object.DestroyImmediate(hole);

        Object.DestroyImmediate(_course);

        // Destroys the cup and GameMaster objects
        Object.DestroyImmediate(_cupObject);
        Object.DestroyImmediate(_gameMasterObject);

        // Clears the static GameMaster reference to prevent it from affecting other tests
        typeof(GameMaster).GetProperty("Instance").GetSetMethod(true).Invoke(null, new object[] { null });
    }

    /// <summary>
    /// Tests that a hole completes when a ball enters the cup
    /// </summary>
    [Test]
    public void HoleCompletes_WhenBallEntersCup()
    {
        // Creates a player and ball, then starts the game
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        // Simulates the ball entering the cup
        EnterCup(ball);

        // Confirms that the ball is deactivated and the hole advances
        Assert.IsFalse(ball.activeSelf, "The ball should be removed once it is in the cup.");
        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID(), "The hole should be marked as completed.");
    }

    /// <summary>
    /// Tests that a hole does not complete before a ball enters the cup
    /// </summary>
    [Test]
    public void HoleDoesNotComplete_WhenBallHasNotEnteredCup()
    {
        // Creates a player and ball, then starts the game
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        // Confirms that the ball remains active and the hole has not advanced
        Assert.IsTrue(ball.activeSelf);
        Assert.AreEqual(FinalHoleID, GetCurrentHoleID());

        // Confirms that no score has been awarded
        Assert.AreEqual(0f, _players[0].Score);
    }

    /// <summary>
    /// Tests that a hole does not complete while another ball is still active
    /// </summary>
    [Test]
    public void HoleDoesNotComplete_WhileAnotherBallIsStillInPlay()
    {
        // Creates two players and their balls, then starts the game
        GameObject ball1 = AddPlayerAndBall("Player 1");
        GameObject ball2 = AddPlayerAndBall("Player 2");
        StartGame();

        // Simulates the first ball entering the cup
        EnterCup(ball1);

        // Confirms that the first ball is deactivated but the second remains active
        Assert.IsFalse(ball1.activeSelf);
        Assert.IsTrue(ball2.activeSelf, "The second ball is still playing.");

        // Confirms that the hole has not advanced yet
        Assert.AreEqual(FinalHoleID, GetCurrentHoleID(), "The hole should not be complete yet.");
    }

    /// <summary>
    /// Tests that a hole completes when the last active ball enters the cup
    /// </summary>
    [Test]
    public void HoleCompletes_WhenLastBallEntersCup()
    {
        // Creates two players and their balls, then starts the game
        GameObject ball1 = AddPlayerAndBall("Player 1");
        GameObject ball2 = AddPlayerAndBall("Player 2");
        StartGame();

        // Simulates both balls entering the cup
        EnterCup(ball1);
        EnterCup(ball2);

        // Confirms that the hole advances after both players finish
        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID());
    }

    /// <summary>
    /// Tests that completing a hole multiple times does not advance it more than once
    /// </summary>
    [Test]
    public void HoleCompletion_OnlyTriggersOnce()
    {
        // Creates a player and ball, then starts the game
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        // Simulates the same ball entering the cup multiple times
        EnterCup(ball);
        EnterCup(ball);
        EnterCup(ball);

        // Confirms that the hole only advances once
        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID(), "The hole should only advance once.");

        // Confirms that the player only receives the score once
        Assert.AreEqual(HoleBaseScores[FinalHoleID], _players[0].Score, 0.5f, "The score should only be awarded once.");
    }

    /// <summary>
    /// Tests that the score is calculated using the correct hole
    /// </summary>
    [Test]
    public void CorrectHoleIsCompleted()
    {
        // Creates a player and ball, then starts the game
        GameObject ball = AddPlayerAndBall("Player 1");
        StartGame();

        // Simulates the ball entering the cup
        EnterCup(ball);

        // Confirms that the score uses the base score of the current hole
        Assert.AreEqual(HoleBaseScores[FinalHoleID], _players[0].Score, 0.5f);

        // Confirms that the current hole advances to the next index
        Assert.AreEqual(FinalHoleID + 1, GetCurrentHoleID());
    }

    /// <summary>
    /// Tests that the score is awarded to the player who completed the hole
    /// </summary>
    [Test]
    public void ScoreIsAwardedToCorrectPlayer()
    {
        // Creates two players and their balls
        GameObject ball1 = AddPlayerAndBall("Player 1");
        AddPlayerAndBall("Player 2");
        StartGame();

        // Simulates the first player's ball entering the cup
        EnterCup(ball1);

        // Confirms that the first player receives a score
        Assert.Greater(_players[0].Score, 0f);

        // Confirms that the second player does not receive a score
        Assert.AreEqual(0f, _players[1].Score);
    }

    /// <summary>
    /// Creates a player and ball for the test
    /// </summary>
    /// <param name="playerName">The name assigned to the player and ball</param>
    /// <returns>The created ball object</returns>
    GameObject AddPlayerAndBall(string playerName)
    {
        // Creates a player and initializes their score
        Player player = ScriptableObject.CreateInstance<Player>();
        player.PlayerName = playerName;
        player.Score = 0f;

        // Creates a ball and adds the components needed for testing
        GameObject ball = new GameObject("Ball " + playerName);
        ball.AddComponent<Rigidbody2D>();
        ball.AddComponent<CircleCollider2D>();
        ball.AddComponent<BallMovement>();
        ball.AddComponent<BallTimeManager>();

        // Assigns the ball ID and player name
        BallState state = ball.AddComponent<BallState>();
        state.BallID = _balls.Count;
        state.PlayerName = playerName;

        // Stores the player and ball so they can be cleaned up after testing
        _players.Add(player);
        _balls.Add(ball);

        return ball;
    }

    /// <summary>
    /// Assigns the players and balls to the GameMaster and starts the turn
    /// </summary>
    void StartGame()
    {
        // Assigns the test players and balls to the GameMaster
        SetPrivateField("_players", new List<Player>(_players));
        SetPrivateField("_balls", new List<GameObject>(_balls));

        // Sets the first player as the current player
        SetPrivateField("_currentPlayerTurn", 0);

        // Enables movement only for the current player's ball
        for (int i = 0; i < _balls.Count; i++)
            _balls[i].GetComponent<BallMovement>().enabled = (i == 0);
    }

    /// <summary>
    /// Simulates a ball entering the cup by invoking the Goal trigger method
    /// </summary>
    /// <param name="ball">The ball entering the cup</param>
    void EnterCup(GameObject ball)
    {
        // Gets the private trigger method from the Goal component
        MethodInfo trigger = typeof(Goal).GetMethod("OnTriggerEnter2D", NonPublicInstance);

        // Invokes the trigger method using the ball's collider
        trigger.Invoke(_cup, new object[] { ball.GetComponent<Collider2D>() });
    }

    /// <summary>
    /// Assigns a value to a private field in GameMaster
    /// </summary>
    /// <param name="fieldName">The name of the private field</param>
    /// <param name="value">The value assigned to the field</param>
    void SetPrivateField(string fieldName, object value)
    {
        // Finds the requested private field in GameMaster
        FieldInfo field = typeof(GameMaster).GetField(fieldName, NonPublicInstance);

        // Confirms that the field exists before assigning its value
        Assert.IsNotNull(field, "GameMaster has no field named " + fieldName);
        field.SetValue(_gameMaster, value);
    }

    /// <summary>
    /// Gets the current hole index from GameMaster
    /// </summary>
    /// <returns>The index of the current hole</returns>
    int GetCurrentHoleID()
    {
        // Finds the private current hole ID field
        FieldInfo field = typeof(GameMaster).GetField("_currentHoleID", NonPublicInstance);

        // Returns the current hole index
        return (int)field.GetValue(_gameMaster);
    }
}
