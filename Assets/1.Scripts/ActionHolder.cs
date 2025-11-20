using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.U2D;
using Photon.Pun;
using Photon.Realtime;

public enum Action_State
{
    None = 0,   // 디폴트값
    InviteParty,
    Trade,
    InviteGuild
}

public class ActionHolder : MonoBehaviourPunCallbacks
{
    public static SpriteAtlas Atlas;  // 버튼에 아틀라스 이미지 연결

    public static Dictionary<Action_State, Action> Actions = new Dictionary<Action_State, Action>();

    public static PhotonView photonView;
    public static int targetPlayerIndex;


    public static Sprite GetAtlas(string temp)
    {
        return Atlas.GetSprite(temp);
    }

    void Start()
    {
        photonView = GetComponent<PhotonView>();

        Atlas = Resources.Load<SpriteAtlas>("Atlas");

        Actions[Action_State.InviteParty] = InviteParty;
        Actions[Action_State.Trade] = Trade;
        Actions[Action_State.InviteGuild] = InviteGuild;
    }

    public static void InviteParty()
    {
        string toast = string.Format("<color=#ff0>{0}</color>님에게 파티를 초대하였습니다.",
            PhotonHelper.GetPlayerNickName(targetPlayerIndex));
        ToastPopUpManager.instance.Initialize(toast);


        // Debug.Log("파티초대 버튼 눌림!");
        photonView.RPC("ReceivePartyInvite", PhotonHelper.GetPlayer(targetPlayerIndex), 
            PhotonNetwork.LocalPlayer.ActorNumber, targetPlayerIndex);

    }

    [PunRPC]
    public void ReceivePartyInvite(int inviterID, int targetPlayerID)
    {
        string temp = string.Format("<color=#ff0>{0}</color>님께서 파티에 초대하였습니다.\n수락하시겠습니까?",
            PhotonHelper.GetPlayerNickName(inviterID));

        Action YES = () =>
        {
            Player HOST = PhotonHelper.GetPlayer(inviterID);
            Player CLIENT = PhotonHelper.GetPlayer(targetPlayerID);

            Party party = BaseManager.Party.GetParty(HOST);
            if (party == null)
            {
                BaseManager.Party.RequestCreateParty(HOST);
                party = BaseManager.Party.GetParty(HOST);
            }

            BaseManager.Party.RequestJoinParty(CLIENT, party.PartyID);
        };

        Action NO = () =>
        {
            ToastPopUpManager.instance.Initialize("파티 초대를 거절하였습니다.");
            photonView.RPC("IgnorePartyInvite", PhotonHelper.GetPlayer(targetPlayerIndex), targetPlayerID);
        };

        // 팝업호출
        PopUpManager.instance.Initialize(temp, YES, NO);
    }

    [PunRPC]
    public void IgnorePartyInvite(int targetPlayerID)
    {
        string temp = string.Format("<color=#ff0>{0}</color>님께서 파티 초대를 거절하였습니다.",
            PhotonHelper.GetPlayerNickName(targetPlayerID));
        ToastPopUpManager.instance.Initialize(temp);
    }

    public static void Trade()
    {

    }

    public static void InviteGuild()
    {

    }
}
