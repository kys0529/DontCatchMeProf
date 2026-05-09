using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

public class FirebaseDB : MonoBehaviour
{
    DatabaseReference dbReference;

    public InputField ID_Field;
    public InputField PWD_Field;

    public GameObject Unbe_ID;
    public GameObject Unbe_PWD;

    bool IsCorrectID = false;
    bool IsCorrectPWD = false;

    public Text FirstPlace;
    public Text SecondPlace;
    public Text ThirdPlace;

    int Count = 0;
    int TotalCount = 0;

    void Start()
    {
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        LoadScore();
    }

    void LoadScore()
    {
        dbReference.Child("GuideBook").Child("DoTaskGame").OrderByChild("score").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
                Debug.Log("로드 취소");
            else if (task.IsFaulted)
                Debug.Log("로드 실패");
            else
            {
                var dataSnapshot = task.Result;

                foreach (var data in dataSnapshot.Children)
                {
                    Debug.Log(data.Child("name").Value + " : " + data.Child("score").Value);
                    TotalCount++;                  
                }

                foreach (var data in dataSnapshot.Children)
                {
                    Count++;
                    if (Count == TotalCount - 2) // 3등
                    {
                        ThirdPlace.text = "3등 : " + data.Child("name").Value + " (" + data.Child("score").Value + "점)";
                    }
                    else if (Count == TotalCount - 1) // 2등
                    {
                        SecondPlace.text = "2등 : " + data.Child("name").Value + " (" + data.Child("score").Value + "점)";
                    }
                    else if (Count == TotalCount) // 1등
                    {
                        FirstPlace.text = "1등 : " + data.Child("name").Value + " (" + data.Child("score").Value + "점)";
                    }           
                }
            }

            Debug.Log("순위 불러오기 완료!");

            Count = 1;
            TotalCount = 0;
        });
    }

    public void RegisterScore()
    {
        IsCorrectID = false;
        IsCorrectPWD = false;

        dbReference.Child("GuideBook").Child("UserAccount").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
                Debug.Log("로드 취소");
            else if (task.IsFaulted)
                Debug.Log("로드 실패");
            else
            {
                var dataSnapshot = task.Result;

                string name = "";
                foreach (var data in dataSnapshot.Children)
                {
                    if (data.Key.Equals(ID_Field.text))
                    {
                        IsCorrectID = true;
                        foreach (var child in data.Children)
                        {
                            if (child.Key == "name")
                            {
                                name = child.Value.ToString();
                            }    
                            if (child.Key == "password" && child.Value.Equals(PWD_Field.text))
                            {
                                IsCorrectPWD = true;
                            }       
                        }
                    }        
                }

                Debug.Log("아이디, 비번 검사 완료!");

                if (IsCorrectID == true && IsCorrectPWD == true)
                {
                    Unbe_ID.SetActive(false);
                    Unbe_PWD.SetActive(false);
                    dbReference.Child("GuideBook").Child("DoTaskGame").Child(ID_Field.text).Child("name").SetValueAsync(name);
                    dbReference.Child("GuideBook").Child("DoTaskGame").Child(ID_Field.text).Child("score").SetValueAsync(GameManager.Instance.DoneCount);
                    Debug.Log("성공적으로 등록 완료!");
                }
                else if (IsCorrectID == true && IsCorrectPWD == false)
                {
                    Debug.Log("비번 틀림!");
                    Unbe_ID.SetActive(false);
                    Unbe_PWD.SetActive(true);
                }
                else if (IsCorrectID == false && IsCorrectPWD == true)
                {
                    Debug.Log("아이디 틀림!");
                    Unbe_ID.SetActive(true);
                    Unbe_PWD.SetActive(false);
                }
                else if (IsCorrectID == false && IsCorrectPWD == false)
                {
                    Debug.Log("전부 다 틀림!");
                    Unbe_ID.SetActive(true);
                    Unbe_PWD.SetActive(true);
                }
            }
        }); 
    }
}