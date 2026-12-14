using UnityEngine;
using UnityEngine.InputSystem;

/*
 *   Componente 'Trigger' asignado a objetos interactuables en el entorno 3D. 
 *   Detecta la proximidad del jugador, muestra el prompt de interacción e inyecta el 'Dialog' 
 *   correspondiente al gestor principal.
 */

[RequireComponent(typeof(Collider))]
public class DialogStarter : MonoBehaviour
{
    [SerializeField]
    Dialog dialogEstable;
    [SerializeField]
    Dialog dialogComplicado;
    [SerializeField]
    Dialog dialogCritico;
    [SerializeField]
    Dialog dialogSecond;
    [SerializeField]
    Sprite portrait;
    [SerializeField]
    string speakr;
    [SerializeField]
    bool canIntercat = false;
    [SerializeField]
    bool interacted = false;
    [SerializeField]
    bool afectaStats;
    [SerializeField]
    AudioSource source;
    [SerializeField]
    AudioClip clip;
    [SerializeField]
    DiarioManager diarioManager;
    [SerializeField]
    PhoneUI phoneUI;

    [Header("Cambios - Estado estable")]
    [SerializeField] int energiaEstable;
    [SerializeField] int mascaraEstable;
    [SerializeField] int voluntadEstable;

    [Header("Cambios - Estado complicado")]
    [SerializeField] int energiaComplicada;
    [SerializeField] int mascaraComplicada;
    [SerializeField] int voluntadComplicada;

    [Header("Cambios - Estado crítico")]
    [SerializeField] int energiaCritica;
    [SerializeField] int mascaraCritica;
    [SerializeField] int voluntadCritica;

    int voluntad;
    int mascara;
    int energia;
    int promedio;


    InputAction interact;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
        phoneUI = FindFirstObjectByType<PhoneUI>();
        diarioManager = FindFirstObjectByType<DiarioManager>();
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
                if (interact.WasPressedThisFrame())
                {
                    phoneUI.CerrarTelefono();
                    diarioManager.CerrarDiario();
                    Dialog dialogoAEjectuar = DialogoEjecutado();

                    if (interacted && dialogSecond != null)
                    {
                        DialogManager.instance.BootDialogManager(dialogSecond);
                    }
                    else
                    {
                        DialogManager.instance.BootDialogManager(dialogoAEjectuar);
                        interacted = true;
                        CambioStats();

                        if(afectaStats &&  clip != null )
                        {
                            source.PlayOneShot(clip);
                        }
                        afectaStats = false;
                    }
                    canIntercat = false;

                }

            }
        }

    }

    public Dialog DialogoEjecutado()
    {
        if(promedio >= 60)
        {
            return dialogEstable;
        }
        else if(promedio >= 30)
        {
            return dialogComplicado;
        }
        else
        {
            return dialogCritico;
        }
    }

    public void CambioStats()
    {
        if (promedio >= 60)
        {
            Stats.ModificarEM(energiaEstable);
            Stats.ModificarMS(mascaraEstable);
            Stats.ModificarVV(voluntadEstable);
        }
        else if (promedio >= 30)
        {
            Stats.ModificarEM(energiaComplicada);
            Stats.ModificarMS(mascaraComplicada);
            Stats.ModificarVV(voluntadComplicada);
        }
        else
        {
            Stats.ModificarEM(energiaCritica);
            Stats.ModificarMS(mascaraCritica);
            Stats.ModificarVV(voluntadCritica);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(!DialogManager.instance.CurrentlyInDialog)
        {
            DialogManager.instance.ShowDialogManager();
            DialogManager.instance.SetText("Press E to interact");
            DialogManager.instance.SetSpeaker(speakr);
            DialogManager.instance.SetPortrait(portrait);
            phoneUI.CerrarTelefono();
            diarioManager.CerrarDiario();
            canIntercat = true;

        }
    }

    private void OnTriggerStay(Collider other)
    {
        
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

        }
    }

    
}
