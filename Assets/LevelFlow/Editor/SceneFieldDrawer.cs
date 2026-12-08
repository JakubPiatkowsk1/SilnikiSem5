// Lesson – Step 3: lets designers drag a scene file into a string field marked [SceneField].
// The string keeps the scene path; the drawer also warns when the scene is missing from Build Profiles.
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SceneFieldAttribute))]
public class SceneFieldDrawer : PropertyDrawer
{
    private const float ButtonWidth = 90f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "[SceneField] only works on string");
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        SceneAsset current = AssetDatabase.LoadAssetAtPath<SceneAsset>(property.stringValue);
        bool missingFromBuild = current != null && !IsInBuild(property.stringValue);

        Rect fieldRect = position;
        if (missingFromBuild)
        {
            fieldRect.width -= ButtonWidth + 4f;
        }

        EditorGUI.BeginChangeCheck();
        var picked = (SceneAsset)EditorGUI.ObjectField(fieldRect, label, current, typeof(SceneAsset), false);
        if (EditorGUI.EndChangeCheck())
        {
            property.stringValue = picked != null ? AssetDatabase.GetAssetPath(picked) : string.Empty;
        }

        if (missingFromBuild)
        {
            Rect buttonRect = new Rect(fieldRect.xMax + 4f, position.y, ButtonWidth, position.height);
            Color old = GUI.backgroundColor;
            GUI.backgroundColor = new Color(1f, 0.6f, 0.4f);
            if (GUI.Button(buttonRect, new GUIContent("Add to build", "This scene is not in the build list, so it cannot be loaded.")))
            {
                AddToBuild(property.stringValue);
            }
            GUI.backgroundColor = old;
        }

        EditorGUI.EndProperty();
    }

    private static bool IsInBuild(string path)
    {
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path == path && scene.enabled)
            {
                return true;
            }
        }
        return false;
    }

    private static void AddToBuild(string path)
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int existing = scenes.FindIndex(s => s.path == path);
        if (existing >= 0)
        {
            scenes[existing].enabled = true;
        }
        else
        {
            scenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
