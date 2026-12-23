using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float cameraSmotthness = 2f;

    void Update()
    {
        Vector3 tragetPos = new Vector3(player.position.x, player.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, tragetPos, cameraSmotthness * Time.deltaTime);
    }
}
