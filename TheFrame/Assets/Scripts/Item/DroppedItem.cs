using UnityEngine;

public class DroppedItem : MonoBehaviour
{
    //아이템 정보
    public ItemInstance itemInstance;

    //드랍 아이템 생성 시 실행
    public void Initialize(ItemInstance itemInstance)
    {
        this.itemInstance = itemInstance;
    }
}
