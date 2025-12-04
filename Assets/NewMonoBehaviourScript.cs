using UnityEngine;

public class SideToSide : MonoBehaviour
{
    public float speed = 2f;       // How fast it moves
    public float distance = 3f;    // How far it moves from the start point

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float x = Mathf.PingPong(Time.time * speed, distance) - (distance / 2f);
        transform.position = startPos + new Vector3(x, 0, 0);
    }
}