using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;

public class BirdJumping : MonoBehaviour
{

    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Vector3 jumpForce = new Vector3(0, 25, 0);
    [SerializeField] private TMP_Text start;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject player;
    private float remainingTime=3f;
    [SerializeField] private GameObject[] wallsObjects;
    private float nextWallTime = 3f;
    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRigidbody.AddForce(jumpForce, ForceMode.Impulse);
        }
        if (GameManager.canInput == false)
        {
            remainingTime -= Time.deltaTime;

            start.text = $"Game Over! Your score: {GameManager.score} \n Play again in {Mathf.RoundToInt(remainingTime).ToString()}";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out BoxCollider obets))
        {
            remainingTime= 3f;
            start.gameObject.SetActive(true);
            start.text = $"Game Over! Your score: {GameManager.score}";
            GameManager.gameStarted = false;
            foreach (var wall in wallsObjects)
            {
                wall.SetActive(false);
            }
            player.transform.position = new Vector3(-0f, 10f, 1f);
            StartCoroutine(PauseInput());
        }
    }
    private IEnumerator PauseInput() {
        GameManager.canInput=false;
        playerRigidbody.useGravity = false;
        yield return new WaitForSeconds(3);
        GameManager.canInput=true;

        start.text = $"Game Over! Your score: {GameManager.score} \n Press space to play again!";
    }

}
