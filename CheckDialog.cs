using UnityEngine;
using System.Collections;
using TMPro;
using StarterAssets;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CheckDialog : MonoBehaviour
{
    public GameObject dialogObject;

    public TMPro.TMP_InputField npcOutputField;
    public GameObject playerInputField;

    public GameObject mobileControls;

    public TMPro.TMP_Text NPCName;

    public float waitingForChatSeconds = 4f;

    public GameObject TTSPlayerObject;

    public string voiceID;

    private ThirdPersonController thirdPersonController;
    private PlayerInput playerInput;

    public float checkRadius = 0.2f;

    private Collider lastFriendCollider;

    private bool waitingForChat;

    private string systemMessage;

    private string npcVoiceID;

    // keep track of chat history
    private List<Message> chatHistory;
    private GameObject currentChatPerson;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thirdPersonController = GetComponent<ThirdPersonController>();
        playerInput = GetComponent<PlayerInput>();
        waitingForChat = false;
        systemMessage = "";
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 2.0f);

        if (!waitingForChat)
        {
        
            foreach (var hitCollider in hitColliders)
            {
                // check if the collider has tag "Friend" and dialogCanvas is not active
                if (hitCollider.CompareTag("Friend") && (dialogObject != null && !dialogObject.activeSelf))
                {
                    currentChatPerson = hitCollider.gameObject;
                    // get the object's systemMessage attribute
                    systemMessage = hitCollider.GetComponent<Friend>().systemMessage;

                    // set the output field text to empty
                    npcOutputField.text = "";

                    if (NPCName != null)
                    {
                        string npcName = currentChatPerson.GetComponent<Friend>().NPCName;
                        NPCName.text = npcName;
                        systemMessage = currentChatPerson.GetComponent<Friend>().GetWholeSystemMessage();
                        npcVoiceID = currentChatPerson.GetComponent<Friend>().voiceID;
                        chatHistory = currentChatPerson.GetComponent<Friend>().chatHistory;
                    }

                    Debug.Log("Friend systemMessage: " + systemMessage);

                    if (!dialogObject.activeSelf)
                    {
                        //GetComponent<StarterAssetsInputs>().SetCursorState(false);
                        //dialogObject.SetActive(true);
                        
                        //thirdPersonController.enabled = false;    
                        //playerInput.enabled = false;
                        ToggleChat();
                    } 
                }
            }
        }

        // check if escape key is pressed
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // check if parent object of inputField is active
            if (dialogObject.activeSelf)
            {
                ToggleChat();
            } 

        }

        // check if enter key is pressed
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            ConfirmMessage();   
        }

    }

    private IEnumerator EnableColliderAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (lastFriendCollider != null)
            lastFriendCollider.enabled = true;
    }

    private IEnumerator StopWaitingForChat(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (waitingForChat)
            waitingForChat = false;
    }

    public void ToggleChat()
    {
        // toggle menu visibility
        dialogObject.SetActive(!dialogObject.activeSelf);

        if (dialogObject.activeSelf)
        {
            // unlock cursor
            GetComponent<StarterAssetsInputs>().SetCursorState(false);
            GetComponent<PlayerInput>().enabled = false;
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(playerInputField);
        }
        else
        {
            GetComponent<PlayerInput>().enabled = true;
            // lock cursor if not on mobile controls
            if (mobileControls != null && !mobileControls.activeSelf)
            {
                GetComponent<StarterAssetsInputs>().SetCursorState(true);
            }              
            waitingForChat = true;
            StartCoroutine(StopWaitingForChat(waitingForChatSeconds));
        }
    }

    public void ConfirmMessage()
    {
        // check if parent object of inputField is active
        if (dialogObject.activeSelf)
        {   
            // send message to openrouter to process input field text
            // test with Logger.Log inputfield is TMPro InputField
            string message = playerInputField.GetComponent<TMPro.TMP_InputField>().text;
            // check if message is not empty
            if (message.Trim() != "")
            {
                // now send message to openrouter
                Debug.Log("Sending message: " + message);

                // for test purpose set the text of the NPC to the text of the input field
                //npcOutputField.GetComponent<TMPro.TMP_InputField>().text = message;  

                // append to chat history
                currentChatPerson.GetComponent<Friend>().AddMessageToHistory("user", message);

                // logging: print the whole chat history
                Debug.Log("Current chat history:");
                foreach (var msg in currentChatPerson.GetComponent<Friend>().chatHistory)
                {
                    Debug.Log(msg.role + ": " + msg.content);
                }

                // translate the text to speech
                TTSPlayerObject.GetComponent<ElevenLabs>().TriggerTTS(message, voiceID);

                // call the OpenRouter request
                GetComponent<WrapOpenRouterRequest>().PostOpenRouter(systemMessage, chatHistory, npcVoiceID, currentChatPerson);

            }
            // clear input field text   
            playerInputField.GetComponent<TMPro.TMP_InputField>().text = "";
            
        }
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(playerInputField);
    }

}
