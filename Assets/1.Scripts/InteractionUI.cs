using UnityEngine;

public enum Interaction_State
{
    Player,
}

public class InteractionUI : MonoBehaviour
{
    [SerializeField] float yPosFloat = 1.5f;
    Animator animator;
    PlayerController playerController;

    Interaction_State m_State;
    public InteractionButtonUI[] interactionButtons;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Initialize(PlayerController controller, Interaction_State state)
    {
        playerController = controller;
        m_State = state;

        var actions = InteractionActions(state);
        for(int i=0; i < interactionButtons.Length; i++)
        {
            interactionButtons[i].Initialize(actions[i]);
        }

        animator.Play("Hexagon_Open");
    }

    private void Update()
    {
        if (playerController != null)
        {
            Vector3 targetPosition = playerController.transform.position + new Vector3(0, yPosFloat, 0);
            transform.position = Camera.main.WorldToScreenPoint(targetPosition);
        }
    }


    public void DeactiveObject()
    {
        // 비활성화상태일 때는 아무처리 하지 않도록
        if (gameObject.activeSelf == false)
        {
            return;
        }
        animator.Play("Hexagon_Hide");
    }
    public void Deactive() => gameObject.SetActive(false); // 비활성화 이벤트


    // InteractionActions()들어갈 부분
    Action_State[] InteractionActions(Interaction_State state)
    {
        Action_State[] actions = new Action_State[6];
        switch (state)
        {
            case Interaction_State.Player:
                actions[0] = Action_State.InviteParty;
                actions[1] = Action_State.Trade;
                actions[2] = Action_State.InviteGuild;
                break;
        }
        return actions;
    }


} // 메인클래스의 끝
