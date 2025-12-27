using UnityEngine;
using System.Collections;

public class EnermyDeathEffect : MonoBehaviour
{
    public GameObject explosionEffect;
    public GameObject flashImage;
    public AudioSource audioSource;
    public AudioClip explosionClip;
    public AudioClip defeatClip;
    public float hitStopTime = 1f;
    public float slowDuration = 3.0f;
    public float slowScale = 0.3f;

    public CameraShake cameraShake;
    
    void Start()
    {
        
    }
    public void OnDefeated()
    {
        StartCoroutine(DefeatSequence());
    }

    IEnumerator DefeatSequence()
    {
        if (flashImage != null)
        {
            flashImage.SetActive(true);
            yield return new WaitForSecondsRealtime(0.8f);
            flashImage.SetActive(false);
        }

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(hitStopTime);
        Time.timeScale = 1f;

        Time.timeScale = slowScale;
        Time.fixedDeltaTime = 0.02f * slowScale;

        for (int i = 0; i < 5; i++)
        {
            if (explosionEffect != null && cameraShake != null)
            {
                Vector3 randomOffset = new Vector3(Random.Range(-30f, 7f), Random.Range(-30f, 30f), 0f);
            
            Instantiate(explosionEffect, transform.position + randomOffset, Quaternion.identity);
            cameraShake.Shake();
            }
            
            yield return new WaitForSecondsRealtime(0.6f);
        }

        Destroy(gameObject);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        if (audioSource != null && explosionClip != null)
            audioSource.PlayOneShot(explosionClip);

        if (cameraShake != null)
        {
        cameraShake.Shake();
        yield return new WaitForSecondsRealtime(0.2f);
        }

        if (audioSource != null && defeatClip != null)
        audioSource.PlayOneShot(defeatClip);

        yield return new WaitForSecondsRealtime(slowDuration);
        }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        
    }
}
