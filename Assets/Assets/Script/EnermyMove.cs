using UnityEngine;

public class EnermyMove : MonoBehaviour
{
    public float scrollSpeed = 2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(scrollSpeed * Time.deltaTime, 0f, 0f);
    }

}
