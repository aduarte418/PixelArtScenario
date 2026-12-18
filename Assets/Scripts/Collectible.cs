using UnityEngine;

public class Collectible : MonoBehaviour
{
    public AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
            CollectibleCounter.Instance.AddCollectible();
            Destroy(gameObject);
        }
    }
}