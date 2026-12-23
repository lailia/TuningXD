using TMPro;
using UnityEngine;


public class Player : MonoBehaviour, IDamageable
{
    //방어구
    public ArmorInstance armor;

    //애니메이터
    public Animator playerAni;

    //기본 스탯
    //피해 감소
    public float reduce;
    //최대 체력
    public float MaxHealth;
    //체력
    public float currentHealth;
    //최대 탄약
    public float maxAmmo;
    //기본 속도
    public float speed;
    //현재 속도
    public float currentSpeed;
    //중력 가속도
    public float gravity;                   

    //플레이어가 바라볼 카메라 거리
    public float lookDistance;

    //플레이어의 무기 관리 코드
    public PlayerWeaponHandler playerWeaponHandler;
    //캐릭터 컨트롤러 컴포넌트
    public CharacterController characterController;
    //인벤토리
    public Inventory inventory;

    //상체 트랜스폼
    public Transform spine;

    //움직이는지 체크
    private bool isMoving = false;
    //달리는 중인지 체크
    private bool isRunning = false;

    //발사 버튼을 눌렀는지 체크
    private bool isAttacking = false;
    //재장전 버튼을 눌렀는지 체크
    //private bool isReloading = false;

    //조준 버튼을 눌렀는지 체크
    private bool isAiming = false;

    //방향키 방향
    private Vector2 dir;
    //움직일 속도
    private Vector3 moveInput;

    //상호작용 거리
    public float interactDistance;
    public LayerMask interactLayer;

    //이전 상호작용 대상
    [SerializeField]
    private GameObject previousTarget;
    //현재 상호작용 인터페이스
    private IInteractable currentInteractable;

    public GameObject InteractText;

    private void Start()
    {
        Init();
        inventory.Init();
    }

    private void Update()
    {
        PlayerMove(dir, isRunning);

        if(isAttacking)
        {
            WeaponFire(isMoving, isAiming);
        }

        playerWeaponHandler.UpdateCrossHair(isMoving, isAiming);

        if(playerWeaponHandler.CheckReloadIsFinish())
        {
            playerAni.SetBool("Reloading", false);
        }

        CheckInteractable();
    }

    private void LateUpdate()
    {
        PlayerLook(lookDistance);
    }

    //플레이어 초기화
    public void Init()
    {
        currentHealth = MaxHealth;
    }

    //플레이어 이동
    public void PlayerMove(Vector2 dir, bool isRunning)
    {
        if(isRunning)
        {
            if (dir.y > 0f)
            {
                currentSpeed = speed * 1.5f;
            }
            else
            {
                currentSpeed = speed;
            }
        }
        else
        {
            currentSpeed = speed;
        }

        moveInput = transform.forward * dir.y + transform.right * dir.x + transform.up * moveInput.y;

        if (characterController.isGrounded == false)
            moveInput.y -= gravity * Time.deltaTime;
        else
            moveInput.y = 0;

        if (dir == Vector2.zero)
        {
            isMoving = false;
        }
        else
        {
            isMoving = true;
        }

        MoveAnimation();

        characterController.Move(moveInput * (currentSpeed) * Time.deltaTime);
    }

    //플레이어가 바라보는 방향으로 회전
    public void PlayerLook(float lookDistance)
    {
        Vector3 dir = Camera.main.transform.position + (Camera.main.transform.forward * lookDistance);
        transform.LookAt(new Vector3(dir.x, transform.position.y, dir.z));

        Vector3 newDir = dir - spine.position;
        spine.rotation = Quaternion.LookRotation(newDir) * Quaternion.Euler(0f, -60f, -110f);

        //spine.up = new Vector3(dir.z, dir.y, dir.x);
        //spine.LookAt(dir);
    }

    //플레이어 텔레포트
    public void Teleport(Vector3 point)
    {
        characterController.enabled = false;
        transform.position = point;
        characterController.enabled = true;
    }

    //장착 무기 변경
    public void SetWeapon(WeaponInstance weapon)
    {
        if (weapon.weapon != null)
        {
            playerWeaponHandler.SetWeapon(weapon);
            lookDistance = weapon.FinalRange();
        }
        else
        {
            playerWeaponHandler.SetWeapon(new WeaponInstance());
            lookDistance = 20f;
        }
    }

    //장착 방어구 변경
    public void SetArmor(ArmorInstance armor)
    {
        if(armor!=null)
        {
            this.armor = armor;
        }
        else
        {
            this.armor = null;
        }
    }

    //이동 입력이 들어왔는지
    public void SetMoveDir(Vector2 dir)
    {
        this.dir = dir;
    }

    public void SetRunning(bool isRunning)
    {
        this.isRunning = isRunning;
    }

    //공격 입력이 들어왔는지
    public void SetAttacking(bool isAttacking)
    {
        this.isAttacking = isAttacking;
    }

    //조준 입력이 들어왔는지
    public void SetAiming(bool isAiming)
    {
        playerWeaponHandler.CheckAim(isAiming);
        this.isAiming = isAiming;
    }

    //재장전 실행
    public void Reload()
    {
        if (playerWeaponHandler.TryReload())
        {
            playerAni.SetBool("Reloading", true);
        }
    }

    //사격 실행
    void WeaponFire(bool isMoving, bool isAiming)
    {
        if (playerWeaponHandler.IsFire(isMoving,isAiming))
        {
            playerAni.SetTrigger("Shoot");
        }
    }

    //움직일때 실행할 애니메이션
    void MoveAnimation()
    {
        playerAni.SetFloat("X", dir.x);
        playerAni.SetFloat("Y", dir.y);
        playerAni.SetFloat("Speed", currentSpeed);
        if (currentSpeed > speed)
        {
            playerAni.SetBool("Aiming", false);
        }
        else
        {
            playerAni.SetBool("Aiming", true);
        }
    }

    //피격 시스템
    public void TakeDamage(DamageInfo damageInfo)
    {
        float totalDamage = damageInfo.damage - (damageInfo.damage * (reduce / 100f));
        currentHealth -= totalDamage;

        if (currentHealth<=0f)
        {
            //사망
            currentHealth = 0f;
        }
    }


    //아이템 상호작용
    private void CheckInteractable()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        GameObject currentTarget = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
        {
            currentTarget = hit.collider.gameObject;
        }

        if (previousTarget == currentTarget)
        {
            return;
        }

        previousTarget = currentTarget;
        currentInteractable = null;

        if (currentTarget != null)
        {
            currentInteractable = currentTarget.GetComponent<IInteractable>();
            InteractText.SetActive(true);
        }
        else
        {
            InteractText.SetActive(false);
        }
    }

    //상호작용 버튼 클릭
    public void Interact()
    {
        if (currentInteractable != null)
        {
            ItemInstance item = currentInteractable.Interact();
            inventory.AddItem(item);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 origin = Camera.main.transform.position;
        Vector3 direction = Camera.main.transform.forward;

        Gizmos.DrawRay(origin, direction * interactDistance);
    }
}
