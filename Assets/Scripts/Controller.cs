using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    public float bounceForce = 10f;
    public float gravityScale = 3f;

    private Rigidbody2D body;
    private Animator anim;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip flyClip, diedClip;

    private bool isFalling = false;
    private bool isPlayingFallClip = false;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f; // Tắt trọng lực trước khi game bắt đầu
    }

    void FixedUpdate()
    {
        // Chỉ kích hoạt trọng lực khi game đã bắt đầu (isPlaying là true)
        if (GameManager.Instance.isPlaying)
        {
            body.gravityScale = gravityScale;
            BalloonMovement();
        }
        else
        {
            body.gravityScale = 0f; // Tắt trọng lực khi game chưa bắt đầu hoặc đang đếm ngược
            body.linearVelocity = Vector2.zero;
        }
    }

    void BalloonMovement()
    {
        // Nhảy nếu nhấn chuột hoặc phím cách
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        HandleRotation();
    }

    void Jump()
    {
        // Khi nhảy, luôn đặt vận tốc theo chiều dọc về 0 trước khi thêm lực
        body.linearVelocity = new Vector2(body.linearVelocity.x, 0);
        body.AddForce(new Vector2(0, bounceForce), ForceMode2D.Impulse);
        
        audioSource.PlayOneShot(flyClip);
        StopFallClip();
    }

    void HandleRotation()
    {
        if (body.linearVelocity.y > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            isFalling = false;
        }
        else if (body.linearVelocity.y < 0)
        {
            float angle = Mathf.Lerp(0, 0, -body.linearVelocity.y / 10);
            transform.rotation = Quaternion.Euler(0, 0, angle);
            isFalling = true;
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            isFalling = false;
        }
    }

    void StopFallClip()
    {
        if (isPlayingFallClip)
        {
            audioSource.Stop();
            isPlayingFallClip = false;
        }
    }

    public void PlayDeathSound()
    {
        audioSource.PlayOneShot(diedClip); // Phát âm thanh chết
    }
}