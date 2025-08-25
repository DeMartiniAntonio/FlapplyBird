using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text start;
    [SerializeField] private TMP_Text scoreText;
    public static bool gameStarted = false;
    public static bool canInput = true;
    [SerializeField] private GameObject player;

    [SerializeField] private GameObject[] wallsObjects;
    private float nextWallTime = 3f;
    private int wallsIndex = 0;
    public static float score = 0;
    private float wallSpawnInterval = 3f;
    private float vel;
    private float interval;


    void Start()
    {
        Time.timeScale = 0f;
        start.text = "Press Space to Start";

    }
    
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && gameStarted == false && canInput==true)
        {
            Time.timeScale = 1f;
            start.gameObject.SetActive(false);
            gameStarted = true;
            scoreText.gameObject.SetActive(true);
            score = 0;
            player.SetActive(true);
            player.transform.position = new Vector3(-0f, 0f, -1f);
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            playerRb.useGravity = true;

        }
        if (Time.time >= nextWallTime && gameStarted == true && canInput == true)
        {
            SpawnWalls();
        }
        if(scoreText.gameObject.active == true)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
   private void SpawnWalls()
    {
        wallsObjects[wallsIndex].SetActive(true);
        wallsObjects[wallsIndex].transform.position = new Vector3(player.transform.position.x + 10f, Random.Range(-2.5f,2.5f), -1f);
        Rigidbody wall1Rb = wallsObjects[wallsIndex].GetComponent<Rigidbody>();
        
        vel= -2f - (score / 100);
        if (vel < -7f)
        {
            vel = -7f;
        }
        wall1Rb.linearVelocity = new Vector3(vel, 0, 0);
        Debug.Log(wall1Rb.linearVelocity);
        interval = score / 100;
        if(interval >= wallSpawnInterval)
        {
            interval = 2f;
        }
        nextWallTime = Time.time + wallSpawnInterval - interval;
        Debug.Log(nextWallTime);

        if (nextWallTime < 1f)
        {
            nextWallTime = 1f;
        }
        wallsIndex++;
        if (wallsIndex >= wallsObjects.Length)
        {
            wallsIndex = 0;
        }
    }
}
