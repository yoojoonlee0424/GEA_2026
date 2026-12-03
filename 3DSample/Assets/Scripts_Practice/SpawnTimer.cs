using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float count = 0;
    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;

        if(timer >= interval)
        {
            count++;
            Debug.Log("스폰 " + count);
            timer = 0;
        }
    }
}
