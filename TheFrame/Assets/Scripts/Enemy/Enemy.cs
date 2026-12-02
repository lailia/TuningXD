using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

enum EnemyMission
{
    patrol,
    search,
    watchGuard,
    normalBattle,
    stationaryBattle
}

public enum EnemyState
{
    alert,                  //경계
    round,                  //순회
    watch,                  //주시
    attack,                 //공격
    reload,                 //재장전
    tracking,               //추적
    inCover,                //엄폐
    lastLocationWatch,      //마지막 위치 주시
    runaway,                //도망
    dead                    //사망
}

public class Enemy : MonoBehaviour, IDamageable
{
    //적 스탯-----------------------------
    //HP
    public float maxHealth;
    public float currentHealth;

    //피해감소율
    private float reduce;

    //스피드
    [SerializeField]
    private float speed = 2f;

    //대상을 바라봐야하는지 체크
    private bool isRotation;
    //죽었는지 체크
    private bool isDead;

    //회전에 사용될 변수들
    private float angle = 0f;
    private Vector3 targetDir = new Vector3();
    private Quaternion targetRotation = new Quaternion();

    //주 무기
    public Weapon weaponData;

    //죽을때 드랍아이템 떨어뜨리기 위한 드랍아이템 매니저
    [SerializeField]
    private DropItemManager dropItemManager;

    //상태
    [SerializeField]
    private EnemyMission mission;
    [SerializeField]
    private EnemyState state;

    //상태 시작 확인
    [SerializeField]
    private bool startState;

    //네비메쉬
    public NavMeshAgent agent;

    //애니메이션
    public Animator ani;

    //감각 범위
    public EnemyDetectionZone detectionZone;

    //감각 거리
    public float detectRadius;

    //무기 핸들러
    public EnemyWeaponHandler enemyWeaponHandler;

    //엄폐 AI
    public EnemyCoverAI enemyCoverAI;

    //엄폐 포인트 정보
    [SerializeField]
    private CoverPoint coverPoint;

    //경계 지속 시간
    private float alertTime = 5f;

    //엄폐 지속 시간
    private float coverTime;

    //순찰 미션 관련----------------------------------------------------
    //순찰 지점
    public List<Vector3> patrolRoute;
    public int patrolIndex;
    public bool patrolCheck;

    //전투 미션 관련--------------------------------------
    //현재 갈 위치
    private Vector3 targetPos;

    //적 기능-----------------------------
    //피격
    //상태 변경

    //이동
    //사격/재장전
    //사망

    //감지 스크립트------------------------------------
    //시야 감지
    //소리 감지

    void Start()
    {
        //Initialize();
    }

    //테스트용 임의 설정
    //public void Initialize()
    //{
    //    currentHealth = maxHealth;

    //    state = EnemyState.alert;

    //    patrolPoint = new List<Vector3>();
    //    patrolPoint.Add(new Vector3(0f, 0f, 20f));
    //    patrolPoint.Add(new Vector3(5f, 0f, 20f));

    //    startState = true;

    //    //적을 순찰지점 마지막 위치로 이동
    //    transform.position = patrolPoint[patrolPoint.Count - 1];

    //    detectionZone.Init(detectRadius);

    //    WeaponInstance weapon = new WeaponInstance(weaponData);
    //    weapon.Init();

    //    enemyWeaponHandler.Init(weapon);
    //}

    //EnemyManager에서 생성할 때 사용하게 상세 설정 가능하게
    public void Initialize(List<Vector3> patrolRoute,
        ObjectPoolManager poolManager,
        DropItemManager dropItemManager)
    {
        currentHealth = maxHealth;

        state = EnemyState.alert;

        this.patrolRoute = patrolRoute;

        patrolIndex = patrolRoute.Count >= 2 ? 1 : 0;

        startState = true;

        detectionZone.Init(detectRadius);

        WeaponInstance weapon = new WeaponInstance(weaponData);
        weapon.Initialize();
        enemyWeaponHandler.Initialize(weapon, poolManager);

        this.dropItemManager = dropItemManager;
    }

    void Update()
    {
        if (isDead)
            return;

        switch (mission)
        {
            case EnemyMission.patrol:
            case EnemyMission.search:
                if (detectionZone.isTargetDetected)
                {
                    if (enemyWeaponHandler.IsTargetInRange(detectionZone.targetTransform.position))
                    {
                        mission = EnemyMission.normalBattle;
                        state = EnemyState.attack;
                    }
                    else
                    {
                        targetPos = detectionZone.targetTransform.position;
                        mission = EnemyMission.search;
                        state = EnemyState.tracking;
                    }
                    startState = true;
                }
                break;
            case EnemyMission.watchGuard:
                break;
            case EnemyMission.normalBattle:
                if ((state == EnemyState.inCover || state == EnemyState.tracking) && detectionZone.isTargetDetected)
                {
                    ani.SetBool("Aiming", true);
                    state = EnemyState.attack;
                    startState = true;
                }
                break;
        }

        //스테이트를 넣은 이유
        switch (state)
        {
            case EnemyState.alert:
                UpdateAlert();
                break;
            case EnemyState.round:
                UpdateRound();
                break;
            case EnemyState.watch:
                UpdateWatch();
                break;
            case EnemyState.attack:
                UpdateAttack();
                break;
            case EnemyState.reload:
                UpdateReload(Time.deltaTime);
                break;
            case EnemyState.tracking:
                UpdateTracking();
                break;
            case EnemyState.inCover:
                UpdateCover(Time.deltaTime);
                break;
            case EnemyState.lastLocationWatch:
                break;
            case EnemyState.dead:
                Dead();
                break;
        }

        //if(순찰 임무)
        //{
        // 순찰 임무에 대한 코드(ex. 순찰 지점으로 이동)
        // navMe

        // 탐색, 전투
        //if(소리를 들었다)
        //  mission = 탐색 임무;

        //if(플레이어를 발견)
        //  mission = 전투 임무;
        //}
        //else if(탐색 임무)
        //{

        //}
        //else if(전투 임무)
        //{
        //  플레이어를 향해 조준!
        //
        //  if(플레이어를 놓침!)
        //      mission = 순찰 임무
        //}
    }

    //순찰 미션--------------------------------------------------------------------------
    //경계 상태 행동
    void UpdateAlert()
    {
        if(startState)
        {
            //경계 시간 초기화
            alertTime = 5f;
            //이동 멈춤
            agent.isStopped = true;
            //이동 애니메이션 멈춤
            ani.SetFloat("Y", 0f);
            ani.SetBool("Alert", true);
            //처음 시작 조건 멈춤
            startState = false;
        }

        alertTime -= Time.deltaTime;
        if (alertTime > 0f)
        {
            //감각 콜리더 감지 각도 증가
        }
        else if (alertTime <= 0f)
        {
            //감각 콜리더 감지 각도 원상 복귀

            ani.SetBool("Alert", false);
            startState = true;
            if(coverPoint!=null)
            {
                coverPoint.ReleaseOccupied();
                coverPoint = null;
            }
            switch (mission)
            {
                case EnemyMission.patrol:
                case EnemyMission.search:
                case EnemyMission.normalBattle:
                    mission = EnemyMission.patrol;
                    state = EnemyState.round;
                    break;
                case EnemyMission.watchGuard:
                    state = EnemyState.watch;
                    break;
            }
        }
    }

    //순회 상태 행동
    void UpdateRound()
    {
        //시작할 때 한번만 실행이 필요할 때
        //if (startState)
        //{
        //    startState = false;
        //}

        Vector3 nowPatrolPoint = patrolRoute[patrolIndex];

        SetTargetPosition(nowPatrolPoint);

        //이동 중인지 체크 후 이동이 끝났다면 경계로 변경
        if (CheckArrival(nowPatrolPoint))
        {
            //패트롤 인덱스 변경
            if (patrolIndex == patrolRoute.Count - 1)
                patrolCheck = true;
            else if (patrolIndex == 0)
                patrolCheck = false;

            if (!patrolCheck)
            {
                patrolIndex++;
            }
            else
            {
                patrolIndex--;
            }

            startState = true;
            state = EnemyState.alert;
        }
    }

    //탐색 미션----------------------------------------------------------------------------
    //주시 상태 행동

    void UpdateWatch()
    {
        //시작 할 때 한번만
        if (startState)
        {
            ani.SetBool("Alert", false);
            startState = false;
        }

        //만약 소리가 들린 방향과 현재 바라보는 방향의 차이가 1도 미만이면 state를 movement로 바꿈
        if (!TargetRotation(targetPos))
        {
            startState = true;
            state = EnemyState.tracking;
        }
    }

    void UpdateTracking()
    {
        if (startState)
        {
            ani.SetBool("Alert", false);
            ani.SetBool("Aiming", false);
            startState = false;
            speed = 5f;
        }

        SetTargetPosition(targetPos);

        if (CheckArrival(targetPos)) // 추적하다가 '목적지에 도달하면' 경계 상태가 된다.
        {
            startState = true;
            speed = 2f;

            if (mission == EnemyMission.search)
            {
                state = EnemyState.alert;
            }
            else if(mission == EnemyMission.normalBattle)
            {
                ani.SetBool("Aiming", true);

                state = EnemyState.inCover;
            }
        }
    }

    //공격 상태 실행
    void UpdateAttack()
    {
        if (startState)
        {
            ani.SetFloat("Y", 0f);
            ani.SetBool("Alert", false);
            ani.SetBool("Aiming", true);
            agent.isStopped = true;
            startState = false;
        }

        //만약 타겟 감지가 실패하면
        if (!detectionZone.isTargetDetected ||
            !enemyWeaponHandler.IsTargetInRange(detectionZone.targetTransform.position))
        {
            targetPos = detectionZone.targetLastPos;
            startState = true;
            mission = EnemyMission.search;
            state = EnemyState.tracking;
            return;
        }

        //회전이 필요하면 회전
        TargetRotation(detectionZone.targetTransform.position);

        //발사가 가능하면 발사
        if (enemyWeaponHandler.Fire(detectionZone.targetTransform.position))
        {
            ani.SetTrigger("Shoot");
        }

        //재장전이 필요하면 실행
        if (enemyWeaponHandler.IsReload)
        {
            state = EnemyState.reload;
            startState = true;
        }
    }

    //재장전 상태 실행
    void UpdateReload(float deltaTime)
    {
        if (startState)
        {
            //혹시 이동 애니메이션이 실행되고 있었다면 이동 애니메이션 멈춤
            ani.SetFloat("Y", 0f);
            ani.SetBool("Alert", false);
            ani.SetBool("Reloading", true);
            agent.isStopped = true;
            startState = false;
        }

        //만약 타겟 감지가 실패하면
        if (!detectionZone.isTargetDetected)
        {
            ani.SetBool("Reloading", false);
            targetPos = detectionZone.targetLastPos;
            startState = true;
            mission = EnemyMission.search;
            state = EnemyState.tracking;
            return;
        }

        //회전이 필요하면 회전
        TargetRotation(detectionZone.targetTransform.position);

        //재장전이 끝나면
        if (!enemyWeaponHandler.IsReload)
        {
            ani.SetBool("Reloading", false);
            startState = true;
            state = EnemyState.attack;
        }
    }

    //엄폐 상태
    void UpdateCover(float deltaTime)
    {
        if(startState)
        {
            //엄폐 시작할 때 
        }

        //일정 시간동안 엄폐 실행
        if (coverTime < 10f)
        {
            coverTime += deltaTime;
        }
        else
        {
            coverTime = 0f;
            mission = EnemyMission.patrol;
            state = EnemyState.round;
        }

        //엄폐 중 피격 시 공격자 근처로 달려서 이동
    }

    //죽었을 때 실행
    void Dead()
    {
        if(!isDead)
        {
            GetComponent<Collider>().enabled = false;
            detectionZone.enabled = false;
            agent.enabled = false;
            ani.SetBool("Dead", true);
            isDead = true;
        }
    }

    //목적지를 설정하여 이동하는 함수
    void SetTargetPosition(Vector3 targetPos)
    {
        //만약 설정 위치가 있으며 그 위치와 받아온 위치가 다르면 목적지 재설정
        if ((agent.destination - targetPos).sqrMagnitude > 0.01f)
        {
            agent.speed = speed;
            //위치 설정
            agent.SetDestination(targetPos);
            //멈춤 상태 해제
            agent.isStopped = false;
            //이동 애니메이션
            ani.SetFloat("Y", 1f);
            ani.SetFloat("Speed", speed);
        }
    }

    //설정한 목적지에 도착했는지 확인하는 함수
    bool CheckArrival(Vector3 pos)
    {
        //만약 설정한 위치에 도달했다면
        if (agent.pathPending)
            return false;

        //경로 존재, 목적지 도착
        if (agent.hasPath && (agent.remainingDistance <= agent.stoppingDistance))
        {
            //멈춤 상태 설정
            agent.isStopped = true;
            agent.ResetPath();

            ani.SetFloat("Y", 0f);

            return true;
        }

        //경로 없음
        if (!agent.hasPath && Vector3.Distance(agent.nextPosition, pos) <= agent.stoppingDistance + 0.05f)
        {
            agent.isStopped = true;

            ani.SetFloat("Y", 0f);

            return true;
        }

        return false;
    }

    //타겟을 바라보도록 회전
    bool TargetRotation(Vector3 pos)
    {
        //설정된 회전값과 받아온 회전값이 다르다면
        if (targetDir != (pos - transform.position))
        {
            //받아온 회전값으로 설정
            targetDir = pos - transform.position;
            targetRotation = Quaternion.LookRotation(targetDir);
            //이동 애니메이션 설정
            ani.SetFloat("Y", 1f);
            isRotation = true;
        }

        //만약 회전하는 중이라면
        if(isRotation)
        {
            //오브젝트의 회전값 변경
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 180f * Time.deltaTime);

            //각도 값 계산
            angle = Quaternion.Angle(transform.rotation, targetRotation);
        }

        //만약 각도가 1도 이하라면
        if (angle < 1f)
        {
            //이동 애니메이션 멈춤
            ani.SetFloat("Y", 0f);
            isRotation = false;
            return false;
        }
        return true;
    }

    //소음을 들었을 때 실행
    public void HeardNoise(Vector3 heardSoundPos, noiseType type)
    {
        if(!detectionZone.isTargetDetected)
        {
            switch (type)
            {
                case noiseType.run:
                    break;
                case noiseType.fire:
                    break;
            }

            agent.isStopped = true;
            startState = true;
            //소리를 들었을 때 적 유형에 따라 미션 변경

            // switch(적 유형)
            mission = EnemyMission.search;
            state = EnemyState.watch;
        }

        targetPos = heardSoundPos;
    }

    //피격 시스템
    public void TakeDamage(DamageInfo damageInfo)
    {
        float totalDamage = damageInfo.damage - (damageInfo.damage * (reduce * 0.01f));
        currentHealth -= totalDamage;

        //전투 중이 아닐 때 피격 시
        if (!(mission == EnemyMission.normalBattle))
        {
            //엄폐 위치를 점유 중일 때 피격 시 점유를 해제
            if (coverPoint != null)
            {
                coverPoint.ReleaseOccupied();
                coverPoint = null;
            }

            if (detectionZone.isTargetInDetectZone)
            {
                mission = EnemyMission.search;
                state = EnemyState.watch;

                targetPos = detectionZone.targetTransform.position;

                startState = true;
            }
            else
            {
                //적이 감지되지 않았다면 공격을 막아줄 엄폐물로 이동
                coverPoint = enemyCoverAI.FindCover(
                    detectRadius,
                    damageInfo.attackerPosition);

                if (coverPoint != null)
                {
                    targetPos = coverPoint.CoverPosition;

                    startState = true;

                    ani.SetBool("Aiming", false);

                    mission = EnemyMission.normalBattle;
                    state = EnemyState.tracking;
                }
                else
                {
                    //근처에 엄폐물이 없다면
                }
            }
        }
        else
        {
            if (state == EnemyState.inCover)
            {
                Vector2 randomCircle = Random.insideUnitCircle * 1f;

                Vector3 nearTargetPos = damageInfo.attackerPosition + 
                    new Vector3(randomCircle.x, 0f, randomCircle.y);

                targetPos = nearTargetPos;

                startState = true;

                ani.SetBool("Aiming", false);

                mission = EnemyMission.normalBattle;
                state = EnemyState.tracking;
            }
        }

        if (currentHealth <= 0f)
        {
            //사망
            currentHealth = 0f;
            if (coverPoint != null)
            {
                coverPoint.ReleaseOccupied();
                coverPoint = null;
            }
            state = EnemyState.dead;
        }
    }
}
