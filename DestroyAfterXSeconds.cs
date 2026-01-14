using UnityEngine;
using System.Collections;

public class DestroyAfterXSeconds : MonoBehaviour
{
    public float seconds = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // start coroutine to destroy after x seconds
        StartCoroutine(DestroyAfterSeconds(seconds));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator DestroyAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Destroy(gameObject);
    }
}
