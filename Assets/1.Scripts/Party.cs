using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

public class Party
{
    public int PartyID { get; private set; }
    
    public Player Leader { get; private set; }

    public List<Player> Members {  get; private set; }

    public Party(int partyID, Player leader)
    {
        PartyID = partyID;
        Leader = leader;  // 파티장(리더)
        Members = new List<Player>() { leader };
        // List<T> 변수명 = new List<T>(){ 값1, 값2, ....};
    }

    // 파티멤버 추가
    public bool AddMember(Player player)
    {
        if (!Members.Contains(player))
        {
            Members.Add(player);
            return true;
        }
        else
        {
            return false;
        }
    }

    // 파티멤버 탈퇴 or 추방(제외)
    public bool RemoveMember(Player player)
    {
        if (Members.Contains(player))
        {
            Members.Remove(player);
            // 파티장이 탈퇴할 경우
            if (player == Leader && Members.Count > 0)
            {
                Leader = Members[0];
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    // 멤버리스트에 남아있는 플레이어어 있는지 파악해서
    // 남아있으면 그 파티의 파티멤버로 추가
    public bool IsMember(Player player)
    {
        return Members.Contains(player);
    }

    // 파티 해산
    public void DisbandParty()
    {
        Members.Clear();
    }
}
