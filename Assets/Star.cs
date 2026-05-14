using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;

public class Star : MonoBehaviour
{
    public float FallSpeed = 3f;

    void Update()
    {
        transform.Translate(Vector2.down * FallSpeed * Time.deltaTime);
        if (transform.position.y < -7f)
        {
            GameManager.instance.StarMisses();
            Destroy(gameObject);
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
      if(other.CompareTag("Basket"))
        {
            GameManager.instance.StarCought();
            Destroy(gameObject);
        }
    }
}
