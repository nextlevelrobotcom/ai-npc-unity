using StarterAssets;
using UnityEngine;
// input system
using UnityEngine.InputSystem;

public class OpenMenu : MonoBehaviour
{

    public GameObject menuPanel;

    public GameObject chatPanel;

    public GameObject playerController;

    public GameObject mobileControls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // check if p key is pressed and the chat panel is not active
        if (Keyboard.current.pKey.wasPressedThisFrame && !chatPanel.activeSelf)        
        {
            ToggleMenu();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame && !chatPanel.activeSelf)
        {
            if (mobileControls != null)
            {
                // toggle mobile controls visibility
                mobileControls.SetActive(!mobileControls.activeSelf);

                if (!mobileControls.activeSelf)
                {
                    // lock or unlock cursor based on current state
                    playerController.GetComponent<StarterAssetsInputs>().SetCursorState(true);
                }
                else
                {
                    // unlock cursor
                    playerController.GetComponent<StarterAssetsInputs>().SetCursorState(false);
                }
            }
            
        }
    }

    public void ToggleMenu()
    {
        // toggle menu visibility
        menuPanel.SetActive(!menuPanel.activeSelf);

        if (menuPanel.activeSelf)
        {
            // unlock cursor
            playerController.GetComponent<StarterAssetsInputs>().SetCursorState(false);
            playerController.GetComponent<PlayerInput>().enabled = false;
        }
        else
        {
            playerController.GetComponent<PlayerInput>().enabled = true;
            // lock cursor
            if (mobileControls != null && !mobileControls.activeSelf)
            {
                playerController.GetComponent<StarterAssetsInputs>().SetCursorState(true);
            }                
        }
    }
}
