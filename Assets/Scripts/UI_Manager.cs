using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    public GameObject CountDown;
    Text CountDownText;

    public GameObject GameUI;
    public Text TimeText;
    public Text CountText;
    public Slider HowDoneBar;

    public GameObject OverPanel;
    public Text OverText;
    public Text ScoreText;

    public GameObject ItemPanel;
    public Image Slot_1;
    public Image Slot_2;
    public Image Slot_3;
    public Image Slot_4;

    public int TotalMin;
    public float TotalSec;

    int HowMuchPlay = 0;
    bool IsPlay = false;
    public int RandomValue_1;
    public int RandomValue_2;
    public int RandomValue_3;
    public int RandomValue_4;

    void Awake()
    {
        TotalMin = 1;
        TotalSec = 10.0f;

        CountDownText = CountDown.GetComponent<Text>();

        StartCoroutine("StartCountDown");
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver == true)
        {
            StartCoroutine(ShowOverPanel("Game Over!"));
        }
        else if (GameManager.Instance.IsTimeOver == true)
        {
            StartCoroutine(ShowOverPanel("Time Over!"));
        }
        else
        {
            ShowScorePanel();
            ShowTimePanel();
        }
    }

    public void LeftButtonClick()
    {
        if (IsPlay == true)
        {
            Debug.Log("왼쪽 누름");
            ChangeSlot(0);
        }
    }

    public void RightButtonClick()
    {
        if (IsPlay == true)
        {
            Debug.Log("오른쪽 누름");
            ChangeSlot(1);
        }
    }

    public void UpButtonClick()
    {
        if (IsPlay == true)
        {
            Debug.Log("위쪽 누름");
            ChangeSlot(2);
        }
    }

    public void DownButtonClick()
    {
        if (IsPlay == true)
        {
            Debug.Log("아래쪽 누름");
            ChangeSlot(3);
        }
    }

    void ShowScorePanel()
    {
        if (GameManager.Instance.IsDoTask == true) {
            HowDoneBar.value += 0.1f;
            if (HowDoneBar.value == 100) {
                GameManager.Instance.DoneCount++;
                HowDoneBar.value = 0;
                TotalSec += 10.0f;
            }         
        }
        CountText.text = GameManager.Instance.DoneCount.ToString();        
    }

    void ShowTimePanel()
    {
        if (GameManager.Instance.IsPlaying == true)
        {
            TotalSec -= Time.deltaTime;
            if (TotalSec <= 0f)
            {
                if (TotalMin == 0)
                {
                    GameManager.Instance.IsTimeOver = true;
                    GameManager.Instance.IsPlaying = false;
                }       
                else
                {
                    TotalMin -= 1;
                    TotalSec = 59.0f;
                }
            }
            else if (TotalSec >= 60.0f)
            {
                TotalMin += 1;
                TotalSec = TotalSec - 60.0f;
            }
            TimeText.text = TotalMin + "분 " + TotalSec.ToString("0") + "초 남음";
        }
    }

    public void ShowItemPanel()
    {
        SetSlot(ref RandomValue_1, Slot_1);
        SetSlot(ref RandomValue_2, Slot_2);
        SetSlot(ref RandomValue_3, Slot_3);
        SetSlot(ref RandomValue_4, Slot_4);

        ItemPanel.SetActive(true);
        IsPlay = true;
    }

    void SetSlot(ref int RandomValue, Image Slot)
    {
        // 0은 왼쪽, 1은 오른쪽, 2는 위쪽, 3은 아래쪽
        RandomValue = Random.Range(0, 4);
        if (RandomValue == 0)
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Left");
        else if (RandomValue == 1)
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Right");
        else if (RandomValue == 2)
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Up");
        else
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Down");
    }

    void ChangeSlot(int InputKey)
    {
        if (HowMuchPlay == 0)
        {  
            ChangeImage(RandomValue_1, Slot_1, InputKey);
        }
        else if (HowMuchPlay == 1)
        {
            ChangeImage(RandomValue_2, Slot_2, InputKey);   
        }
        else if (HowMuchPlay == 2)
        {
            ChangeImage(RandomValue_3, Slot_3, InputKey); 
        }
        else if (HowMuchPlay == 3)
        {
            ChangeImage(RandomValue_4, Slot_4, InputKey);
        }

        if (HowMuchPlay == 4)
        {
            StartCoroutine("CloseItemPanel");
        }
    }

    void ChangeImage(int RandomValue, Image Slot, int InputKey)
    {
        if (RandomValue == InputKey)
        {
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Correct");
            HowMuchPlay++;
        }
        else
        {
            Slot.GetComponent<Image>().sprite = Resources.Load<Sprite>("SlotImage/Wrong");
            StartCoroutine("CloseItemPanel");
        }  
    }

    IEnumerator StartCountDown()
    {
        CountDownText.text = "3";
        yield return new WaitForSeconds(1.0f);
        CountDownText.text = "2";
        yield return new WaitForSeconds(1.0f);
        CountDownText.text = "1";
        yield return new WaitForSeconds(1.0f);
        CountDownText.text = "Start!";
        yield return new WaitForSeconds(0.5f);
        GameUI.SetActive(true);
        CountDown.SetActive(false);
        GameManager.Instance.IsPlaying = true;
    }
    
    IEnumerator ShowOverPanel(string text)
    {
        yield return new WaitForSeconds(1.0f);
        ScoreText.text = "점수 : " + GameManager.Instance.DoneCount.ToString() + " 점";
        OverText.text = text;
        GameUI.SetActive(false);
        OverPanel.SetActive(true);
    }

    IEnumerator CloseItemPanel()
    {
        yield return new WaitForSeconds(1.0f);
        ItemPanel.SetActive(false);
        IsPlay = false;
        if (HowMuchPlay == 4)
        {
            TotalSec += 5.0f;
        }
        else
        {
            TotalSec -= 5.0f;
        }
        HowMuchPlay = 0;
    }
}