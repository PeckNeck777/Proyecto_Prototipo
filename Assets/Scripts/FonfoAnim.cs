using UnityEngine;

public class FonfoAnim : MonoBehaviour
{
 
    Animator animator;
    [SerializeField]
    bool isFondo;


    private void Start()
    {
        if (isFondo)
        {
            animator = GetComponent<Animator>();
        }
        else
        {
            Debug.Log("No hay fondo ekside");
        }
        
    }

    public void HacerTrue()
    {
        if (isFondo)
        {
            animator.SetBool("True", true);
        } 
        else
        {
            Debug.Log("No hay fondo ekside");
        }
    }

    public void HacerFalse()
    {
        if (isFondo)
        {
            animator.SetBool("True", false);
        }
        else
        {
            Debug.Log("No hay fondo ekside");
        }
    }
}
