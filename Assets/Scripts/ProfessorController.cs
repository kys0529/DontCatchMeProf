using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProfessorController : MonoBehaviour
{
    Animator anim;
    SpriteRenderer renderer;
    RaycastHit2D hit;

    int randomValue;
    float randomTime;

    bool isCoroutine = false; // 코루틴이 실행중인지의 여부
    bool isLeftMove = true; // 현재 왼쪽으로 움직이고 있는지의 여부

    void Awake()
    {
        anim = transform.GetComponent<Animator>();
        renderer = transform.GetComponent<SpriteRenderer>();
    }

    void Update() // 주기가 일정하지 않아 주로 단순한 타이머, 키 입력을 받을때 사용
    {
        if (GameManager.Instance.IsGameOver == true)
        {
            anim.Play("Professor_GameOver");
        }

        if (GameManager.Instance.IsTimeOver == true)
        {
            anim.Play("Professor_TimeOver");
        }

        if (GameManager.Instance.IsPlaying == true && isCoroutine == false) 
        {
            renderer.flipX = false;
            randomValue = Random.Range(0, 3);
            randomTime = Random.Range(2.0f, 6.0f);
            switch (randomValue) {
                case 0: // Teach
                    isCoroutine = true;
                    StartCoroutine(StartAnim("Professor_Teach", randomTime));
                    break;
                case 1: // Write
                    isCoroutine = true;
                    StartCoroutine(StartAnim("Professor_Write", randomTime));
                    break;
                case 2: // Walk
                    isCoroutine = true;
                    StartCoroutine(StartAnim("Professor_Walk", randomTime));
                    break;
           }
        }
    }

    void FixedUpdate() // Fixed Timestep에 설정된 값에 따라 일정한 간격으로 호출되어 주로 물리 충돌 검사시 사용
    {
        if (isLeftMove)
        {
            hit = Physics2D.Raycast(transform.position, Vector3.left, 1.0f, LayerMask.GetMask("Border"));
            Debug.DrawRay(transform.position, Vector3.left, Color.red);
        }  
        else
        {
            hit = Physics2D.Raycast(transform.position, Vector3.right, 1.0f, LayerMask.GetMask("Border"));
            Debug.DrawRay(transform.position, Vector3.right, Color.red);
        }

        if (hit.collider)
        {
            if (isLeftMove)
                isLeftMove = false;
            else
                isLeftMove = true;
        }
    }

    IEnumerator StartAnim(string AnimName, float randomTime) {
        if (AnimName == "Professor_Write") 
        {
            GameManager.Instance.IsWrite = true;
            anim.Play(AnimName);
            yield return new WaitForSeconds(randomTime);

            // 끝낸 과제 양에 맞춰 교수가 뒤 도는 시간 변경 (끝낸 과제의 양이 많을수록 더 빨리 돌아봄)
            anim.Play("Professor_Turn");
            if (GameManager.Instance.DoneCount < 3)
                yield return new WaitForSeconds(0.5f);
            else if (GameManager.Instance.DoneCount < 5)
                yield return new WaitForSeconds(0.4f);
            else
                yield return new WaitForSeconds(0.3f);

            GameManager.Instance.IsWrite = false;
            isCoroutine = false;
        }
        else
        {
            anim.Play(AnimName);
            yield return new WaitForSeconds(randomTime);
            isCoroutine = false;
        }
    }

    void Move()
    {
        if (isLeftMove == false)
            renderer.flipX = true;
        else
            renderer.flipX = false;

        if (isLeftMove)
        {
            transform.position += new Vector3(-0.2f, 0f, 0f);
        }     
        else
        {
            transform.position += new Vector3(0.2f, 0f, 0f);
        }   
    }
}