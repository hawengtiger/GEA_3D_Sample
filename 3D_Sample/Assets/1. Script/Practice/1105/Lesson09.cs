using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lesson09 : MonoBehaviour
{

    #region 변수부

    public int gold = 100;
    int potion = 3;

    public int attack = 10;
    int killCount = 0;

    #endregion


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(attack);
    }

    // Update is called once per frame
    void Update()
    {

    }

    [ContextMenu("오버플로")]
    void Overflow()
    {
        int gold = int.MaxValue;
        Debug.Log(gold);
        gold = ++gold;
        Debug.Log(gold);
        byte red = 255;
        red++;
        Debug.Log(red);


        Debug.Log("합:" + 1 + 2);
        Debug.Log("합:" + (1 + 2));
        Debug.Log(1+2+"점");
        Debug.Log("HP"+7/2);
    }




    #region 이제 필요없는 더미 코드

    [ContextMenu("처치")]
    void CountKill()
    {
        int defense = 3;
        killCount = killCount + 1;
        Debug.Log(attack - defense);
        Debug.Log(killCount);
    }

    [ContextMenu("골드 보기")]
    void ShowGold()
    {
        Debug.Log(gold);
    }

    [ContextMenu("Hello")]
    void Hello()
    {
        Debug.Log("Hello");
    }

    [ContextMenu("테스트 1")]
    void Test1()
    {
        int hp = 10;
        Debug.Log(hp);
    }

    [ContextMenu("테스트 2")]
    void Test2()
    {
        int hp = 7;
        Debug.Log(hp);
    }

    [ContextMenu("예측 1")]
    void Predict1()
    {
        int hp = 10;
        hp = hp - 3;
        Debug.Log(hp);
        hp = 20;
        Debug.Log(hp);
        int maxHp = hp;
        hp = 5;
        Debug.Log(maxHp);
    }
    void Hit()
    {
        killCount = killCount + 1;
    }

    #endregion

}
