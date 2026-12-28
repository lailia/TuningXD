using UnityEngine;

public class PlayerInteractionController : MonoBehaviour
{
    //상호작용 거리
    public float interactDistance;
    //원형 반지름
    [SerializeField] private float screenRadius;
    //상호작용 레이어
    public LayerMask interactLayer;
    //장애물 레이어
    public LayerMask obstacleLayer;

    //이전 상호작용 대상
    [SerializeField] private GameObject previousTarget;

    //현재 상호작용 인터페이스
    private IInteractable currentInteractable;

    //감지된 오브젝트들
    [SerializeField] private Collider[] detectedObjects; 

    public GameObject InteractText;

    private void Update()
    {
        CheckInteractable();
    }

    //아이템 상호작용
    //레이저 타겟
    //private void CheckInteractable()
    //{
    //    Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

    //    GameObject currentTarget = null;

    //    if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
    //    {
    //        currentTarget = hit.collider.gameObject;
    //    }

    //    if (previousTarget == currentTarget)
    //    {
    //        return;
    //    }

    //    previousTarget = currentTarget;
    //    currentInteractable = null;

    //    if (currentTarget != null)
    //    {
    //        currentInteractable = currentTarget.GetComponent<IInteractable>();
    //        InteractText.SetActive(true);
    //    }
    //    else
    //    {
    //        InteractText.SetActive(false);
    //    }
    //}

    //원뿔 범위
    private void CheckInteractable()
    {
        Vector3 origin = transform.position;
        Vector3 forward = transform.forward;

        //플레이어 주변 상호작용 객체 찾기
        int count = Physics.OverlapSphereNonAlloc(
            origin,
            interactDistance,
            detectedObjects,
            interactLayer);

        float nearDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider target = detectedObjects[i];

            Vector3 targetPos = target.transform.position;

            float distance = Vector3.Distance(targetPos, origin);

            Vector3 direction = targetPos - origin;

            //vector3.Dot : 1번 매개변수와 2번 매개변수의 내각
            //1 = 0도, 0 = 90도, -1 = 180도
            if (Vector3.Dot(forward, direction) <= 0)
                continue;

            //카메라 화면 안에 있는지 체크
            Vector3 viewportPosition = Camera.main.WorldToViewportPoint(targetPos);

            if (viewportPosition.x < 0f || viewportPosition.x > 1f ||
                viewportPosition.y < 0f || viewportPosition.y > 1f)
                continue;

            //카메라 중앙과의 거리 계산
            Vector2 screenCenter = new Vector2(0.5f, 0.5f);

            Vector2 targetScreenPosition = new Vector2(
                viewportPosition.x,
                viewportPosition.y);

            float screenDistance = Vector2.Distance(
                screenCenter,
                targetScreenPosition);

            //screenRadius : 0f ~ 1f
            if (screenDistance < screenRadius)
                continue;

            //타겟과 자신 사이에 장애물이 있는지 체크
            Vector3 cameraPos = Camera.main.transform.position;

            Vector3 cameraDirection = targetPos - cameraPos;

            if (Physics.Raycast(cameraPos,
                cameraDirection.normalized,
                cameraDirection.magnitude,
                obstacleLayer))
                continue;

            //이전에 선택된 객체보다 가까운지 체크
            if (distance < nearDistance)
            {
                IInteractable interactable = target.GetComponent<IInteractable>();

                if (interactable == null)
                    continue;

                nearDistance = distance;
                currentInteractable = interactable;
            }
        }
    }

    //상호작용 버튼 클릭
    public void Interact(Inventory inventory)
    {
        if (currentInteractable != null)
        {
            ItemInstance item = currentInteractable.Interact();
            inventory.AddItem(item);
        }
    }

    //상호작용 범위 그리기
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 origin = transform.transform.position;
        Vector3 direction = transform.transform.forward;

        Gizmos.DrawRay(origin, direction * interactDistance);
    }

}
