using UnityEngine;

public class PostUI : BasePopUp
{
    public static PostUI instance;

    public override void Awake()
    {
        if(instance == null) instance = this;
        base.Awake();
    }




}
