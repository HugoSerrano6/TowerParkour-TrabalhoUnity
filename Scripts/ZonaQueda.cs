using UnityEngine;

public class ZonaQueda : MonoBehaviour
{
    public Transform pontoRespawn;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            other.transform.position = pontoRespawn.position;

            if (controller != null)
                controller.enabled = true;
        }
    }
}