using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    private float timer = 0f;
    private int count = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer -= interval;
            count++;
            Debug.Log($"스폰{count}");
        }
    }
}
