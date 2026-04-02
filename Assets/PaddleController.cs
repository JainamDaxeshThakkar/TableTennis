using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float moveSpeed = 8f;

    public KeyCode moveUpKey;
    public KeyCode moveDownKey;

    public float minY = -3.8f;
    public float maxY = 3.8f;

    void Update()
    {
        float direction = 0f;

        if (Input.GetKey(moveUpKey))
            direction = 1f;
        else if (Input.GetKey(moveDownKey))
            direction = -1f;

        Vector3 pos = transform.position;
        pos.y += direction * moveSpeed * Time.deltaTime;

       
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}
