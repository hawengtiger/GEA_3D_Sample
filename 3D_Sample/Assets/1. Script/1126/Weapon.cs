using Unity.VisualScripting;
using UnityEngine;

public class Weapon
{
    public string name;
    public int durability;

    public Weapon(string _name, int _durability)
    {
        this.name = _name;
        this.durability = _durability;
    }

    public bool Use()
    {
        if (durability <= 0)
        {
            return false;
        }
        else
        {
            durability--;
            return true;
        }
    }
}
