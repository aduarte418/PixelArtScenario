
using UnityEngine;
using System.Collections;

public class EndLevel : MonoBehaviour
{
    public GameObject endLevelPanel;
    public AudioClip victorySound;
    public AudioSource backgroundMusic;

    private bool levelFinished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !levelFinished)
        {
            if (CollectibleCounter.Instance.HasCollectedAll())
            {
                levelFinished = true;
                endLevelPanel.SetActive(true);

                StartCoroutine(PlayVictorySound());
            }
        }
    }

    private IEnumerator PlayVictorySound()
    {
        bool musicWasPlaying = backgroundMusic != null &&
                               backgroundMusic.isPlaying;

        if (musicWasPlaying)
        {
            backgroundMusic.Pause();
        }

        if (victorySound != null)
        {
            AudioSource.PlayClipAtPoint(victorySound, transform.position, 5.0f);

            yield return new WaitForSecondsRealtime(
                victorySound.length
            );
        }

        if (musicWasPlaying)
        {
            backgroundMusic.UnPause();
        }

        Time.timeScale = 0f;
    }
}

