using UnityEngine;

public class RewardCalc : MonoBehaviour
{
    public int playSeconds = 3725;
    public int totalgold = 1234;
    public int members = 4;
    public int kills = 7;
    public int expPerKill = 35;
    public int totalDamage = 250;
    public int hits = 20;


    public float expRate = 1.5f;


    [ContextMenu("정산")]
    void Settle()
    {
        int hour = playSeconds / 3600;

        int min = playSeconds / 60;
        min = min % 60;

        int tenmin = min / 10;
        int onemin = min % 10;

        int sen = playSeconds % 60;

        int tensen = sen / 10;
        int onesen = sen % 10;

        Debug.Log($"플레이 시간 : {hour} : {tenmin}{onemin} : {tensen}{onesen}");

        int gold = totalgold / members;
        int narmergegold = totalgold % members;

        Debug.Log("1인당 " + gold + "G, 리더 보너스" + narmergegold + "G");

        int exp = kills * expPerKill;
        int expRating = (int)(exp * expRate);

        Debug.Log("경험치 " + expRating + " (기본 " + exp + ")");

        int currentlevel = 1;

        int explv = (expRating / 100);
        int expNarmerge = 100 - (expRating % 100);

        int level = currentlevel + explv;

        Debug.Log("Lv " + level + ", 다음 레벨까지 " + expNarmerge);

        float damage = (float)totalDamage / hits;

        Debug.Log("평균 데미지 " + damage);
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
