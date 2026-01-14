using UnityEngine;
using System.Collections.Generic;

public class Friend : MonoBehaviour
{
    public string NPCName = "Buddy";

    public string systemMessage = "You are a friendly NPC in a Unity game. Respond to the player in a helpful and engaging manner.";

    public string voiceID;

    // chat history
    public List<Message> chatHistory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string GetWholeSystemMessage()
    {
        string fullMessage = $"System Message: {systemMessage}\nPlease answer in maximum 3 sentences and here are some details about you: Name: {NPCName}\n";
        return fullMessage;
    }   

    public void SetChatHistory(List<Message> messages)
    {
        chatHistory = messages;
    } 

    public void AddMessageToHistory(string role, string content)
    {
        // logging: output name and role and content
        Debug.Log($"Adding message to {NPCName}'s history. Role: {role}, Content: {content}");

        Message newMessage = new Message
        {
            role = role,
            content = content
        };

        chatHistory.Add(newMessage);
    }   
}
