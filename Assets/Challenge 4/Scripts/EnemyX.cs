using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody enemyRb;
    private SpawnManagerX spawnManager;
    [SerializeField] private GameObject playerGoal;

    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        spawnManager = FindFirstObjectByType<SpawnManagerX>();

        if (playerGoal == null)
        {
            playerGoal = GameObject.Find("Player Goal");
        }

        if (spawnManager != null)
        {
            speed = spawnManager.enemySpeed;
        }
        else if (speed <= 0)
        {
            speed = 5.0f;
        }
    }

    void FixedUpdate()
    {
        if (enemyRb == null || playerGoal == null)
        {
            return;
        }
        // Set enemy direction towards player goal and move there
        Vector3 lookDirection = (playerGoal.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * speed, ForceMode.Force);
    }

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
        } 
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
        }
    }
}