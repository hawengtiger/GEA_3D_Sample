using UnityEngine;

public class Practice1126 : MonoBehaviour
{
    /// <summary>
    /// 데미지 계산식
    /// </summary>
    /// <param name="attack"> 공격력 (기본값 1) </param>
    /// <param name="defense">방어력 </param>
    /// <returns></returns>
    int GetDamage(int attack, int defense)
    {
        int damage = attack - defense;

        if (damage < 1) // 공격력 기본값 1고정
        {
            return 1;
        }

        return damage;
    }

    [ContextMenu("Damage 계산")]
    void UseFunction()
    {
        int a = GetDamage(12,5);
        int b = GetDamage(16,7);
        int c = GetDamage(21,9);
        Debug.Log($"{a} {b} {c}");
    }

    [ContextMenu("객체")]
    void MakeObjects()
    {
        Monster slime = new Monster("슬라임", 30, 5);

        Monster goblin = new Monster("고블린", 50, 8);

        slime.hp -= 10;

        Debug.Log($"{slime.name} {slime.hp}");
        Debug.Log($"{goblin.name} {goblin.hp} {goblin.attack}");
    }

    [ContextMenu("메서드")]
    void UseMethods()
    {
        Monster slime = new Monster("슬라임", 30, 5);
        
        Monster goblin = new Monster("고블린", 50, 8);
        goblin.hp = 50;

        slime.TakeDamage(45);
        goblin.TakeDamage(45);

        Debug.Log($"{slime.hp} {slime.IsDead()}");
        Debug.Log($"{goblin.hp} {goblin.IsDead()}");
    }
}
