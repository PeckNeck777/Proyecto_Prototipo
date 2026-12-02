using TMPro;
using UnityEngine;

/*
 * Juego de recoger reportes por la oficina
 * Cuando se recogen los informes necesarios, se pueden entregar
 * Solo cuando se entregan se completa el minijuego
 */
public class PickupGame : Minigame
{
    [Header("Informacion")]
    [SerializeField] private int numInformes = 0;
    [SerializeField] private int informesNes = 5;
    [SerializeField] private TMP_Text textoTarea;
    [SerializeField] private GameObject panelinstru;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private TMP_Text actualizarInfo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void StartGame()
    {
        base.StartGame();
        playerController.enabled = false;
        duracion = 1000;
        panelinstru.SetActive(false);
        actualizarInfo.text = "Informes recogidos: " + numInformes + "/" + informesNes;
    }

   public void RecogerReportes()
    {
        numInformes++;
        actualizarInfo.text = "Informes recogidos: " + numInformes + "/" + informesNes;
    }

    public void EntregarInformes()
    {
        if (numInformes == informesNes)
        {
            playerController.enabled = true;
            panelinstru.SetActive(true);
            textoTarea.text = "";
            actualizarInfo.text = "";
            JuegoCompletadoTrabajo(true);
        }
    }
}
