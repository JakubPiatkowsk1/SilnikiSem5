using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Transform respawnPoint;
    private PlayerHealth health;
    private Rigidbody2D body;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        health.Death += PlayerRespawn_Death;
    }

    private void OnDisable()
    {
        health.Death -= PlayerRespawn_Death;
    }

    private void PlayerRespawn_Death()
    {
        if (respawnPoint == null)
        {
            Debug.LogWarning("PlayerRespawn: no respawn point yet. Add a StartPoint to the level.", this);
            return;
        }

        transform.SetPositionAndRotation(respawnPoint.position, Quaternion.identity);
        if (body != null)
        {
            body.position = respawnPoint.position;
            body.linearVelocity = Vector2.zero;
        }

        // Without this the player respawns with 0 health and dies again on the next hit.
        health.ResetHealth();
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        respawnPoint = newCheckpoint;
    }
}
