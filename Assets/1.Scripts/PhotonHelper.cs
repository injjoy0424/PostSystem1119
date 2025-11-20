using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class PhotonHelper
{
    public static string GetPlayerNickName(int actorNumber)
    {
        if(PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.Players.ContainsKey(actorNumber))
        {
            return PhotonNetwork.CurrentRoom.Players[actorNumber].NickName;
        }

        return "Unknown Player!";
    }

    public static Player GetPlayer(int actorNumber)
    {
        foreach(var player in PhotonNetwork.PlayerList)
        {
            if(player.ActorNumber == actorNumber)
            {
                return player;
            }
        }
        return null;
    }
}
