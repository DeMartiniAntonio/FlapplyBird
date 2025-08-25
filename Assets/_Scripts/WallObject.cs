using System.Collections;
using UnityEngine;

public class WallObject : MonoBehaviour
{
    
    private void OnEnable()
    {
        StartCoroutine(DestroyWallAfterDelay());
    }

    private IEnumerator DestroyWallAfterDelay()
    {
        yield return new WaitForSeconds(5.5f);
        GameManager.score += 1;
        yield return new WaitForSeconds(4.5f);
        gameObject.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        gameObject.SetActive(false);

    }
}
