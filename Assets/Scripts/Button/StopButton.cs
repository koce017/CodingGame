using UnityEngine;

public class StopButton : MonoBehaviour
{
    [SerializeField] private Executor executor;
    [SerializeField] private PlayButton playButton;

    public void OnClick()
    {
        executor.Stop();
        gameObject.SetActive(false);
        playButton.gameObject.SetActive(true);
    }
}
