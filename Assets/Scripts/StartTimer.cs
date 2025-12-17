using UnityEngine;

public class StartTimer : MonoBehaviour
{
        void Start()
    {
        GameSession.Instance.StartCrono();
    }
}
