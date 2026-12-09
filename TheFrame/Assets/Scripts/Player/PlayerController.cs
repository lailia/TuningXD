using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;


//플레이어 오브젝트 관리, 입력 감지
public class PlayerController : MonoBehaviour
{
    //public JoyStick joystick;
    //public Buttons shootButton;
    //public Buttons aimButton;

    //플레이어 클래스
    public Player player;

    public List<Vector3> targetPoint = new List<Vector3>();

    //이동 입력
    public void OnMove(InputAction.CallbackContext context)
    {
        player.SetMoveDir(context.ReadValue<Vector2>());
    }

    //달리기 입력
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            player.SetRunning(true);
        }
        else if (context.canceled)
        {
            player.SetRunning(false);
        }
    }

    //공격 입력
    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            player.SetAttacking(true);
        }
        else
        {
            player.SetAttacking(false);
        }
    }

    //조준 입력
    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            player.SetAiming(true);
        }
        else
        {
            player.SetAiming(false);
        }
    }

    //재장전 입력
    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            player.Reload();
        }
    }

    //텔레포트
    public void OnTeleport(InputAction.CallbackContext context)
    {
        KeyControl keyControl = context.control as KeyControl;

        Debug.Log("텔레포트");
        switch(keyControl.keyCode)
        {
            case Key.Digit1:
                transform.position = targetPoint[1];
                break;
            case Key.Digit2:
                transform.position = targetPoint[2];
                break;
            case Key.Digit3:
                transform.position = targetPoint[3];
                break;
            case Key.Digit4:
                transform.position = targetPoint[4];
                break;
            case Key.Digit5:
                transform.position = targetPoint[0];
                break;
        }
    }
}
