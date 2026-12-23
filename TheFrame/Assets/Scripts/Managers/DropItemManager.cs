using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DropItemManager : MonoBehaviour
{
    //떨어뜨릴 아이템
    public GameObject DropItemPrefab;

    //모든 아이템 종류
    public ItemManager itemManager;

    //아이템 생성
    public void CreateDropItem(Vector3 dropPos)
    {
        GameObject dropItemObj = Instantiate(DropItemPrefab, dropPos, Quaternion.identity);
        DroppedItem dropItem = dropItemObj.GetComponent<DroppedItem>();

        ItemInstance itemInstance = itemManager.RandomItemGeneration();

        dropItem.Initialize(itemInstance);
    }

    //아이템 생성 키 액션
    public void OnGenerateItem(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            CreateDropItem(transform.position);
        }
    }
}
