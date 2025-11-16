// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class Moving_Platform : MonoBehaviour
// {
//     [SerializeField] private GameObject[] waypoints;
//     private int currentWaypointIndex = 0;

//     [SerializeField] private float speed = 2f;

//     private void Update()
//     {
//         if (Vector2.Distance(waypoints[currentWaypointIndex].transform.position, transform.position) < .1f)
//         {
//             currentWaypointIndex++;
//             if (currentWaypointIndex >= waypoints.Length)
//             {
//                 currentWaypointIndex = 0;
//             }
//         }
//         transform.position = Vector2.MoveTowards(transform.position, waypoints[currentWaypointIndex].transform.position, Time.deltaTime * speed);
//     }
// }

using UnityEngine;
using System.Collections;

public class SmoothMovingPlatform : MonoBehaviour
{
    [Header("移动设置")]
    public Transform pointA;        // 起点
    public Transform pointB;        // 终点
    public float maxSpeed = 2f;     // 最大移动速度
    public float startDelay = 0.5f; // 抖动后延迟开始移动
    public float deceleration = 2f; // 离开后减速率（越大停得越快）

    [Header("震动设置")]
    public float shakeDuration = 0.5f; // 抖动持续时间
    public float shakeStrength = 0.1f; // 抖动强度

    private bool shouldMove = false;
    private bool movingToB = true;
    private bool isShaking = false;
    private bool playerOnBoard = false;
    private float currentSpeed = 0f;
    private Vector3 originalPos;

    void Start()
    {
        originalPos = transform.position;
    }

    void Update()
    {
        // 抖动中或没有速度时不移动
        if (isShaking) return;

        if (shouldMove)
        {
            // 平滑加速到目标速度
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, Time.deltaTime * deceleration);
        }
        else
        {
            // 平滑减速到 0
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, Time.deltaTime * deceleration);
        }

        if (currentSpeed > 0.01f)
        {
            // 平台移动逻辑
            if (movingToB)
            {
                transform.position = Vector2.MoveTowards(transform.position, pointB.position, currentSpeed * Time.deltaTime);
                if (Vector2.Distance(transform.position, pointB.position) < 0.05f)
                    movingToB = false;
            }
            else
            {
                transform.position = Vector2.MoveTowards(transform.position, pointA.position, currentSpeed * Time.deltaTime);
                if (Vector2.Distance(transform.position, pointA.position) < 0.05f)
                    movingToB = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerOnBoard = true;
            // collision.transform.SetParent(transform);

            if (!shouldMove && !isShaking)
                StartCoroutine(ShakeThenMove());
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerOnBoard = false;
            // collision.transform.SetParent(null);
            StopMovingSmoothly(); // 👈 离开后触发减速逻辑
        }
    }

    IEnumerator ShakeThenMove()
    {
        isShaking = true;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float offsetX = Random.Range(-1f, 1f) * shakeStrength;
            float offsetY = Random.Range(-1f, 1f) * shakeStrength;
            transform.position = startPos + new Vector3(offsetX, offsetY, 0f);
            yield return null;
        }

        transform.position = startPos;
        yield return new WaitForSeconds(startDelay);

        isShaking = false;
        shouldMove = true;
    }

    void StopMovingSmoothly()
    {
        shouldMove = false;
        // 不立即停下，而是交给 Update() 的减速逻辑自然变慢
    }
}
