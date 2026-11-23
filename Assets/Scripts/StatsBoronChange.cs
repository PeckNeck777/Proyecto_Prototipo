using UnityEngine;

public class StatsBoronChange : MonoBehaviour
{
    [SerializeField]
    int voluntad = 0;
    [SerializeField]
    int mascara = 0;
    [SerializeField]
    int energia = 0;


    public void BajarStats()
    {
        Stats.ModificarEM(-energia);
        Stats.ModificarMS(-mascara);
        Stats.ModificarVV(-voluntad);
    }

    public void SubirStats()
    {
        Stats.ModificarEM(energia);
        Stats.ModificarMS(mascara);
        Stats.ModificarVV(voluntad);
    }
}
