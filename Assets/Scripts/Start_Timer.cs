using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Start_Timer : MonoBehaviour
{
    public GameObject barrirer;
    private void Awake()
    {
        Time.timeScale = 1f;
        barrirer.SetActive(true);
    }

    public GameObject myObject;


    void Start()
    {
        myObject.SetActive(false);
        StartCoroutine(EnableAfterTime());
    }

    IEnumerator EnableAfterTime()
    {
        yield return new WaitForSecondsRealtime(5f);

        myObject.SetActive(true);
        barrirer?.SetActive(false);
    }
}
