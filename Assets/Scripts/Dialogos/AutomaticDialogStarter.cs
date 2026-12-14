using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Collider))]
public class AutomaticDialogStarter : MonoBehaviour
{
    [SerializeField]
    Dialog dialogoBadEnding;
    [SerializeField]
    Dialog dialogoGoodEnding;
    [SerializeField]
    Dialog dialogAliciaEnding;

    [SerializeField]
    GameObject panelBadEnding;
    [SerializeField]
    GameObject panelGoodEnding;
    [SerializeField]
    GameObject panelTrueEnding;

    [SerializeField]
    Sprite portrait;
    [SerializeField]
    string speakr;
    [SerializeField]
    bool canIntercat = false;
    [SerializeField]
    bool interacted = false;

    int voluntad;
    int mascara;
    int energia;
    int promedio;
    EstadosAlicia estado;


    InputAction interact;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
    }


    private void Update()
    {
        voluntad = Stats.VV;
        mascara = Stats.MS;
        energia = Stats.EM;

        promedio = (voluntad + mascara + energia) / 3;

        if (canIntercat)
        {
            if (!DialogManager.instance.CurrentlyInDialog)
            {
                Dialog dialogoAEjectuar = DialogoEjecutado();
                GameObject panelTrue = PanelFinal();

                if (!interacted)
                    {
                        DialogManager.instance.BootDialogManager(dialogoAEjectuar);
                        panelTrue.SetActive(true);
                    }
                 
                    canIntercat = false;

            }
        }
    }

    public GameObject PanelFinal()
    {
        if (Stats.EstadoAlicia == EstadosAlicia.Invitada)
        {
            return panelTrueEnding;
        }
        else if (promedio <= 50)
        {
            return panelBadEnding;
        }
        else
        {
            return panelGoodEnding;
        }
    }

    public Dialog DialogoEjecutado()
    {
        if(Stats.EstadoAlicia == EstadosAlicia.Invitada)
        {
            return dialogAliciaEnding;
        }
        else if(promedio <= 50)
        {
            return dialogoBadEnding;
        }
        else
        {
            return dialogoGoodEnding;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!DialogManager.instance.CurrentlyInDialog)
        {
            DialogManager.instance.ShowDialogManager();
            DialogManager.instance.SetText("Press E to interact");
            DialogManager.instance.SetSpeaker(speakr);
            DialogManager.instance.SetPortrait(portrait);
            canIntercat = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!DialogManager.instance.CurrentlyInDialog)
        {
            DialogManager.instance.HideDialogManager();
            DialogManager.instance.SetText("");
            DialogManager.instance.SetSpeaker("");
            DialogManager.instance.SetPortrait(null);
            canIntercat = false;
            gameObject.SetActive(false);
        }
    }

}
