using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BillboardManager))]
public class BillboardManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        BillboardManager manager = (BillboardManager)serializedObject.targetObject;

        if (GUILayout.Button("Image 1"))
        {
            manager.ChangeImage(0);

            Selection.objects = null;
        }

        if (GUILayout.Button("Image 2"))
        {
            manager.ChangeImage(1);

            Selection.objects = null;
        }

        if (GUILayout.Button("Image 3"))
        {
            manager.ChangeImage(2);

            Selection.objects = null;
        }
    }
}
