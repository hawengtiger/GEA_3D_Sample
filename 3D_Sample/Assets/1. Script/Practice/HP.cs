using UnityEngine;

public class HP : MonoBehaviour
{
    public int currentHp;
    public int maxHp;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    [ContextMenu("퍼센트 계산")]
    void HpCounter()
    {
        // int hp = currentHp * 100 / maxHp;

        int hp = (int)((float) currentHp / maxHp * 100); 

        Debug.Log("HP " + hp +"%");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
