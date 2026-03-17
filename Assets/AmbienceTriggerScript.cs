using UnityEngine;

public class AmbientZone : MonoBehaviour
{
    public AudioSource ambientSource;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!ambientSource.isPlaying)
                ambientSource.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ambientSource.Stop(); // abrupt stop
        }
    }
}