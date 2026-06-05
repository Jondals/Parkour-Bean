using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager instance;

    private Vector3 currentCheckpoint;
    private bool hasCheckpoint = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCheckpoint(Vector3 newCheckpointPosition)
    {
        currentCheckpoint = newCheckpointPosition;
        hasCheckpoint = true;
        Debug.Log("Checkpoint actualizado a: " + currentCheckpoint);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCheckpointSound();
        }
    }

    public Vector3 GetCurrentCheckpoint(Vector3 spawnPosition)
    {
        return hasCheckpoint ? currentCheckpoint : spawnPosition;
    }
}
