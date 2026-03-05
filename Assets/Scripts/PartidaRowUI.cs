using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PartidaRowUI : MonoBehaviour
{

    public TextMeshProUGUI fechaText;
    public TextMeshProUGUI turnosText;
    public TextMeshProUGUI enemigosText;
    public TextMeshProUGUI movimientosText;

    private int partidaId;

    public void Setup(PartidaHistorial partida)
    {
        partidaId = partida.id;

        if (fechaText != null)
            fechaText.text = partida.GetFechaFormateada();

        if (turnosText != null)
            turnosText.text = $"Turnos: {partida.turnos}";

        if (enemigosText != null)
            enemigosText.text = $"Enemigos: {partida.enemigos}";

        if (movimientosText != null)
            movimientosText.text = $"Movimientos: {partida.movimientos}";


        Image background = GetComponent<Image>();
        if (background != null)
        {
            int index = transform.GetSiblingIndex();
            if (index % 2 == 0)
                background.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            else
                background.color = new Color(0.15f, 0.15f, 0.15f, 0.5f);
        }
    }
}
