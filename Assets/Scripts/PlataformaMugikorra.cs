using UnityEngine;

public class PlataformaMugikorra : MonoBehaviour
{
    [SerializeField] Transform APuntua;
    [SerializeField] Transform BPuntua;
    [SerializeField] float habiadura = 2f;
    
    void Update()
    {
        float t = Mathf.PingPong(Time.time * habiadura, 1);
        transform.position = Vector3.Lerp(APuntua.position, BPuntua.position, t);
    }
}
