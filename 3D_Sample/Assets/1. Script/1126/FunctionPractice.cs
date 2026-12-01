using UnityEngine;

public class FunctionPractice : MonoBehaviour
{

    [ContextMenu("함수 실습")]
    void ShowGrades()
    {
        Debug.Log(GetGrade(95));
        Debug.Log(GetGrade(70));
        Debug.Log(GetGrade(10));
    }

    string GetGrade(int score)
    {
        if (score >= 90)
        {
            return $"{score} 점 : A";
        }
        else if (score >= 70)
        {
            return $"{score} 점 : B";
        }
        else
        {
            return $"{score} 점 : C";
        }
    }


}
