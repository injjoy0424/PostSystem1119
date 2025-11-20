using UnityEngine;
using UnityEngine.EventSystems;

public class RayManager : MonoBehaviour
{
    [SerializeField] InteractionUI interactionUI;
    [SerializeField] LayerMask playerLayer;


    // 마우스 오른쪽 눌렸을 때 호출
    void Update()
    {
        // 마우스 클릭했을 때 클릭지점에 인터랙션UI가 없을 때 처리
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject(0))
        {
            interactionUI.DeactiveObject();
        }
        if (Input.GetMouseButtonDown(1) && !EventSystem.current.IsPointerOverGameObject(0))
        {
            FindPlayerClick();
        }
    }

    void FindPlayerClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, Mathf.Infinity, playerLayer))
        {
            PlayerController player = hit.collider.GetComponent<PlayerController>();

            if (player.isMinePhoton())
            {
                return;
            }

            if(player != null)
            {
                ActionHolder.targetPlayerIndex = player.OwnerActorNumber;
                interactionUI.gameObject.SetActive(true);
                interactionUI.Initialize(player, Interaction_State.Player);
            }
            else
            {
                interactionUI.DeactiveObject();
            }
        }
        else // 인터랙션UI가 나타나있을 때 마.오 눌렸을때도 사라지게
        {
            interactionUI.DeactiveObject();
        }
    }
}
