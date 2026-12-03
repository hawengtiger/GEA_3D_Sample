using UnityEngine;

public class Fighter : MonoBehaviour
{
    public string name;
    public int hp;
    public int attack;
    public int defense;

    public Fighter(string _name, int _hp, int _attack, int _defense)
    {
        this.name = _name;
        this.hp = _hp;
        this.attack = _attack;
        this.defense = _defense;
    }
    public int GetDamageTo(Fighter target)
    {
        return 0;   // 2. 지우고 작성
    }

    public void TakeDamage(int damage)
    {
        // 3. 작성
    }

    public bool IsDead()
    {
        return false;   // 4. 지우고 작성
    }
}

