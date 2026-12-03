using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속 실습")]
    public void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        stone.Use();

        Potion potion = new Potion();

        potion.name = "빨간 물약";
        potion.heal = 30;
        potion.Use();
    }
}
