using UnityEngine;

public class Ex3 : MonoBehaviour
{
    public float speed = 0.0f;
    public float moved = 0.0f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float distance = speed * Time.deltaTime;
        transform.Translate(distance, 0, 0);
        moved += distance;
        if (moved >= 10.0f)
        {
            transform.Rotate(0, 90, 0, Space.Self);
            moved = 0.0f;
        }
    }
}
