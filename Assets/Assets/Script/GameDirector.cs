using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    public GameObject Enermy;
    private int LevelPoint = 0;
    public Sprite[] LevelSprites;
    SpriteRenderer EnermyspriteRenderer;
    float Deathpoint = 0;
    
    private bool isGameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnermyspriteRenderer = Enermy.GetComponent<SpriteRenderer>(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LevelUp()
    {
        LevelPoint += 1;
        if (LevelPoint < 4)
        {
        EnermyspriteRenderer.sprite = LevelSprites [this.LevelPoint];
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        
        Deathpoint += 1;
        if (Deathpoint == 2)
        {
            isGameOver = true;
            SceneManager.LoadScene("GameScene");
        }
    }
}
