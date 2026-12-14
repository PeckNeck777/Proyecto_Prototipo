using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * Se encarga del cambio de escenas
 */
public class SceneMan : MonoBehaviour
{
    public static SceneMan instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField]
    int sceneNum;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            if(Stats.EstadoAlicia == EstadosAlicia.NoHablado)
            {
                Stats.EstadoAlicia = EstadosAlicia.NoInvitada;
                Debug.Log("Se perdio la oportunidad");
            }

            SaveSystemo.instance.SaveStats();   
            ChangeScene(sceneNum);
        }
    }

    public void ChangeScene(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum);
    }

    public void OpenLink(string link)
    {
        Application.OpenURL(link);
    }
}
