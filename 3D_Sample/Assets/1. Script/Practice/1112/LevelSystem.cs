using UnityEngine;

public class LevelSystem : MonoBehaviour
{
    public int expPerKill = 35000;      // 몬스터 한 마리의 경험치
    public int totalkillCount = 3;       // 잡은 마릿수

    [ContextMenu("레벨 계산")]
    void CalculateLevel()
    {
        int level = 1;
        int exp = 0;

        for (int i = 1; i <= totalkillCount; i++)
        {
            exp = exp + expPerKill;
            while (exp >= LevelExp(level))
            {
                exp -= LevelExp(level);
                level++;
                Debug.Log($"레벨업! Lv {level} ({i} 마리째)");
            }
        }
        Debug.Log($"최종 Lv {level} (경험치 {exp} / {LevelExp(level)})");
    }

    int LevelExp( int level )
    {
        return level * 10000;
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
