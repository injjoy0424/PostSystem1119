using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Linq;
using UnityEngine.UI;
using System.Collections;
using System;  // 추가

public class SpeechBubble : MonoBehaviour
{
    [Range(0f, 5f)]
    public float yPosFloat = 2f;
    [HideInInspector]  public Transform target;

    public Text SpeechText; // 말풍선 내부 텍스트

    Animator animator;  // 애니메이터 컴포넌트 변수

    Coroutine coroutine;   // 코루틴 변수

    public void Initialize(int actorNumber)
    {
        animator = GetComponent<Animator>();

        target = FindPlayerTransformByActorNumber(actorNumber);

        // 액터넘버가 동일한 플레이어를 할당
        // Player targetPlayer = PhotonNetwork.PlayerList.FirstOrDefault(p => p.ActorNumber == actorNumber);
        // 만약 그 플레이어가 있다면(널이아니면) 타겟플레이어의 태그오브젝트를 게임오브젝트로 처리한후에 트랜스폼값을 가져온다.
        /*
        if(targetPlayer != null)
        {
            target = ((GameObject)targetPlayer.TagObject).transform;
        }
        */
    }

    Transform FindPlayerTransformByActorNumber(int targetActorNumber)
    {
        PlayerController[] allPlayers = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        foreach(PlayerController player in allPlayers)
        {
            if(player.OwnerActorNumber == targetActorNumber)
            {
                return player.transform.transform;
            }
        }
        return null;
    }

    // 말풍선 텍스트를 갱신
    public void SetText(string message)
    {
        // 이미 실행중인 코루틴이 있다면 중단하고, 즉시 닫은 후(0초대기) 새 텍스트로 열기
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = StartCoroutine(HideCoroutine(0.0f, () =>
            {
                SpeechText.text = message;
                animator.Play("SpeechBubble_Open");
                // 새로운 메시지도 3초뒤에 자동으로 닫히게
                coroutine = StartCoroutine(HideCoroutine(3.0f, null));
            }));
            return; // 종료(아래 코드 실행되지 않게)
        }
        else
        {
            // 코루틴이 실행중이지 않다면(최초 표시 등) 바로 텍스트 열기
            SpeechText.text = message;
            animator.Play("SpeechBubble_Open");
            coroutine = StartCoroutine(HideCoroutine(3.0f, null));
        }
    }

    //말풍선 사라지게(코루틴)
    IEnumerator HideCoroutine(float timer, Action action)
    {
        yield return new WaitForSeconds(timer);  // 지정한 시간만큼 대기(3초)
        animator.Play("SpeechBubble_Hide");  // 닫힘 애니메이션 재생
        yield return new WaitForSeconds(0.3f);  //0.3간 대기
        if(action != null)  // 만약 추가동작이 있다면(글자 바꾸고 다시 열기 등 후처리)
        {
            action?.Invoke();
            yield break;   // 종료
        }
        else
        {
            // 추가 동작이 없다면 말풍선 자체를 비활성화하여서 종료 상태
            gameObject.SetActive(false);
        }
        // 다음 호출에 대비해서 코루틴 상태 초기화
        coroutine = null;
    }

    private void LateUpdate()
    {
        if(target != null)
        {
            Vector3 targetPosition = target.position + new Vector3(0, yPosFloat, 0);
            transform.position = Camera.main.WorldToScreenPoint(targetPosition);
        }
    }
}
