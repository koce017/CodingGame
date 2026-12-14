using UnityEngine;

public class CancelButton : MonoBehaviour
{
    [SerializeField] private PigeonCodeEditor codeEditor;

    public void OnClick()
    {
        codeEditor.Cancel();
    }
}
