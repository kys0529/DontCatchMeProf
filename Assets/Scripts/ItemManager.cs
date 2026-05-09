using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public GameObject RandomBox;

    public int randomValue;
    public float randomX;
    public float randomY;
    public float randomTime;

    public bool isShow = false;
    public bool isRandomSet = false;

    void Update()
    {
        if (GameManager.Instance.IsPlaying == true && isShow == false)
        {
            if (isRandomSet == false)
            {
                isRandomSet = true;
                StartCoroutine("RandomSet"); 
            }
                
            if (randomValue < 5)
            {
                isShow = true;
                StartCoroutine("ShowHideObject", randomTime); 
            }
        }
    }

    IEnumerator RandomSet()
    {
        randomValue = Random.Range(1, 51);
        randomX = Random.Range(-800.0f, 800.0f);
        randomY = Random.Range(10.0f, 460.0f);
        randomTime = Random.Range(1.0f, 1.5f);
        yield return new WaitForSeconds(1.0f);
        isRandomSet = false;
    }

    IEnumerator ShowHideObject(float randomTime)
    {
        RandomBox.GetComponent<RectTransform>().anchoredPosition = new Vector3(randomX, randomY, 0);
        RandomBox.SetActive(true);
        yield return new WaitForSeconds(randomTime);
        RandomBox.SetActive(false);
        isShow = false;
    }
}