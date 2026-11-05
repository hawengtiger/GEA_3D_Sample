using UnityEngine;

public class StatPractice : MonoBehaviour
{
    public string playerName;
    public int level;
    public float attack;
    public bool isBoss;



    [ContextMenu("스탯")]
    void ShowStat()
    {
        Debug.Log(playerName);
        Debug.Log(level);
        Debug.Log(attack);
        Debug.Log(isBoss);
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
