using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class DateDialog : MonoBehaviour
{
    [SerializeField]
    Dialog dialog;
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
    int voluntad = 0;
    [SerializeField]
    int mascara = 0;
    [SerializeField]
    int energia = 0;

    [SerializeField]
    int interacciones;
    [SerializeField]
    int interaccionesNecesitadas;
    [SerializeField]
    int inter;
    [SerializeField]
    GameObject dialogoFinalizar;

    InputAction interact;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
    }


    private void Update()
    {
        if (canIntercat)
        {
            if (!DialogManager.instance.CurrentlyInDialog)
            {
                if (interact.WasPressedThisFrame())
                {
                    if (interacted && dialogSecond != null)
                    {
                        DialogManager.instance.BootDialogManager(dialogSecond);
                    }
                    else
                    {
                        DialogManager.instance.BootDialogManager(dialog);
                        interacted = true;
                        inter += interacciones;
                        Stats.ModificarEM(energia);
                        Stats.ModificarMS(mascara);
                        Stats.ModificarVV(voluntad);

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

        if (inter == interaccionesNecesitadas)
        {
            dialogoFinalizar.SetActive(true);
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
