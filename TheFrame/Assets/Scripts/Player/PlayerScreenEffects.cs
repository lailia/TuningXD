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
    public CinemachineCamera cinemachineCamera;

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
        ChangeFov();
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

    //화면 줌 인, 줌 아웃
    void ChangeFov()
    {
        //필수
        cinemachineCamera.Lens.FieldOfView =
            Mathf.Lerp(cinemachineCamera.Lens.FieldOfView, currentFov, Time.deltaTime * aimSpeed);
    }

    //조준 했는지 체크
    public void CheckAim(bool isAiming)
    {
        //필수
        currentFov = isAiming ? minFov : maxFov;
    }
}
