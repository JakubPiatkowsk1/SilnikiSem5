// Lesson – Step 3: the designer's list of levels.
// Create it with: Assets > Create > Game > Level Sequence.
// Drag scenes into the list in the order the player should play them.
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelSequence", menuName = "Game/Level Sequence")]
public class LevelSequence : ScriptableObject
{
    [Tooltip("Levels in play order. Drag scene files here.")]
    [SceneField]
    public List<string> levels = new List<string>();

    [Tooltip("What happens after the last level is finished.")]
    public bool loopToFirstLevel = true;

    public int Count => levels.Count;

    // Returns the position of a scene in the list, or -1 if it is not there.
    // Works with a scene path ("Assets/Scenes/Level1.unity") or a scene name ("Level1").
    public int IndexOf(string scenePathOrName)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            string level = levels[i];
            if (level == scenePathOrName || System.IO.Path.GetFileNameWithoutExtension(level) == scenePathOrName)
            {
                return i;
            }
        }
        return -1;
    }
}

// Tells the editor to draw a string as a scene slot (see Editor/SceneFieldDrawer.cs).
// The string stores the scene path, which SceneManager.LoadScene accepts.
public class SceneFieldAttribute : PropertyAttribute { }
