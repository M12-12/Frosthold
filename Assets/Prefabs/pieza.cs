using UnityEngine;

public enum PieceType
{
    Knight,
    Archer,
    Mage,
    Wall,
    Empty
}

public class Piece : MonoBehaviour
{
    [Header("Piece Data")]
    public PieceType pieceType;
    public int attack = 10;
    public int health = 30;

    [Header("Visual")]
    public SpriteRenderer spriteRenderer;

    [Header("Board Position")]
    public int columnIndex = -1;
    public int rowIndex = -1;

    private bool isMarkedForDeletion = false;
    private bool isMarkedForConversion = false;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    // Inicializar la pieza
    public void Initialize(PieceType type, int column, int row)
    {
        pieceType = type;
        columnIndex = column;
        rowIndex = row;
        isMarkedForDeletion = false;
        isMarkedForConversion = false;

        UpdateVisual();
    }

    // Actualizar posición lógica
    public void UpdateBoardPosition(int column, int row)
    {
        columnIndex = column;
        rowIndex = row;
    }

    // Marcar para eliminación (match vertical)
    public void MarkForDeletion()
    {
        isMarkedForDeletion = true;
    }

    // Marcar para conversión a muro (match horizontal)
    public void MarkForConversion()
    {
        isMarkedForConversion = true;
    }

    // Obtener si está marcada
    public bool IsMarkedForDeletion() => isMarkedForDeletion;
    public bool IsMarkedForConversion() => isMarkedForConversion;

    // Limpiar marcas
    public void ClearMarks()
    {
        isMarkedForDeletion = false;
        isMarkedForConversion = false;
    }

    // Convertir a muro
    public void ConvertToWall()
    {
        pieceType = PieceType.Wall;
        attack = 0;
        UpdateVisual();
        isMarkedForConversion = false;
    }

    // Actualizar visual según tipo
    private void UpdateVisual()
    {
        if (spriteRenderer == null) return;

        // Colores temporales para identificar tipos
        switch (pieceType)
        {
            case PieceType.Knight:
                spriteRenderer.color = Color.red;
                break;
            case PieceType.Archer:
                spriteRenderer.color = Color.green;
                break;
            case PieceType.Mage:
                spriteRenderer.color = Color.blue;
                break;
            case PieceType.Wall:
                spriteRenderer.color = Color.gray;
                break;
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }

    // Destruir la pieza
    public void DestroyPiece()
    {
        Destroy(gameObject);
    }
}