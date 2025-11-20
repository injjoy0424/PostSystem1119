using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChatUIManager : MonoBehaviour
{
    /// <summary>
    /// 챗UI매니저 싱글톤
    /// </summary>
    public static ChatUIManager instance;

    private void Awake()
    {
        if(instance == null) instance = this;
    }

    public RectTransform content;
    public ScrollRect scrollRect;  // 스크롤 뷰 오브젝트
    public InputField chatInputField;
    public Text chatLogText;  // 메시지 입력하는 한줄 글상자

    List<string> chatMessage = new List<string>(); // 리스트 생성(채팅 메시지들 저장)
    public int MaxMessages;  // 채팅이 스크롤뷰에 쌓이는 최대 줄 수

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == chatInputField.gameObject
            && Input.GetKeyDown(KeyCode.Return))  // 엔터키를 누르면
        {
           // if (chatInputField.isFocused)  // 글상자에 커서나 나타나면            
                SendChatMessage();
            
        }
    }

    // 메시지 입력
    void SendChatMessage()
    {
        string message = chatInputField.text;  // 메시지 입력
        if(!string.IsNullOrEmpty(message))  // 빈 문자열이 아니면
        {
            // 메시지요청
            ChatManager.instance.SendMessageToChat(message);
            // 메시지를 보내고 난 후에 다시 널값으로 초기화
            chatInputField.text = "";

            // 널값으로 초기화되더라도 포커스가 맞춰진 채로 그대로 남아있게 한다.
            chatInputField.ActivateInputField(); 
            
        }
    }

    // 메시지 출력
    public void DisplayMessage(string message)
    {
        chatMessage.Add(message);

        // 메시지를 넣어주고 난 뒤에 그 다음 메시지가 밑에서 나와야 한다.
        // chatLogText.text += $"{message}\n";

        if(chatMessage.Count> MaxMessages)  //MaxMessages보다 크면
        {
            chatMessage.RemoveAt(0); // 맨 처음 메시지부터 삭제
        }

        // 채팅이 올라갈 때 세로스크롤 막대가 항상 아래로 고정
        scrollRect.verticalNormalizedPosition = 0;

        UpdateChatLog();
    }

    void UpdateChatLog() // 챗메시지를 그대로 넣어서 각 챗메시지에 문자열의 개수만큼 띄어쓰기가 하나씩 들어가게끔
    {
        chatLogText.text=string.Join("\n", chatMessage);
        content.sizeDelta = new Vector2(content.sizeDelta.x,
            chatLogText.GetComponent<RectTransform>().sizeDelta.y + 100.0f);
    }
}
