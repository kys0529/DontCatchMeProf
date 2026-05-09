using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Title_Manager : MonoBehaviour
{
    public GameObject RankingPanel;
    public GameObject OptionPanel;

    public void ShowRankingPanel()
    {
        RankingPanel.SetActive(true);
    }

    public void CloseRankingPanel()
    {
        RankingPanel.SetActive(false);
    }

    public void ShowOptionPanel()
    {
        OptionPanel.SetActive(true);
    }

    public void CloseOptionPanel()
    {
        OptionPanel.SetActive(false);
    }
}