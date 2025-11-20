using UnityEngine;
using UnityEngine.UI;

public class InteractionButtonUI : MonoBehaviour
{
    public Image LineImage;
    public Image IconImage;
    public Text ButtonName;
    public InteractionUI interactionUI;

    Button button;

    Action_State m_Action;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Initialize(Action_State state)
    {
        m_Action = state;
        if (m_Action == Action_State.None)  // 버튼기능이 없으면 검정색으로 표시
        {
            GetComponent<Image>().color = new Color(0, 0, 0, GetComponent<Image>().color.a);
            return;
        }

        Debug.Log(state.ToString());
        // 아틀라스 이미지 연결(액션홀더)
        IconImage.gameObject.SetActive(true);
        LineImage.gameObject.SetActive(true);
        ButtonName.gameObject.SetActive(true);  
        IconImage.sprite = ActionHolder.GetAtlas(state.ToString());

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => interactionUI.DeactiveObject());  // 추가
        button.onClick.AddListener(() => ActionHolder.Actions[state]());


    }


}  // 메인클래스의 끝
