#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
/*****************************************
	 文件:   EditorOnly.cs
	 作者:   Siran
	 日期:   2021/3/9 14:42:40
	 功能:   特殊标签不会打进包
 *****************************************/
#pragma warning disable 0108, 0649, 0414
public class EditorOnly : MonoBehaviour
{
    [HideInInspector]
    public string tag = "Untagged";
    void OnDrawGizmos()
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(tag))
        {
            UnityEditor.Handles.Label(go.transform.position, tag);
        }
    }
}

[CustomEditor(typeof(EditorOnly))]
public class EditorOnlyEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorOnly gizmos = target as EditorOnly;
        EditorGUI.BeginChangeCheck();
        gizmos.tag = EditorGUILayout.TagField("Tag for Objects:", gizmos.tag);
        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(gizmos);
        }
    }

    [MenuItem("Develop Helper/Shader/替换Default Shader")]
    public static void ResetShader()
    {
        var matGuids = AssetDatabase.FindAssets("t:Material", new string[] { "Assets" });
        for (var idx = 0; idx < matGuids.Length; ++idx)
        {
            var guid = matGuids[idx];
            EditorUtility.DisplayProgressBar(string.Format("批处理中...{0}/{1}", idx + 1, matGuids.Length), "替换shader", (idx + 1.0f) / matGuids.Length);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            mat.shader = Shader.Find(mat.shader.name);
            new SerializedObject(mat).ApplyModifiedProperties();
        }

        AssetDatabase.SaveAssets();
        EditorUtility.ClearProgressBar();

        Debug.Log("replace all system shader is done!");
    }
}
#endif
