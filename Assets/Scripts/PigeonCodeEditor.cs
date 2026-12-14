using UnityEngine;
using UnityEngine.SceneManagement;

public class PigeonCodeEditor : MonoBehaviour
{
    private InGameCodeEditor.CodeEditor inGameCodeEditor;

    private string code = string.Empty;

    public void Init()
    {
        inGameCodeEditor = GetComponent<InGameCodeEditor.CodeEditor>();
        inGameCodeEditor.Text = Resources.Load<TextAsset>(SceneManager.GetActiveScene().name).text;
    }

    public void Open()
    {
        code = inGameCodeEditor.Text;
        gameObject.SetActive(true);
    }

    public void Save()
    {
        gameObject.SetActive(false);
    }

    public void Cancel()
    {
        inGameCodeEditor.Text = code;
        gameObject.SetActive(false);
    }

    public string GetCode()
    {
        return inGameCodeEditor.Text;
    }
}
