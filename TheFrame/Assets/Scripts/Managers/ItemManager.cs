using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public List<Weapon> weapons;
    public List<Armor> armors;
    public List<Attachment> attachments;

    //랜덤 아이템 생성
    public ItemInstance RandomItemGeneration()
    {
        int rand = Random.Range(0, 3);

        ItemInstance item = new ItemInstance();

        switch (rand)
        {
            case 0:             //무기
                rand = Random.Range(0, weapons.Count);

                WeaponInstance weapon = new WeaponInstance(weapons[rand]);

                weapon.Init();

                item = weapon;
                break;
            case 1:             //방어구
                rand = Random.Range(0, armors.Count);

                ArmorInstance armor = new ArmorInstance(armors[rand]);

                armor.Init();

                item = armor;
                break;
            case 2:             //부착물
                rand = Random.Range(0, attachments.Count);

                AttachmentInstance attachment = new AttachmentInstance(attachments[rand]);

                attachment.Init();
                item = attachment;
                break;
        }

        return item;
    }
}
