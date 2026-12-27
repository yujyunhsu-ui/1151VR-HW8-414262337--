using UnityEngine;

public class CameraController : MonoBehaviour
{
    GameObject player;
    public float smoothSpeed = 3.0f;
    public float yOffset = 1.5f;
    public bool onlyMoveUp = true;

    float highestY;

    void Start()
    {
        this.player = GameObject.Find("cat");
        this.highestY = transform.position.y;
    }

    void LateUpdate()
    {
        if (this.player == null) return;

        float targetY = this.player.transform.position.y + this.yOffset;

        if (this.onlyMoveUp)
        {
            if (targetY > this.highestY)
            {
                this.highestY = targetY;
            }
            targetY = this.highestY;
        }

        float newY = Mathf.Lerp(transform.position.y, targetY, this.smoothSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}