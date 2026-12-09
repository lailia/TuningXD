using UnityEngine;
using UnityEngine.InputSystem;

//플레이어의 무기 관리 클래스
public class PlayerWeaponHandler : MonoBehaviour
{
    //무기 컨트롤러
    public WeaponController weaponController;

    //플레이어의 무기 이펙트
    public PlayerScreenEffects playerScreenEffects;

    //크로스 헤어 컨트롤러
    public CrossHairController crossHairController;

    //발사 실행
    public bool IsFire(bool isMoving, bool isAiming)
    {
        if (weaponController.TryFire())
        {
            //플레이어 전용 화면 반동
            playerScreenEffects.FireRecoil();

            //발사 기능
            //20261207 시존 코드
            //Shoot(crossHairController.SpreadCalculator(), weaponController.weapon.FinalRange());
            crossHairController.SpreadCalculator();
            Shoot(weaponController.weapon.FinalRange(), isMoving, isAiming);

            //현재 남은 탄약 텍스트
            playerScreenEffects.UpdateAmmoText(weaponController.weapon.CurrentAmmo);

            return true;
        }

        return false;
    }

    //사격
    //20261207 기존 코드
    //void Shoot(float current, float shootRange)
    //{
    //    RaycastHit hit;

    //    Vector3 targetPoint;

    //    //레이를 쏠 시작점 구하기
    //    Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;

    //    // 261204 기존 코드
    //    Vector2 spreadOffset = Random.insideUnitCircle * (current*spread);
    //    Vector2 screenPos = center + spreadOffset;

    //    //Vector2 screenPos = center;

    //    Ray ray = Camera.main.ScreenPointToRay(screenPos);

    //    if (Physics.Raycast(ray, out hit, shootRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
    //    {
    //        targetPoint = hit.point;
    //    }
    //    else
    //    {
    //        targetPoint = ray.origin + ray.direction * shootRange;
    //    }

    //    //공격자 포지션
    //    Vector3 attackerPos = GetComponentInParent<Transform>().position;

    //    weaponController.Shoot(targetPoint, attackerPos);
    //}

    //사격
    void Shoot(float shootRange,bool isMoving, bool isAiming)
    {
        RaycastHit hit;

        Vector3 targetPoint;

        Transform camTransform = Camera.main.transform;

        //카메라 정면 최대 사거리 지점
        Vector3 centerPoint = camTransform.position + (camTransform.forward * shootRange);

        float moveSpreadIncrease = isMoving ? 1.3f : 1f;
        float aimSpreadReduction = isAiming ? 0.7f : 1f;

        //랜덤 원형 범위
        Vector2 randomCircle = (Random.insideUnitCircle *
            (moveSpreadIncrease - (weaponController.weapon.FinalAccuracy() / 100f))) * aimSpreadReduction;

        //탄퍼짐 범위
        Vector3 spreadOffset = camTransform.right * randomCircle.x +
            camTransform.up * randomCircle.y;

        //최종 위치
        Vector3 finalPoint = centerPoint + spreadOffset;

        //방향
        Vector3 direction = (finalPoint - camTransform.position).normalized;

        //레이를 쏠 시작점 구하기
        Ray ray = new Ray(camTransform.position, direction);

        if (Physics.Raycast(ray, out hit, shootRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            targetPoint = hit.point;
        }
        else
        {
            //Ray.GetPoint(float range)     레이의 시작점에서 레이 방향으로 range만큼의 위치 반환
            targetPoint = ray.GetPoint(shootRange);
        }

        //공격자 포지션
        Vector3 attackerPos = transform.position;

        weaponController.Shoot(targetPoint, attackerPos);
    }

    //탄퍼짐///////////////////////////////////////////////////////////////////////////////
    //Vector3 CalculateSpread(Vector3 targetPos,float distance, float spreadAngle)
    //{
    //    float angleRad = spreadAngle * Mathf.Rad2Deg;

    //    //거리별 탄퍼짐
    //    float radius = distance * Mathf.Tan(angleRad);

    //    Vector2 randomOffset = Random.insideUnitCircle * radius;


    //}

    //재장전 시작
    public bool TryReload()
    {
        if (weaponController.TryReload())
        {
            playerScreenEffects.ShowReloadText();
            return true;
        }
        return false;
    }
    
    //재장전 종료
    public bool CheckReloadIsFinish()
    {
        if (weaponController.Reloading(Time.deltaTime))
        {
            playerScreenEffects.HideReloadText();      
            playerScreenEffects.UpdateAmmoText(weaponController.weapon.CurrentAmmo);
            return true;
        }
        return false;
    }

    public void SetWeapon(WeaponInstance weapon)
    {
        crossHairController.SetSpread(weapon);
        weaponController.SetWeapon(weapon);
        playerScreenEffects.SetRecoil(weapon.FinalRecoil());
        playerScreenEffects.UpdateAmmoText(weapon.CurrentAmmo);
    }

    public void UpdateCrossHair(bool isMove, bool isAimInput)
    {
        crossHairController.UpdateSpread(isMove, isAimInput);
        playerScreenEffects.CheckAim(isAimInput);
    }
}
