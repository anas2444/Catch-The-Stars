using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour

{
    public GameObject StarPrefab;
    public float Spwanrate = 1.2f;
    public float minX = -7f;
    public float maxX = 7f;
    public float SpwanY = 7f;
    private float timer = 0f;

    void Update()
    {
        if (GameManager.instance.IsGameOver) return;
        Spwanrate = Mathf.Max(0.4f, 1.2f - GameManager.instance.Score * 0.002f);
        timer += Time.deltaTime;

        if (timer >= Spwanrate)
        {
            timer = 0f;
            SpwanStar();
        }
    }
    void SpwanStar()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(randomX, SpwanY, 0f);

        GameObject Star = Instantiate(StarPrefab, pos, Quaternion.identity);
        float extraSpeed = GameManager.instance.Score / 100f;
        Star.GetComponent<Star>().FallSpeed += extraSpeed;
    }

}
