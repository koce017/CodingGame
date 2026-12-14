using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PigeonCodeEditor : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    private string code = string.Empty;

    public void Init()
    {
        inputField.text = Resources.Load<TextAsset>(SceneManager.GetActiveScene().name).text;
    }

    public void Open()
    {
        code = inputField.text;
        gameObject.SetActive(true);
    }

    public void Save()
    {
        gameObject.SetActive(false);
    }

    public void Cancel()
    {
        inputField.text = code;
        gameObject.SetActive(false);
    }

    public string GetCode()
    {
        return inputField.text;
    }
}
