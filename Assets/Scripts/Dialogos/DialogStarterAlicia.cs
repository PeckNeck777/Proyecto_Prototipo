using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class DialogStarterAlicia : MonoBehaviour
{
    [SerializeField]
    Dialog dialogAfter;
    [SerializeField]
    Dialog dialogTalkPending;
    [SerializeField]
    Dialog dialogDate;

    [SerializeField]
    Sprite portrait;
    [SerializeField]
    string speakr;
    [SerializeField]
    bool canIntercat = false;
    [SerializeField]
    bool interacted = false;
    [SerializeField]
    AudioSource source;
    [SerializeField]
    AudioClip clip;
    [SerializeField]
    bool afectaStats;
    [SerializeField]
    DiarioManager diarioManager;
    [SerializeField]
    PhoneUI phoneUI;

    [SerializeField]
    int voluntadDate = 0;
    [SerializeField]
    int mascaraDate = 0;
    [SerializeField]
    int energiaDate = 0;
    [SerializeField]
    int voluntadNoDate = 0;
    [SerializeField]
    int mascaraNoDate = 0;
    [SerializeField]
    int energiaNoDate = 0;


    InputAction interact;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
        phoneUI = FindFirstObjectByType<PhoneUI>();
        diarioManager = FindFirstObjectByType<DiarioManager>();
    }


    private void Update()
    {
        if (canIntercat)
        {
            if (!DialogManager.instance.CurrentlyInDialog)
            {
                if (interact.WasPressedThisFrame())
                {
                    phoneUI.CerrarTelefono();
                    diarioManager.CerrarDiario();
                    Dialog dialogoAEjectuar = DialogoEjecutado();

                    if(interacted && dialogoAEjectuar != null)
                    {
                        DialogManager.instance.BootDialogManager(dialogAfter);
                    }
                    else
                    {
                        DialogManager.instance.BootDialogManager(dialogoAEjectuar);
                        interacted = true;

                        if (Stats.EstadoAlicia == EstadosAlicia.Invitada)
                        {
                            Stats.ModificarEM(energiaDate);
                            Stats.ModificarMS(mascaraDate);
                            Stats.ModificarVV(voluntadDate);
                        }
                        else
                        {
                            Stats.ModificarEM(energiaNoDate);
                            Stats.ModificarMS(mascaraNoDate);
                            Stats.ModificarVV(voluntadNoDate);
                        }

                        if (afectaStats && clip != null)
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
        switch (Stats.EstadoAlicia)
        {
            case EstadosAlicia.NoHablado:
                return dialogTalkPending;
            
            case EstadosAlicia.Invitada:
                return dialogDate;

            case EstadosAlicia.NoInvitada:
                default:
                return dialogTalkPending;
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
            phoneUI.CerrarTelefono();
            diarioManager.CerrarDiario();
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

        }
    }


}
