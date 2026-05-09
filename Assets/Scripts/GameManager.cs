using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GameManager : MonoBehaviour
{
    static GameManager _instance;
    public static GameManager Instance { get { Init(); return _instance; }}

    public bool IsPlaying = false; // 게임 시작 여부
    public bool IsGameOver = false; // 게임 오버 여부
    public bool IsTimeOver = false; // 타임 오버 여부
    public bool IsDoTask = false; // Player가 과제중인지의 여부
    public bool IsWrite = false; // Professor가 필기중인지의 여부
    public int DoneCount = 0; // 끝낸 과제 양

    void Start()
    {
        Init();
    }

    void Update()
    {   
        if (IsWrite == false && IsDoTask == true && IsGameOver == false)
        {
            IsGameOver = true;
            IsPlaying = false;
        }
    }

    static void Init()
    {
        if (_instance == null)
        {
            GameObject obj = GameObject.Find("GameManager");
            if (obj == null)
            {
                obj = new GameObject { name = "GameManager" };
                obj.AddComponent<GameManager>();
            }

            DontDestroyOnLoad(obj);
            _instance = obj.GetComponent<GameManager>();
        }
    }
}