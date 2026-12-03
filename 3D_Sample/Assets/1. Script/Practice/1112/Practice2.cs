using UnityEngine;

public class Practice2 : MonoBehaviour
{
    public int attack;
    public int defense;
    public bool isCritical;
    public bool targetIsBoss;

    [ContextMenu("데미지")]
    void DamagePractice()
    {
        int dmg = attack - defense < 1 ? 1 : attack;
        //  dmg = Mathf.Max(dmg, 1);        (최대값, 최소값)

        if (isCritical)
        {
           dmg = dmg * 2;
        }
        if (targetIsBoss)
        {
            dmg = dmg / 2;
        }
        Debug.Log(dmg);
    }

    [ContextMenu("별")]
    void Star()
    {
        int height = 3;
        string star="";

        for (int i = 1; i <= height; i++)
        {
            for (int j = 0; j < i; j++)
            {
                star += "*";
            }

            star += "\n";
        }

        Debug.Log(star);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
