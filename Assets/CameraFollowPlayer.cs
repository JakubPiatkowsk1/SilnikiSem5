// Lesson – Step 3: the Cinemachine camera belongs to the LEVEL (each level has its own
// CameraBounds), but the player now lives in DontDestroyOnLoad. A scene object cannot
// keep an Inspector link to it, so link it in code when the level starts.
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraFollowPlayer : MonoBehaviour
{
    private void Start()
    {
        if (GameSession.Instance == null || GameSession.Instance.player == null)
        {
            Debug.LogError("CameraFollowPlayer: no GameSession with a player in the game.", this);
            return;
        }

        CinemachineCamera cam = GetComponent<CinemachineCamera>();
        cam.Follow = GameSession.Instance.player.transform;

        // Snap to the player straight away instead of sliding over from the old position.
        cam.PreviousStateIsValid = false;
    }
}
