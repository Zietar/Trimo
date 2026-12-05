using UnityEngine;

public class Henry : MonoBehaviour
{
    [SerializeField] private GameObject listenText;
    [SerializeField] private GameObject dialogueCanvas;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            listenText.SetActive(true);
            dialogueCanvas.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            listenText.SetActive(false);
            dialogueCanvas.SetActive(false);
        }
    }
}
