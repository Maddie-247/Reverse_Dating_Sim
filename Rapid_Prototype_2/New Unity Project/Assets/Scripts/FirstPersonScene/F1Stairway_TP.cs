using UnityEngine;

public class F1Stairway_TP : MonoBehaviour
{
    public Transform teleportTarget;
    public GameObject player;

    public bool matchTargetRotation = true;

    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TeleportPlayer();
        }
    }

    private void TeleportPlayer()
    {
        if (player == null || teleportTarget == null) return;
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
            ApplyTransform();
            controller.enabled = true;
        }
        else if (player.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            ApplyTransform();
            Physics.SyncTransforms();
        }
        else
        {
            ApplyTransform();
        }

        isPlayerInRange = false;
    }

    private void ApplyTransform()
    {
        player.transform.position = teleportTarget.position;

        if (matchTargetRotation)
        {
            Vector3 targetEuler = teleportTarget.eulerAngles;
            player.transform.rotation = Quaternion.Euler(0f, targetEuler.y, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.gameObject == player || other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.root.gameObject == player || other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
