using UnityEngine;

public class HoleData : MonoBehaviour
{
    public static HoleData Instance { private set; get; }

    public GameObject[] ResetLocationObjects;
    public int[] SpawnPointIndices;

    void Awake()
    {
        if (Instance != null && Instance != this)
            DestroyImmediate(this);
        else
            Instance = this;
    }
}
