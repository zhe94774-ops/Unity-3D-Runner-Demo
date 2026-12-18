using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Level2 : MonoBehaviour
{
    [SerializeField] private int forwardSpeed = 5;
    private int currentLane = 1;
    private int laneDistance = 3;
    private int sideTranstionSpeed = 15;

    private float startX;
    private float groundY;

    [SerializeField] private float jumpForce = 12;
    [SerializeField] private float gravity = 25;
    [SerializeField] private float fallMultiplier = 1.5f; //下落乘数
    private bool isGround = true;
    private float verticalVelocity;
    public float currentBoold = 5;
    public float maxBoold = 5;
    public float damage = 1;
    private Animator anim;
    private bool isMoving = false;

    //关于摄像机
    public CinemachineVirtualCamera idle;
    public CinemachineVirtualCamera run;
    private bool isSwitchingCamera = false;
    private const float cameraBlendTime = 1.2f;
    void Start()
    {
        startX = transform.position.x;
        groundY = transform.position.y;
        BooldBar.Instance.SetMaxBoold(maxBoold);

        anim = GetComponentInChildren<Animator>();
        anim.SetBool("IsMoving",false);

        idle.Priority = 20;
        run.Priority = 10;
    }
    
    void Update()
    {
        if (currentBoold > 0 && Input.GetKeyDown(KeyCode.W) && !isSwitchingCamera)
        {
            if (!isMoving)
                StartCoroutine(SwitchToRun());   // 停 to 跑
            else
                StartCoroutine(SwitchToIdle());  // 跑 to 停
        }
        if (isMoving && currentBoold > 0)
        {
            transform.position += Vector3.forward * forwardSpeed * Time.deltaTime;
        }

        if (!isGround && isMoving)
        {
            anim.SetBool("IsMoving", true);
        }
        else if (isGround && isMoving)
        {
            anim.SetBool("IsMoving", true);
        }
        else
        {
            anim.SetBool("IsMoving",false);
        }

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentLane > 0) currentLane--;
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentLane < 2) currentLane++;
        }

        float targetX = startX + (currentLane - 1) * laneDistance;
        float newX = Mathf.Lerp(transform.position.x, targetX, sideTranstionSpeed * Time.deltaTime);

        // Y 轴  跳跃
        if (Input.GetKeyDown(KeyCode.Space) && isGround && isMoving)
        {
            verticalVelocity = jumpForce;
            isGround = false;

            anim.SetTrigger("Jump");
        }
        if (!isGround)
        {
            if (verticalVelocity > 0)
            {
                verticalVelocity -= gravity * Time.deltaTime;
            }
            else
            {
                verticalVelocity -= gravity * fallMultiplier * Time.deltaTime;
            }
        }
        float newY = transform.position.y + verticalVelocity * Time.deltaTime;

        if (newY <= groundY)
        {
            newY = groundY;
            isGround = true;
            verticalVelocity = 0;
        }

        transform.position = new Vector3(newX, newY, transform.position.z);//重新赋值！！！
    }
    IEnumerator SwitchToRun()
    {
        isSwitchingCamera = true;
        run.Priority = 20;
        idle.Priority = 10;
        yield return new WaitForSeconds(cameraBlendTime + 0.2f); 
        isMoving = true;
        isSwitchingCamera = false;
    }

    IEnumerator SwitchToIdle()
    {
        isSwitchingCamera = true;
        isMoving = false;              
        run.Priority = 10;
        idle.Priority = 20;
        yield return new WaitForSeconds(cameraBlendTime + 0.2f);
        isSwitchingCamera = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Obstacle")
        {
            Audiomanager.instance.PlaySfx(1);
            currentBoold -= damage;
            BooldBar.Instance.SetBoold(currentBoold);  //立即更新UI画面

            if (currentBoold <= 0)
            {
                anim.SetTrigger("IsDead");
                forwardSpeed = 0;
                isMoving = false;  //停止前进

                Invoke("Meun",2f);
            }

        }
    }
    private void Meun()
    {
        ScoreManager.Instance.GameOver();

        //切回相机优先级
        run.Priority = 10;
        idle.Priority = 20;
    }
}
