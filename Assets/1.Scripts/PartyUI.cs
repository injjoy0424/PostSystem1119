using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using UnityEngine.UI;


public class PartyUI : MonoBehaviour
{
    public static PartyUI instance;

    private void Awake()
    {
        if(instance == null) instance = this;
    }

    public GameObject MemberUI;
    public Transform Content;   // MemberUI의 부모인 Vertical 오브젝트
    List<GameObject> Garbage = new List<GameObject>(); // 멤버UI 오브젝트 저장

    public void Initialize()
    {
        if(Garbage.Count > 0)
        {
            for(int i = 0; i < Garbage.Count; i++)
            {
                Destroy(Garbage[i]);
            }
            Garbage.Clear();
        }

        Party party = BaseManager.Party.GetParty(PhotonNetwork.LocalPlayer);

        if (party == null) return;

        // 파티가 존재한다면 파티 멤버수만큼 멤버UI를 생성(생성자 Instantiate())
        for(int i = 0; i < party.Members.Count; i++)
        {
            var go = Instantiate(MemberUI, Content); // MemberUI를 부모인 Content의 자식으로 생성

            go.SetActive(true);
            go.transform.Find("LeaderMark").gameObject.SetActive(party.Leader == party.Members[i]);
            go.transform.GetComponentInChildren<Text>().text = party.Members[i].NickName;

            GameObject leaveObject = go.transform.Find("LeaveParty").gameObject;
            leaveObject.SetActive(party.Members[i].NickName == PhotonNetwork.LocalPlayer.NickName);
            leaveObject.GetComponent<Button>().onClick.AddListener(() => LeavePartyButton());

            Garbage.Add(go);
        }
    }

    void LeavePartyButton()
    {
        BaseManager.Party.RequestLeaveParty(PhotonNetwork.LocalPlayer);
    }


}
