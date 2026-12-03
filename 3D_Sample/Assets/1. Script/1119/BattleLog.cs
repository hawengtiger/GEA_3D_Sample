using System.Collections.Generic;
using UnityEngine;

public class BattleLog : MonoBehaviour
{
    public int[] damages = { 1200, 3500, 800, 12000, 3500, 950 };
    public int criticalLine = 3000;

    [ContextMenu("전투 기록")]
    void ShowBattleLog()
    {
        List<int> criticlas = new List<int>(); 


        int totalDMG = 0;
        int maxDMG = 0;
        int maxDMGindex = 0;
        string criticalSTR = "치명타 목록 : ";
        int curruntCriticalCombo = 0;
        int totalCriticalCombo = 0;

        foreach (int damage in damages)
        {
            totalDMG += damage;

            if (damage >= criticalLine)
            {
                criticlas.Add(damage);
            }

            if (maxDMG < damage)
            {
                maxDMGindex++;
                maxDMG = damage;
            }

            if (totalCriticalCombo < curruntCriticalCombo)
            {
                totalCriticalCombo++;
            }

            if (damage > criticalLine)
            {
                curruntCriticalCombo++;
            }
            else
            {
                curruntCriticalCombo = 0;
            }

        }

        for (int i = 0; i < criticlas.Count; i++)
        {
            if (i != 0)
                criticalSTR += ", ";

            criticalSTR += criticlas[i];
        }

        Debug.Log($"총 데미지 {totalDMG}");
        Debug.Log($"치명타 {criticlas.Count} 회");
        Debug.Log($"{criticalSTR}");
        Debug.Log($"최고 데미지 {maxDMG} ({maxDMGindex} 번째 공격)");
        Debug.Log($"최대 연속 치명타 {totalCriticalCombo} 회");
    }
}
