using ExitGames.Client.Photon;
using Photon.Chat;  // 추가
using Photon.Pun;
using Photon.Realtime;  // 추가
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// IChatClientListener : Photon Chat 라이브러리에서 제공하는 인터페이스
// 채팅 클라이언트의 다양한 이벤트(예: 연결, 메시지 수신, 친구 상태 변경 등)를 처리하기 위한 콜백 메소드들을 정의한다.
// 이 인터페이스를 상속받아 필요한 메소드들을 구현하면, Photon Chat 서버와 상호작용하며 채팅 기능을 유니티 게임 내에서 구현할 수 있다.
public class ChatManager : MonoBehaviour, IChatClientListener
{
    /// <summary>
    /// 챗매니저를 싱글톤으로 만든다.
    /// </summary>
    public static ChatManager instance;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    /// <summary>
    /// 챗클라이언트는 Photon Chat SDK에서 제공하는 채팅 클라이언트 객체이다.
    /// </summary>
    ChatClient chatClient;

    string chatChannel = "GlobalChannel";  // 채널이름

    public void Initialize()
    {
        // 만약 닉네임이 없다면 플레이어의 액터넘버로 고유한 닉네임을 넣어준다. -> DB의 닉네임으로 변경
        if (string.IsNullOrEmpty(PhotonNetwork.NickName))
        {
            PhotonNetwork.NickName = $"Player_{PhotonNetwork.LocalPlayer.ActorNumber}";
            // PhotonNetwork.NickName = BaseManager.Firebase.NickName;
        }

        // 챗 클라이언트 초기화
        chatClient = new ChatClient(this);
        chatClient.Connect(PhotonNetwork.PhotonServerSettings.AppSettings.AppIdChat,
            PhotonNetwork.AppVersion, new Photon.Chat.AuthenticationValues(PhotonNetwork.NickName));
    }

    void Update()
    {
        chatClient?.Service();  
        // 챗클라이언트가 null이 아니면 클라이언트와 서버 간 연결을 유지하고,
        // 메시지를 주고받고, 상태를 업데이트하는 역할을 한다.
    }

    public void SendMessageToChat(string message)
    {
        if (!string.IsNullOrEmpty(message)) // 스트링이 널이거나 비어있지 않다면
        {
            // 채널연결
            chatClient.PublishMessage(chatChannel, message);
        }
        
    }

    #region ChatClient_Interface

    // Photon.Chat 클라이언트에서 발생하는 디버깅 메시지를 처리한다.
    // 매개변수: 메시지의 심각도 - level(Error, Warning, info), message(디버깅 메시지)
    public void DebugReturn(DebugLevel level, string message)
    {
        switch (level)
        {
            case DebugLevel.ERROR:
                Debug.LogError($"Photon Chat Error : {message}");
                break;
            case DebugLevel.WARNING:
                Debug.LogWarning($"Photon Chat Warning : {message}");
                break;
            default:
                Debug.Log($"Photon Chat : {message}");
                break;
        }
    }

    // Photon.Chat 클라이언트에서 상태가 변경될 때 호출된다.
    // 매개변수 : state(ChatState형 열거형ENUM, 클라언트의 현재 상태(Connected, Connecting, Disconnected)
    public void OnChatStateChange(ChatState state)
    {
        Debug.Log($"Chat State Changed : {state}");
        // ConnectedToNameServer : 네임서버와의 연결이 완료된 상태
        // Authenticated : 인증이 완료되어 채팅 서버와 연결할 준비가 된 상태
        // Disconnected : 연결이 끊긴 상태
        // ConnectedToFrontEnd : 프론트-엔드 서버와 연결된 상태
        //  -> 클라이언트와 서버 간의 연결이 활성화되어 챗 기능을 사용하기 위한 준비가 되었다.

        switch (state)
        {
            case ChatState.ConnectedToNameServer:
                Debug.Log("Connected to Name Server");
                break;
            case ChatState.Authenticated:
                Debug.Log("Authenticated Successfully!");
                break;
            case ChatState.Disconnected:
                Debug.Log("Disconnected from Chat Server");
                break;
            case ChatState.ConnectedToFrontEnd:
                Debug.Log("Connected to Front End Server");
                break;
            default:
                Debug.Log($"Unhandled Chat State : {state}");
                break;
        }
    }

    // Photon.Chat 서버에 연결이 되었을 때 호출된다.
    public void OnConnected()
    {
        Debug.Log("Photon Connected!");
        // 채널구독
        chatClient.Subscribe(new string[] { chatChannel });
    }

    // Photon.Chat 서버와 연결이 끊어졌을 때 호출된다.
    public void OnDisconnected()
    {
        Debug.Log("Photon DisConnected!!");
    }

    // 특정 채널에서 메시지를 수신했을 때 호출된다.
    // 매개변수: channelName-메시지가 수신된 채널 이름, senders-메시지를 보낸 사용자 이름 배열
    // messages-수신된 메시지 배열
    public void OnGetMessages(string channelName, string[] senders, object[] messages)
    {
        for(int i = 0; i < senders.Length; i++)
        {
            string recevedMessage=$"{senders[i]}:{messages[i]}";
            Debug.Log($"[{channelName}] {recevedMessage}");

            // 우리가 만든 ChatUIManager의 DisplayMessage()에 연결한다.
            ChatUIManager.instance.DisplayMessage(recevedMessage);

            // 포톤 네트워크에 현재 이 게임에 포함되어 있는 모든 플레이어의 목록을 가져와서
            // 그 중에서 조건에 맞는 첫번째 플레이어를 반환한다.(람다식)
            Player senderPlayer = PhotonNetwork.PlayerList.FirstOrDefault(p => p.NickName == senders[i]);
            if(senderPlayer != null)  // 동일한 플레이어가 존재한다면,
            {
                int actorNuber = senderPlayer.ActorNumber;
                string message = messages[i].ToString();

                BubbleUIManager.instance.ShowBubbleForPlayer(actorNuber, message);
            }
        }
    }

    // 다른 플레이어가 보낸 개인 메시지를 수신했을 때 호출된다.
    public void OnPrivateMessage(string sender, object message, string channelName)
    {
        throw new System.NotImplementedException();
    }

    // 특정 사용자의 상태가 변경되었을 때 호출된다.
    // user: 상태가 변경된 사용자, status: 새로운 상태 코드(온라인, 오프라인, 자리비움, 바쁨),
    // gotMessage: 상태 변경시 추가 메시지 여부, message: 상태 변경과 함께 전달된 메시지
    public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
    {
        throw new System.NotImplementedException();
    }

    // 채널 구독 요청이 성공적으로 처리되었을 때 호출된다.
    // channels : 구독한 채널 이름 배열, results: 각 채널의 구독 성공 여부(true, false)
    public void OnSubscribed(string[] channels, bool[] results)
    {
        for(int i=0; i<channels.Length; i++)
        {
            if (results[i])  // 구독이 완료되면
            {
                Debug.Log($"Subscribed to channel : {channels[i]}");
            }
            else
            {
                Debug.LogError($"Failed to subscribe to channel : {channels[i]}");
            }
        }
    }

    // 채널 구독 해제 요청이 처리되었을 때 호출된다.
    // channels : 구독 해제된 채널 이름 배열
    public void OnUnsubscribed(string[] channels)
    {
        throw new System.NotImplementedException();
    }

    // 특정 사용자가 채널에 구독했을 때 호출된다.
    // channel : 사용자가 구독한 채널 이름, user : 구독한 사용자 이름
    public void OnUserSubscribed(string channel, string user)
    {
        throw new System.NotImplementedException();
    }

    // 특정 사용자가 채널 구독을 해제했을 때 호출된다.
    // channel : 사용자가 구독 해제한 채널 이름, user : 구독 해제한 사용자 이름
    public void OnUserUnsubscribed(string channel, string user)
    {
        throw new System.NotImplementedException();
    }
    #endregion
       
}
