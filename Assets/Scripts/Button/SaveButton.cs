using UnityEngine;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private PigeonCodeEditor codeEditor;

    public void OnClick()
    {
        codeEditor.Save();
    }
}
