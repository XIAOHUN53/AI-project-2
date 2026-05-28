using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public float maxForce = 20f;
    private Rigidbody rb;
    private float moveSoundTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ);

        if (move.magnitude > 0.1f)
        {
            move = move.normalized * speed;
            Vector3 force = new Vector3(move.x, 0, move.z);
            
            if (rb.velocity.magnitude < maxForce)
            {
                rb.AddForce(force);
            }

            // 移动音效
            moveSoundTimer += Time.fixedDeltaTime;
            if (moveSoundTimer > 0.25f)
            {
                moveSoundTimer = 0f;
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayMoveSound();
            }
        }
        else
        {
            moveSoundTimer = 0f;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.name.Contains("Wall"))
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBumpSound();
        }
    }
}