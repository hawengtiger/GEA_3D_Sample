using UnityEngine;

public class Fighter : MonoBehaviour
{
    public string name = "";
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
        int damage = attack;

        if (attack > target.defense)
        {
            damage = damage - target.defense;
        }
        else
        {
            damage = 1;
        }

        return damage;
    }

    public void TakeDamage(int damage)
    {
        hp = Mathf.Max(0, hp - damage);
    }

    public bool IsDead()
    {
        if (hp <= 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

