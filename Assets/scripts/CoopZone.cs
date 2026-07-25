using UnityEngine;

public class CoopZone : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            gameManager.playerIsInsideCoop = true;

            Debug.Log("inside coop");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            gameManager.playerIsInsideCoop = false;

            Debug.Log("out of coop");
        }
    }
}