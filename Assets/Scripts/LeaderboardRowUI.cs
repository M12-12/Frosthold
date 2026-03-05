using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class LeaderboardRowUI : MonoBehaviour
{

    public TextMeshProUGUI posicionText;
    public TextMeshProUGUI jugadorText;
    public TextMeshProUGUI enemigosText;
    public TextMeshProUGUI turnosText;
    public TextMeshProUGUI eficienciaText;

    public Color colorTop1 = new Color(1f, 0.84f, 0f);
    public Color colorTop2 = new Color(0.75f, 0.75f, 0.75f);
    public Color colorTop3 = new Color(0.8f, 0.5f, 0.2f);
    public Color colorNormal = new Color(0.2f, 0.2f, 0.2f);
    public Color colorCurrentUser = new Color(0.2f, 0.5f, 0.8f);

    private Image background;

    void Awake()
    {
        background = GetComponent<Image>();
    }

    public void Setup(RecordLeaderboard record)
    {
        if (posicionText != null)
            posicionText.text = $"Top {record.posicion}";

        if (jugadorText != null)
            jugadorText.text = record.jugador;

        if (enemigosText != null)
            enemigosText.text = $"Enemigos:{record.enemigos}";

        if (turnosText != null)
            turnosText.text = $"Turnos:{record.turnos}";

        if (eficienciaText != null)
            eficienciaText.text = $"Eficiencia:{record.eficiencia:F2}";

        AplicarColorPosicion(record.posicion);
    }

    void AplicarColorPosicion(int posicion)
    {
        if (background == null) return;

        Color color = posicion switch
        {
            1 => colorTop1,
            2 => colorTop2,
            3 => colorTop3,
            _ => colorNormal
        };

        background.color = color;
    }

    public void HighlightAsCurrentUser()
    {
        if (background != null)
            background.color = colorCurrentUser;

        if (jugadorText != null)
            jugadorText.fontStyle = FontStyles.Bold;
    }
}
