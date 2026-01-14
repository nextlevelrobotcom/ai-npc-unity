using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections.Generic;


[System.Serializable]
public class Message
{
    public string role;
    public string content;
}

[System.Serializable]
public class Choice
{
    public int index;
    public Message message;
    public string finish_reason;
}

[System.Serializable]
public class OpenAIResponse
{
    public Choice[] choices;
}

[System.Serializable]
public class OpenAIRequest
{
    public string model;
    public List<Message> messages;
}

public class OpenAIIntegration : MonoBehaviour
{
    public TMP_InputField outputField; // Reference to the Input Field

    public TMP_Text errorText; // Reference to the Error Text Field

    public void Start()
    {
        // You can initialize or load the API key here if needed
    }


    // maybe this will become IEnumerator in future instead of void
    public IEnumerator PostRequest(List<Message> messagesHistory, string systemMessage, string voiceID, GameObject friend)
    {
        if (!this || !isActiveAndEnabled || !gameObject.activeInHierarchy)
            yield break;

        string url = "https://openrouter.ai/api/v1/chat/completions";

        OpenAIRequest openAIRequest = new OpenAIRequest
        {
            model = "openai/gpt-4o",
            // start with system message and add the history
            messages = new List<Message>
            {
                new Message
                {
                    role = "system",
                    content = systemMessage
                }
            }.Concat(messagesHistory).ToList()
        };
        string jsonData = JsonUtility.ToJson(openAIRequest, true);

        Debug.Log(jsonData);

        var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + Secrets.instance.GetOpenRouterAPIKey());

        // Send request
        var operation = request.SendWebRequest();

        // Wait safely
        while (!operation.isDone)
        {
            // If Unity stops or component is disabled, abort cleanly
            if (!this || !gameObject || !isActiveAndEnabled)
            {
                request.Abort();
                yield break;
            }

            yield return null;
        }
        
        if (request.result != UnityWebRequest.Result.Success)
        {
            if (request.error != null && request.error.Contains("aborted"))
                yield break; // <-- Prevents 400 errors in console

            Debug.LogError(request.error);
            if (errorText != null)
                errorText.text += "Error: OpenRouter: " + request.error + "\n";
            // after 10 seconds clear the error message
            yield return new WaitForSeconds(5);
            if (errorText != null)
                errorText.text = "";
            yield break;
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
            // After a successful request response
            string jsonResponse = request.downloadHandler.text;
            OpenAIResponse responseObj = JsonUtility.FromJson<OpenAIResponse>(jsonResponse);
            string outputText = responseObj.choices[0].message.content;
            Debug.Log(outputText);

            // define the answer message for the assistent
            Message answerMessage = new Message
            {
                role = "assistant",
                content = outputText
            };

            // append to messagesHistory
            messagesHistory.Add(answerMessage);

            // set the updated chat history back to the Friend component
            friend.GetComponent<Friend>().SetChatHistory(messagesHistory);

            if (outputField != null)
            {
                outputField.GetComponent<TMPro.TMP_InputField>().text = outputText;
                friend.GetComponent<ElevenLabs>().TriggerTTS(outputText, voiceID);
            }
        }

    }

    void OnDisable()
    {
        StopAllCoroutines();
    }
    
}
