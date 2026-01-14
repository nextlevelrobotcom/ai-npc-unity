using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System.Collections.Generic;

public class WrapOpenRouterRequest : MonoBehaviour
{


    //public TMP_Text systemMessageField; // Reference to the Output Field

    // General method to load scenes based on build index
    public void PostOpenRouter(string systemMessage, List<Message> messages, string voiceID, GameObject friend)
    {
        // ensure that prompt is not empty
        if (messages == null || messages.Count == 0 || string.IsNullOrEmpty(systemMessage))
        {
            Debug.LogWarning("Prompt or system message is empty. Aborting PostOpenRouter.");
            return;
        }

        if (this != null && isActiveAndEnabled && gameObject.activeInHierarchy)
        {
            StartCoroutine(GetComponent<OpenAIIntegration>().PostRequest(messages, systemMessage, voiceID, friend));
        }
        
    }
}
