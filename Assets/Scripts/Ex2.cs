using UnityEngine;

public class Ex2 : MonoBehaviour
{
    public float speed = 0.0f;
    public float moved = 0.0f;
    private int movement = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float distance = speed * Time.deltaTime * movement;
        transform.Translate(distance, 0, 0);
        moved += distance;
        if (moved >= 10.0f || moved <= 0.0f)
            movement = -movement;
    }
}
