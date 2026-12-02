using System.Collections.Generic;
using UnityEngine;

public class DropItemManager : MonoBehaviour
{
    //떨어뜨릴 아이템
    public GameObject DropItemPrefab;

    //모든 아이템 종류
    public List<ItemInstance> items = new List<ItemInstance>();

    //아이템 생성
    public void CreateDropItem(Vector3 dropPos)
    {
        GameObject dropItemObj = Instantiate(DropItemPrefab, dropPos, Quaternion.identity);
        DroppedItem dropItem = dropItemObj.GetComponent<DroppedItem>();

        ItemInstance itemInstance = items[Random.Range(0, items.Count)];

        dropItem.Initialize(itemInstance);
    }
}
