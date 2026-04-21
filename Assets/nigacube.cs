using UnityEngine;

public class nigacube : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello, World!");
        print("Hello, World!");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position =new Vector3(transform.position.x + 0.01f, transform.position.y, transform.position.z);
    }
}
