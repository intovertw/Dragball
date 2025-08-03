using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private GameObject ball;

    private Vector3 highestPos;
    private Vector3 thresholdPos;

    private void Start()
    {
        ball = GameObject.FindGameObjectWithTag("Player");
        highestPos.y = -1.5f;
    }

    void Update()
    {
       if(ball.transform.position.y > highestPos.y)
        {
            highestPos.y = ball.transform.position.y;
        }

        thresholdPos.y = highestPos.y - 5;
    }

    void LateUpdate()
    {
        if(ball.transform.position.y > thresholdPos.y)
        {
            transform.position = new Vector3(transform.position.x, ball.transform.position.y + 1.5f, transform.position.z);
        }
    }
}
