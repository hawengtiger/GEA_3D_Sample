using UnityEngine;

public class ShowWeapon : MonoBehaviour
{
    [ContextMenu("클래스 실습")]
    public void Use()
    {
        Weapon sowrd = new Weapon("낡은 검", 2);

        for (int i = 0; i < 3; i++)
        {
            if (sowrd.Use())
            {
                Debug.Log($"{sowrd.name} 사용, 남은 내구도{sowrd.durability}");
            }
            else
            {
                Debug.Log($"{sowrd.name} 부서짐");
            }
        }
    }
}
