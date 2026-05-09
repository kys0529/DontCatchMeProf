using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Animator anim;

    void Awake()
    {
        anim = transform.GetComponent<Animator>();
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver == true)
        {
            anim.Play("Player_GameOver");
        }

        if (GameManager.Instance.IsTimeOver == true)
        {
            anim.Play("Player_TimeOver");
        }
    }

    public void DoTaskButtonClick()
    {
        if (GameManager.Instance.IsPlaying == true) {
            if (GameManager.Instance.IsDoTask)
            {
                GameManager.Instance.IsDoTask = false;
                anim.Play("Player_Idle");
            }
            else
            {
                GameManager.Instance.IsDoTask = true;
                anim.Play("Player_Busy");
            }
        }
    }
}