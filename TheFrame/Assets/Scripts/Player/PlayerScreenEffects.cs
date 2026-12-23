using TMPro;
using Unity.Cinemachine;
using UnityEngine;

//WeaponEffect로 변경, 카메라 반동, 총구 화염, 발사 음 관리
public class PlayerScreenEffects : MonoBehaviour
{
    //탄창 텍스트
    public TextMeshProUGUI AmmoText;

    //재장전 텍스트
    public TextMeshProUGUI reloadText;

    //카메라
    public CinemachineCamera thirdLookCamera;
    public CinemachineCamera firstLookCamera;

    //1인칭 조준경
    public GameObject scopeOverlay;
    //조준경 투명 적용시킬 원형 마스크
    public RectTransform scopeMask;
    //조준경 이미지
    public RectTransform scopeImage;

    //스코프 크기
    private float scopeMinScale = 0.1f;
    private float scopeMaxScale = 1f;
    private float currentScopeScale = 1f;

    //스코프 크기 변경 속도
    private float scopeSpeed = 4f;

    //카메라 회전값
    public CinemachinePanTilt firstPanTilt;
    public CinemachineOrbitalFollow thirdOrbitalFollow;
    public Transform rotationReference;

    [Header("Recoil")]
    public Transform pivot;                         //총기 반동용 타겟

    //반동 수치(%)
    public float recoilPer;
    public float per1;
    public float per2;

    private Vector2 currentPos;                 //반동용 포지션
    private Vector2 targetPos;                  //반동용 포지션

    //에임 줌인, 줌아웃, 변경 스피드
    private float minFov = 30f;
    private float maxFov = 60f;
    private float currentFov = 60f;
    private float aimSpeed = 10f;

    //반동 세기
    private float recoil = 0f;
    private float halfRecoil = 0f;

    private void Update()
    {
        RecoilPivot();
        ScopeUpdate(Time.deltaTime);
        FirstCameraPositionUpdate();
    }

    //발사 할 때 반동
    public void FireRecoil()
    {
        //필수
        targetPos += new Vector2(Random.Range(-halfRecoil, halfRecoil), recoil) * recoilPer;
    }

    //반동 제어
    public void RecoilPivot()
    {
        //필수
        targetPos = Vector2.Lerp(targetPos, Vector2.zero, per1 * Time.deltaTime);
        currentPos = Vector2.Lerp(currentPos, targetPos, per2 * Time.deltaTime);

        // Pivot 위치 이동
        pivot.localPosition = new Vector3(-currentPos.x, currentPos.y, 0f);
    }

    //무기 변경 시마다 반동 세기 설정
    public void SetRecoil(float recoil)
    {
        //필수
        this.recoil = recoil / 200f;
        halfRecoil = this.recoil / 2f;
    }

    //현재 탄약 텍스트
    public void UpdateAmmoText(float currentAmmo)
    {
        //선택
        AmmoText.text = $"{currentAmmo}";
    }

    //재장전 시작 시 텍스트
    public void ShowReloadText()
    {
        //선택
        reloadText.text = $"Reload...";
        reloadText.gameObject.SetActive(true);
    }

    //재장전 종료 시 텍스트
    public void HideReloadText()
    {
        //선택
        reloadText.gameObject.SetActive(false);
    }

    //조준 했는지 체크
    public void CheckAim(bool isAiming)
    {
        if (isAiming)
        {
            ScopeOn();
        }

        //카메라 변경
        thirdLookCamera.Priority.Value = isAiming ? 0 : 10;
        firstLookCamera.Priority.Value = isAiming ? 10 : 0;
    }

    //3인칭에서 1인칭으로 바뀔 때 바라보는 방향 설정
    void FirstLookCameraRotation()
    {
        Quaternion cameraRotation = Camera.main.transform.rotation;

        Vector3 angles = cameraRotation.eulerAngles;

        float pitch = angles.x > 180f ?
            angles.x - 360f : angles.x;

        float pan = angles.y > 180f ?
            angles.y - 360f : angles.y;

        //firstPanTilt.PanAxis.Value = angles.y;
        firstPanTilt.PanAxis.Value = pan;
        firstPanTilt.TiltAxis.Value = Mathf.Clamp(pitch, -70f, 70f);
    }

    void ThirdLookCameraRotation()
    {
        Vector3 lookDirection = firstLookCamera.transform.forward;

        Vector3 euler = Quaternion.LookRotation(lookDirection).eulerAngles;

        //float horizontalAngle = euler.y;
        float verticalAngle = euler.x;

        //thirdOrbitalFollow.HorizontalAxis.Value = horizontalAngle;
        thirdOrbitalFollow.VerticalAxis.Value = verticalAngle;
        // 1인칭 카메라의 Rotation을 3인칭 카메라 rotation에 그대로 적용
        // 공통된 위치를 정할 필요가 있어 보임.
        // 
    }

    //조준경 활성화
    void ScopeOn()
    {
        if (!scopeOverlay.activeSelf)
            scopeOverlay.SetActive(true);

        currentScopeScale = scopeMinScale;

        scopeMask.localScale = new Vector3(currentScopeScale, currentScopeScale, 1f);
        scopeImage.localScale = new Vector3(currentScopeScale, currentScopeScale, 1f);
    }

    //조준경 크기 작았다가 커짐
    void ScopeUpdate(float deltaTime)
    {
        if(!scopeOverlay.activeSelf)
        {
            return;
        }

        if (firstLookCamera.Priority.Value == 10f)
        {
            currentScopeScale += scopeSpeed * deltaTime;
        }
        else if (thirdLookCamera.Priority.Value == 10f)
        {
            currentScopeScale -= scopeSpeed * deltaTime;
        }

        currentScopeScale = Mathf.Clamp(currentScopeScale, scopeMinScale, scopeMaxScale);

        if(currentScopeScale<=scopeMinScale)
        {
            ScopeOff();
        }

        scopeMask.localScale = new Vector3(currentScopeScale, currentScopeScale, 1f);
        scopeImage.localScale = new Vector3(currentScopeScale, currentScopeScale, 1f);
    }

    //스코프 비활성화
    void ScopeOff()
    {
        if (scopeOverlay.activeSelf)
            scopeOverlay.SetActive(false);
    }

    //1인칭 카메라 위치를 3인칭 카메라의 정면이도록 설정
    void FirstCameraPositionUpdate()
    {
        //Vector3 thirdPos = thirdLookCamera.transform.position;
        //Vector3 offset = thirdLookCamera.transform.forward * 3f;
        ////0.35f,2f,3f
        //Vector3 finalPos = thirdPos + offset;

        //rotationReference.transform.position = finalPos;

        Quaternion cameraRotation = thirdLookCamera.transform.rotation;

        Vector3 angles = cameraRotation.eulerAngles;

        float pitch = angles.x > 180f ?
            angles.x - 360f : angles.x;

        float pan = angles.y > 180f ?
            angles.y - 360f : angles.y;

        //firstPanTilt.PanAxis.Value = angles.y;
        firstPanTilt.PanAxis.Value = pan;
        firstPanTilt.TiltAxis.Value = Mathf.Clamp(pitch, -70f, 70f);
    }
}
