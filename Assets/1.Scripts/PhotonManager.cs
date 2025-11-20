using UnityEngine;
using Photon.Pun;
using Photon.Realtime;


public class PhotonManager : MonoBehaviourPunCallbacks
{    
    void Start()
    {
        // 포톤 서버 연결
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("포톤 마스터 서버에 연결하였습니다.");
        // 랜덤 룸에 참가하거나 새로운 룸을 생성
        PhotonNetwork.JoinRandomRoom();
    }

    // 방 참가 실패했을 때
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("방 참가에 실패했습니다. 방을 새로 만듭니다.");
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 5 });
    }

    // 방(룸)에 접속했을 때
    public override void OnJoinedRoom()
    {
        Debug.Log("룸에 접속하였습니다.");
        // 플레이어 소환
        SpawnPlayer();

        ChatManager.instance.Initialize(); //추가(닉네임 할당)

        BubbleUIManager.instance.InitializeBubble(); // 말풍선
    }

    // 플레이어 생성
    void SpawnPlayer()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-5.0f, 5.0f), 0.0f, Random.Range(-5.0f, 5.0f));
        GameObject playerObject = PhotonNetwork.Instantiate("PlayerPrefab", spawnPosition, Quaternion.identity);
        // 포톤 미사용시
        //GameObject obj = Resources.Load<GameObject>("PlayerPrefab");
        //Instantiate(obj, spawnPosition, Quaternion.identity);

        // PhotonNetwork.LocalPlayer.TagObject = playerObject; // 추가
        int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
        playerObject.GetComponent<PlayerController>().Initialize(actorNumber);

        Camera.main.GetComponent<CameraController>().Initialize(playerObject.transform);
    }
}
