using UnityEngine;
using UnityEngine.SceneManagement;

public class PigeonCodeEditor : MonoBehaviour
{
    private PlayButton playButton;
    private InGameCodeEditor.CodeEditor inGameCodeEditor;
    
    public string Code { get; set; }

    void Awake()
    {
        playButton = FindAnyObjectByType<PlayButton>();
        inGameCodeEditor = GetComponent<InGameCodeEditor.CodeEditor>();
        Code = Resources.Load<TextAsset>($"Levels/{SceneManager.GetActiveScene().name}").text;
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        playButton.gameObject.SetActive(false);
        inGameCodeEditor.Text = Code;
        inGameCodeEditor.InputField.Select();
    }

    void OnDisable()
    {
        playButton.gameObject.SetActive(true);
    }
}
