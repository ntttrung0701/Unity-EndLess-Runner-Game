using System.Collections;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float CameraSpeed;
    public float cameraMoveUpDistance = 2f; // Adjustable amount the camera moves up
    public float cameraMoveSpeed = 2f; // Speed of camera movement

    private Vector3 initialCameraPosition;
    private bool moveCameraUp = false;
    private bool moveCameraDown = false;

    void Start()
    {
        // Store the initial camera position
        initialCameraPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance.isCountingDown || GameManager.Instance.isPlaying)
        {
            if (GameManager.Instance.currentScore >= 500f && GameManager.Instance.currentScore < 1000f)
            {
                transform.position += new Vector3(CameraSpeed * 1.25f * Time.deltaTime, 0, 0);
            }
            else if (GameManager.Instance.currentScore >= 1000f && GameManager.Instance.currentScore < 1700f)
            {
                transform.position += new Vector3(CameraSpeed * 1.5f * Time.deltaTime, 0, 0);
            }
            else if (GameManager.Instance.currentScore >= 1700f)
            {
                transform.position += new Vector3(CameraSpeed * 1.75f * Time.deltaTime, 0, 0);
            }
            else
            {
                transform.position += new Vector3(CameraSpeed * Time.deltaTime, 0, 0);
            }
        }
        if (moveCameraUp)
        {
            MoveCameraUp();
        }
        if (moveCameraDown)
        {
            MoveCameraDown();
        }
    }

    void MoveCameraUp()
    {
        Vector3 targetPosition = new Vector3(transform.position.x, initialCameraPosition.y + cameraMoveUpDistance, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * cameraMoveSpeed);
    }

    void MoveCameraDown()
    {
        transform.position = Vector3.Lerp(transform.position, initialCameraPosition, Time.deltaTime * cameraMoveSpeed);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("CamUp"))
        {
            moveCameraUp = true;
            moveCameraDown = false;
        }
    }

    // Detect when player exits the "CamUp" border
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("CamUp"))
        {
            moveCameraDown = true;
            moveCameraUp = false;
        }
    }

    public void ResetCameraPosition()
    {
        transform.position = initialCameraPosition;  // Reset camera to the initial position
    }
}