using System.Net.Mime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using TMPro;


[Serializable]
public class VoiceSettings
{
    public float stability;
    public float similarity_boost;
}

[Serializable]
public class TTSData
{
    public string text;
    public string model_id;
    public VoiceSettings voice_settings;
}


public class ElevenLabs : MonoBehaviour
{
  
   public ElevenLabsConfig config;
   public AudioSource audioSource;
   public string text;

   public TMP_Text errorText; // Reference to the Error Text Field
 

    public void Start()
    {
        
    }

    public IEnumerator GenerateAndStreamAudio(string text, string voiceID)
    {
        string modelId = "eleven_multilingual_v2";
        string url = string.Format(config.ttsUrl, voiceID);

        TTSData ttsData = new TTSData
        {
            text = text.Trim(),
            model_id = modelId,
            voice_settings = new VoiceSettings
            {
                stability = 0.5f,
                similarity_boost = 0.8f
            }
        };

        string jsonData = JsonUtility.ToJson(ttsData);
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);

        using (UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerAudioClip(new Uri(url), AudioType.MPEG);
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("xi-api-key", Secrets.instance.GetElevenLabsAPIKey());

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + request.error);
                if (errorText != null)
                    errorText.text += "Error: ElevenLabs: " + request.error + "\n";
                // after 5 seconds clear the error message
                yield return new WaitForSeconds(5);
                if (errorText != null)
                    errorText.text = "";
                yield break;
            }

            AudioClip audioClip = DownloadHandlerAudioClip.GetContent(request);

            if (audioClip != null)
                {
                    audioSource.clip = audioClip; 
                    PlayAudio(audioClip);
                // Wait for the audio clip to finish playing
                yield return new WaitForSeconds(audioClip.length * 0.1f);
                }
            else
            {
                // the audio is null so download the audio again
                yield return StartCoroutine(GenerateAndStreamAudio(text, voiceID));
            }


                // Wait for the audio clip to finish playing
                yield return new WaitForSeconds(audioClip.length);
    
        }

    }

    private void PlayAudio(AudioClip audioClip)
    {
       audioSource.PlayOneShot(audioClip);
    }

    public void TriggerTTS(string text, string voiceID)
    {
        StartCoroutine(GenerateAndStreamAudio(text, voiceID));
    }


}