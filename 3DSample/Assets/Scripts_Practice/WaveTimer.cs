using System.Collections;
using UnityEngine;

public class WaveTimer : MonoBehaviour
{
    public float waveTime = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(RunWave());
    }

    IEnumerator RunWave()
    {
        for(int i = 1; i <= 3; i++)
        {
            Debug.Log("웨이브 " + i + " 시작");
            yield return new WaitForSeconds(waveTime);
        }
        Debug.Log("모든 웨이브 끝");
    }

    
}
