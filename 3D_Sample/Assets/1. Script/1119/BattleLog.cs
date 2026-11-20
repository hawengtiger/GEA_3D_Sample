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
        int attackCount = 0;

        foreach (int damage in damages)
        {
            //총 데미지 라인
            totalDMG += damage;

            //치명타 목록 라인
            if (damage >= criticalLine)
            {
                criticlas.Add(damage);
            }

            // 최고 데미지 카운트 라인
            attackCount++;

            if (maxDMG < damage)
            {
                maxDMG = damage;
                maxDMGindex = attackCount;
            }

            // 연속 치명타 라인 
            if (damage >= criticalLine)
            {
                curruntCriticalCombo++;
            }
            else
            {
                curruntCriticalCombo = 0;
            }

            if (totalCriticalCombo < curruntCriticalCombo)
            {
                totalCriticalCombo = curruntCriticalCombo;
            }

        }

        if (criticlas.Count > 0)
        {
            for (int i = 0 ; i < criticlas.Count ; i++)
            {
                if (i != 0)
                    criticalSTR += ", ";

                criticalSTR += criticlas[i];
            }
        }
        else
        {
            criticalSTR += "없음";
        }
        


        Debug.Log($"총 데미지 {totalDMG}");
        Debug.Log($"치명타 {criticlas.Count} 회");
        Debug.Log($"{criticalSTR}");
        Debug.Log($"{(maxDMG > 0 ? $"최고 데미지 {maxDMG} ({maxDMGindex}번째 공격)" : $"최고 데미지 {maxDMG} (기록없음)")}");
        Debug.Log($"최대 연속 치명타 {totalCriticalCombo} 회");
    }
}
