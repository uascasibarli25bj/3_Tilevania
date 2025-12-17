using UnityEngine;
using UnityEngine.SceneManagement;

public class Garbiketa : MonoBehaviour
{
    void Awake()
    {
        if (SceneManager.GetActiveScene().name != "EndScore")
            return;

        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        foreach (GameObject go in allObjects)
        {
            if (
                go.CompareTag("Boo") ||
                go.gameObject.layer == LayerMask.NameToLayer("Elkarreragileak")
            )
            {
                go.SetActive(false);
            }
        }
    }
}
