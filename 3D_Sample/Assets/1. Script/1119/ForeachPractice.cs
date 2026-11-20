using UnityEngine;

public class ForeachPractice : MonoBehaviour
{
    public int[] monsterHps = { 0, 35, 0, 80, 12 };

    [ContextMenu("Foreach 실습")]
    void CountAlive()
    {
        int count = 0;
        int sum = 0;

        foreach (int monsterlive in monsterHps)
        {
            if (monsterlive > 0)
            {
                count++;
                sum += monsterlive;
            }
        }

        Debug.Log($"살아 있는 몬스터 {count}");
        Debug.Log($"남은 체력의 합 {sum}");
    }

}
