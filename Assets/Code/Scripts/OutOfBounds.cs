
using UnityEngine;

/// <summary>
/// Handles objects passing through its trigger area
/// </summary>
public class OutOfBounds : MonoBehaviour
{
    // ids of the reset locations this out of bounds area can use
    [Tooltip("IDs of the reset locations available to this out-of-bounds area.")]
    [SerializeField]
    private int[] _resetPointsIDs;

    // called when another collider enters this trigger area
    void OnTriggerEnter2D(Collider2D objectCollider)
    {
        // only reset objects tagged as ball
        if (objectCollider.CompareTag("Ball"))
        {
            // create an array to hold the actual reset point gameobjects
            GameObject[] resetLocations = new GameObject[_resetPointsIDs.Length];

            // use each id to find its matching reset location in holedata
            for (int i = 0; i < _resetPointsIDs.Length; i++)
            {
                resetLocations[i] =
                    HoleData.Instance.ResetLocationObjects[_resetPointsIDs[i]];
            }

            // reset the ball using the selected reset locations
            GameMaster.Instance.ResetBall(
                objectCollider.gameObject,
                resetLocations
            );
        }
    }
}
