using UnityEngine;

/// <summary>
/// Controls the activation and usage of ChronoShot.
/// Allows the player to activate slow motion while the ball is airborne.
/// </summary>
public class ChronoShotController : MonoBehaviour
{
    // Maximum number of ChronoShot activations allowed
    public int MaxActivations = 3;

    // Tracks how many times ChronoShot has been activated
    public int ActivationCount { get; private set; }

    // Tracks whether ChronoShot is currently active
    public bool IsActive { get; private set; }

    // Reference to the ball's movement component
    private BallMovement _ballMovement;

    private void Awake()
    {
        // Get the BallMovement component attached to this GameObject
        _ballMovement = GetComponent<BallMovement>();
    }

    public bool TryActivate()
    {
        // Prevent activation if ChronoShot is already active
        // or the activation limit has been reached
        if (IsActive || ActivationCount >= MaxActivations)
        {
            return false;
        }

        // ChronoShot can only activate while the ball is airborne
        if (_ballMovement == null ||
            _ballMovement.CurrentGroundState != BallMovement.GroundState.Airborne)
        {
            return false;
        }

        // Record the successful activation
        ActivationCount++;
        IsActive = true;

        return true;
    }

    public void EndChronoShot()
    {
        // Stop the current ChronoShot activation
         IsActive = false;
    }

        public void ResetActivations()
{
        // Reset the activation counter
        ActivationCount = 0;

         // Make ChronoShot available again
        IsActive = false;
}   
}
