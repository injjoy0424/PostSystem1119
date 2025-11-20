using UnityEngine;
using UnityEngine.UI;
using System;

public class PopUpManager : BasePopUp
{
    public Button yesBtn;
    public Button noBtn;
    public Text description;

    public static PopUpManager instance = null;

    public override void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        base.Awake();
    }

    public void Initialize(string temp, Action Yes, Action No)
    {
        gameObject.SetActive(true);
        description.text = temp;
        RemoveAllButtons();
        yesBtn.onClick.AddListener(() => Yes());
        noBtn.onClick.AddListener(() => No());

        yesBtn.onClick.AddListener(() => this.gameObject.SetActive(false));
        noBtn.onClick.AddListener(() => this.gameObject.SetActive(false));
    }

    void RemoveAllButtons()
    {
        yesBtn.onClick.RemoveAllListeners();
        noBtn.onClick.RemoveAllListeners();
    }
}
