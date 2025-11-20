using UnityEngine;

public class BasePopUp : MonoBehaviour
{

    public virtual void Awake()
    {
        transform.localScale = Vector3.one;
        gameObject.SetActive(false);
    }


}
