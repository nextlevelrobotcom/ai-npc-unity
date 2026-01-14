using UnityEngine;
using TMPro;

public class Secrets : MonoBehaviour
{
    public static Secrets instance;

    public TMP_InputField openRouterAPIKeyField;
    public TMP_InputField elevenLabsAPIKeyField;

    private string openRouterAPIKey = "";
    private string elevenLabsAPIKey = "";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void SetOpenRouterAPIKey()
    {
        openRouterAPIKey = openRouterAPIKeyField.text;
    }

    public void SetElevenLabsAPIKey()
    {
        elevenLabsAPIKey = elevenLabsAPIKeyField.text;
    }

    public string GetOpenRouterAPIKey()
    {
        return openRouterAPIKey;
    }
    public string GetElevenLabsAPIKey()
    {
        return elevenLabsAPIKey;
    }
}
