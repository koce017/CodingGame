using UnityEngine;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private Executor executor;
    [SerializeField] private StopButton stopButton;
    [SerializeField] private PigeonCodeEditor codeEditor;

    private void Awake()
    {
        codeEditor.Init();
    }

    public void OnClick()
    {
        executor.Run();
        gameObject.SetActive(false);
        stopButton.gameObject.SetActive(true);
    }
}
