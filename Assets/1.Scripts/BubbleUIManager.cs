using UnityEngine;
using Photon.Pun;  // 추가
using Photon.Realtime; // 추가
using System.Collections.Generic;
using System.Collections;// 추가


public class BubbleUIManager : MonoBehaviourPunCallbacks
{
    public static BubbleUIManager instance = null;  // 싱글톤
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public GameObject bubblePrefab;  // 말풍선 프리팹
    Dictionary<int, SpeechBubble> playerBubbles = new Dictionary<int, SpeechBubble>();


    public void InitializeBubble()
    {
        // 자기자신 플레이어를 가져와서 액터넘버값을 부여해준다.
        CreateBubbleForPlayer(PhotonNetwork.LocalPlayer.ActorNumber);

        // 플레이어리스트를 검사를 해서 액터넘버가 로컬 플레이어의 넘버와 다르면 액터넘버를 부여해주면
        // 자신이 다른 플레이어보다 늦게 방에 들어왔을때도 다른 플레이어의 말풍선을 미리 만들도록
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (player.ActorNumber != PhotonNetwork.LocalPlayer.ActorNumber)
            {
                CreateBubbleForPlayer(player.ActorNumber);
            }
        }
    }

    void CreateBubbleForPlayer(int actorNumber)
    {
        // 만약 액터넘버(플레이가 가지고 있는 고유한 번호)값이 없으면
        if (!playerBubbles.ContainsKey(actorNumber)) // ContainsKey(): 특정 키가 딕셔너리에 존재하는지 여부를 확인할때 사용(bool값 반환)
        {   // 트랜스폼 내부에 프리팹을 생성해서 bubble 변수에 할당하고,         
            GameObject bubble = Instantiate(bubblePrefab, transform);
            bubble.SetActive(false); // 프리팹 인스턴스 비활성화시킨 후

            SpeechBubble speech = bubble.GetComponent<SpeechBubble>();
            StartCoroutine(BubbleByActorNumberDelay(speech, actorNumber));// 호출
            playerBubbles[actorNumber] = speech; // playerBubbles에 딕셔너리 값을 하나씩 저장 
        }
    }

    IEnumerator BubbleByActorNumberDelay(SpeechBubble speech, int actorNumber)
    {
        yield return new WaitForSeconds(0.3f);
        speech.Initialize(actorNumber); // 이동
    }

    void RemoveBubbleForPlayer(int actorNumber)
    {
        // 액터넘버값이 있다면
        if (playerBubbles.ContainsKey(actorNumber))
        {
            Destroy(playerBubbles[actorNumber]);
            playerBubbles.Remove(actorNumber); // 딕셔너리에서 삭제
        }
    }

    // 채팅을 했을 때 스피치버블이 캐릭터 머리위쪽에 나타나게
    public void ShowBubbleForPlayer(int actorNumber, string message)
    {
        // TryGetValue 메서드: 딕셔너리에 특정 키가 존재하는지 확인하고, 특정 키가 존재할 경우 그 값을 가져온다.
        // 키가 존재하지 않으면 TryGetValue는 false를 반환
        if (playerBubbles.TryGetValue(actorNumber, out SpeechBubble bubble))
        {
            bubble.gameObject.SetActive(true);
           
            bubble.GetComponent<SpeechBubble>().SetText(message);  // 추가

        }
    }

    public void HideBubbleForPlayer(int actorNumber, string message)
    {
        if (playerBubbles.TryGetValue(actorNumber, out SpeechBubble bubble))
        {
            bubble.gameObject.SetActive(true);
        }
    }


    // ==================콜백함수=============
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        CreateBubbleForPlayer(newPlayer.ActorNumber);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        RemoveBubbleForPlayer(otherPlayer.ActorNumber);
    }         
}
