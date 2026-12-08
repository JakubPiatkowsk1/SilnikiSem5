using UnityEngine;

// Goal of a level: when the player touches it, the LevelManager loads the next level.
public class EndPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // React only to the player, not to coins, hazards, etc.
        if (collision.GetComponentInParent<PlayerMotor>() == null)
        {
            return;
        }

        if (LevelManager.Instance == null)
        {
            Debug.LogError("EndPoint: no LevelManager in the game. Is the GameSession prefab in this scene?", this);
            return;
        }

        LevelManager.Instance.LoadNextLevel();
    }
}
