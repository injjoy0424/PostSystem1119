using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using Photon.Realtime;

public class PartyManager : MonoBehaviourPunCallbacks
{
    // 파티 리스트(파티들이 들어가있는 파티리스트)
    Dictionary<int, Party> activeParties = new Dictionary<int, Party>();

    // 파티가 존재하는지 여부 체크
    public Party GetParty(Player player)
    {
        foreach(var party in activeParties.Values)
        {
            if(party.IsMember(player))
            {
                return party;
            }
        }
        return null;
    }

    // 플레이어가 파티에 가입되어 있는지 체크
    public bool HasParty(Player player)
    {
        foreach(var party in activeParties.Values)
        {
            if (party.IsMember(player))
            {
                return true;
            }
        }
        return false;
    }

    [PunRPC]
    public void RPC_CreateParty(int partyID, int leaderID)
    {
        if (activeParties.ContainsKey(partyID)) return;

        Player leader = PhotonHelper.GetPlayer(leaderID);
        if (leader == null) return;

        Party newParty = new Party(partyID, leader);
        activeParties.Add(partyID, newParty);

        PartyUI.instance.Initialize();  // 추가
    }

    public void RequestCreateParty(Player leader)
    {
        if (HasParty(leader)) return;

        int partyID = activeParties.Count + 1;
        photonView.RPC("RPC_CreateParty", RpcTarget.AllBuffered, partyID, leader.ActorNumber);
    }

    // 특정 플레이어를 파티에 참가시키기
    [PunRPC]
    public void RPC_JoinParty(int playerID, int partyID)
    {
        if (!activeParties.ContainsKey(partyID)) return;

        Player player = PhotonHelper.GetPlayer(playerID);
        if (player == null || HasParty(player)) return;

        activeParties[partyID].AddMember(player);
        PartyUI.instance.Initialize();  // 추가
    }

    public void RequestJoinParty(Player player, int partyID)
    {
        photonView.RPC("RPC_JoinParty", RpcTarget.AllBuffered, player.ActorNumber, partyID);
    }

    // 파티 탈퇴(멤버 제외시키기)
    [PunRPC]
    public void RPC_LeaveParty(Player player)
    {
        if (player == null) return;

        Party party = GetParty(player);
        if (party != null)
        {
            party.RemoveMember(player);
            PartyUI.instance.Initialize();  // 추가
            if (party.Members.Count == 0)
            {
                activeParties.Remove(party.PartyID);
            }
            else
            {
                for(int i = 0; i < party.Members.Count; i++)
                {
                    photonView.RPC("RPC_NotifyPartyMemeberLeft", party.Members[i], player);
                }
            }
        }
    }

    public void RequestLeaveParty(Player player)
    {
        photonView.RPC("RPC_LeaveParty", RpcTarget.AllBuffered, player);
    }

    [PunRPC]
    public void RPC_NotifyPartyMemeberLeft(Player player)
    {
        string temp = string.Format("<color=#ff0>{0}</color>님께서 파티를 탈퇴하였습니다.", player.NickName);
        ToastPopUpManager.instance.Initialize(temp);
    }

    // 콜백함수
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (HasParty(otherPlayer))
        {
            photonView.RPC("RPC_LeaveParty", RpcTarget.AllBuffered, otherPlayer);
        }
    }
}
