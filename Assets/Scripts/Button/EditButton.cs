using UnityEngine;

public class EditButton : MonoBehaviour
{
    [SerializeField] private PigeonCodeEditor codeEditor;

    public void OnClick()
    {
        codeEditor.Open();
    }
}
