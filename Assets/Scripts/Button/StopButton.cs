using UnityEngine;

public class StopButton : MonoBehaviour
{
    private Executor executor;
    private PlayButton playButton;

    private void Awake()
    {
        executor = FindAnyObjectByType<Executor>();
        playButton = FindAnyObjectByType<PlayButton>(FindObjectsInactive.Include);
    }

    public void OnClick()
    {
        executor.Stop();
        gameObject.SetActive(false);
        playButton.gameObject.SetActive(true);
    }
}
