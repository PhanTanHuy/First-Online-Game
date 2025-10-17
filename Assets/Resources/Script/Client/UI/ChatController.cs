using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(PlayerInput))]

public class ChatController : MonoBehaviour
{
    public static ChatController instance;
    private PlayerInput input;
    public Chat playerChat;
    public TMP_InputField chatInputField;
    private bool isChatting;

    private void Awake()
    {
        instance = this;
        input = GetComponent<PlayerInput>();
        isChatting = false;
        chatInputField.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        input.actions["Chat"].performed += OnChatPerformed;
    }
    private void OnDisable()
    {
        input.actions["Chat"].performed -= OnChatPerformed;
    }
    void OnChatPerformed(InputAction.CallbackContext ctx)
    {
        if (!isChatting)
        {
            isChatting = true;
            chatInputField.gameObject.SetActive(true);
            chatInputField.ActivateInputField();
        }
        else
        {
            SendChatMessage();
        }
    }
    private void SendChatMessage()
    {
        string message = chatInputField.text.Trim();
        if (!string.IsNullOrEmpty(message))
        {
            playerChat.ShowChat(message);
            Debug.Log(message);
        }
        chatInputField.text = string.Empty;
        chatInputField.gameObject.SetActive(false);
        isChatting = false;
    }


}
