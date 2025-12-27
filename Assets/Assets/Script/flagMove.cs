using UnityEngine;

public class flagMove : MonoBehaviour
{
    public EnermyMove scroller;
    public Vector2 startPositionA;
    public Vector2 startPositionB;
    public Transform playerATransform;
    public Transform playerBTransform;
    public Transform enermyTransform;
    public Vector2 enermystartPosition;
    public GameDirector gameDirector;
    public float UpScrollSpeed = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPositionA = playerATransform.position;
        startPositionB = playerBTransform.position;
        enermystartPosition = enermyTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
    if (collision.CompareTag("Player"))
    {
        if (playerATransform != null)
        {
        playerATransform.position = startPositionA;
        }

        if (playerBTransform != null)
        {
        playerBTransform.position = startPositionB;
        }
        enermyTransform.position = enermystartPosition;
        if (scroller != null)
        {
            scroller.scrollSpeed += UpScrollSpeed;
        }

        if (gameDirector != null)
        {
            gameDirector.LevelUp();
        }
        
    }  
    }  
    
}
