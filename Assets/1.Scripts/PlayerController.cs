using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    CharacterController characterController;
    Animator animator;

    public float speed;

    PhotonView view;

    public int OwnerActorNumber {  get; private set; }
    // private set - 클래스 외부에서는 값을 수정하지 못하게 설정

    // 액터넘버를 받아와서 isMine(나)이면 액터넘버를 변경,다른 플레이어에게도 전달
    public void Initialize(int actoNumber)
    {
        if (isMinePhoton())
        {
            OwnerActorNumber = actoNumber;
            view.RPC("SetActorNumber", RpcTarget.AllBuffered, actoNumber);
            // RpcTarget.AllBuffered: 접속하지 않은 플레이어도 RPC호출이 실행되도록(보관)
        }
    }

    public bool isMinePhoton()
    {
        return view.IsMine;
    }


    // RPC : 네트워크 상의 다른 플레이어가 실행하고 있는 메서드를 호출할 때 사용
    [PunRPC]
    public void SetActorNumber(int actorNumber)
    {
        OwnerActorNumber = actorNumber;

    }

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        view = GetComponent<PhotonView>();
    }
    
    void Update()
    {
        if (!view.IsMine) return;  // IsMine이 false이면 다음 문장 실행 안되게
        
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(h, 0, v);
        
        if(movement.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(movement.x, movement.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, targetAngle, 0);
            characterController.Move(movement * speed * Time.deltaTime);
            animator.SetFloat("Movement", movement.magnitude);
        }
        else  // 0.1보다 작으면
        {
            animator.SetFloat("Movement", 0);
        }      
    }
}
