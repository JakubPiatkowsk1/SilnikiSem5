using UnityEngine;

// Where the player appears when a level loads. Use exactly one per level.
// It is also the first respawn point, so the player can die before reaching a checkpoint.
public class StartPoint : Checkpoint
{
    // Awake (not Start): the player is moved before the camera script snaps to it in Start.
    private void Awake()
    {
        // The player lives in the DontDestroyOnLoad scene, not in this level,
        // so it cannot be linked in the Inspector. Ask the session for it.
        if (GameSession.Instance == null || GameSession.Instance.player == null)
        {
            Debug.LogError("StartPoint: no GameSession with a player. Is the GameSession prefab in this scene?", this);
            return;
        }

        GameObject player = GameSession.Instance.player;
        player.transform.position = transform.position;

        // Keep the player from carrying the previous level's fall speed into this one.
        if (player.TryGetComponent(out Rigidbody2D body))
        {
            body.position = transform.position;
            body.linearVelocity = Vector2.zero;
        }

        if (player.TryGetComponent(out PlayerRespawn respawn))
        {
            respawn.SetCheckpoint(transform);
        }
    }
}
