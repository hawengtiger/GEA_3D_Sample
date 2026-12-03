using UnityEngine;

public class ArrayPractice : MonoBehaviour
{
    public int[] gold = { 300, 1200, 50, 800 };

    [ContextMenu("배열 실습")]
    void ShowGolds()
    {
        int sum = 0;

        for (int i = 0; i < gold.Length; i++)
        {
            sum += gold[i];
            Debug.Log($"{i}번 : {gold[i]}");
        }

        Debug.Log($"합계 : {sum}");
    }
}
