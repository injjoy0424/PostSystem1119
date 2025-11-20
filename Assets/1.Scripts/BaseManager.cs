using UnityEngine;

public class BaseManager : MonoBehaviour
{
    public static FirebaseManager Firebase;

    public static PartyManager Party;// 추가

    public static BaseManager instance = null;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }

        Firebase = GetComponent<FirebaseManager>();  // 추가
        Party = GetComponentInChildren<PartyManager>(); // 추가
    }
}
