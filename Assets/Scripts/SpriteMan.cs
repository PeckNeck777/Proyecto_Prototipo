using UnityEngine;

public class SpriteMan : MonoBehaviour
{
    [SerializeField] Transform camara;

    void LateUpdate()
    {
        Vector3 direccion = camara.position - transform.position;
        direccion.y = 0;

        transform.rotation = Quaternion.LookRotation(direccion);
    }
}
