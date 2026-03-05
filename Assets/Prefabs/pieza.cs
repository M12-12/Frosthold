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
    public PieceType pieceType;
    public int attack = 10;
    public int health = 30;

    public SpriteRenderer spriteRenderer;

    public int columnIndex = -1;
    public int rowIndex = -1;

    public Sprite knightSprite;
    public Sprite archerSprite;
    public Sprite mageSprite;
    public Sprite wallSprite;

    private bool isMarkedForDeletion = false;
    private bool isMarkedForConversion = false;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(PieceType type, int column, int row)
    {
        pieceType = type;
        columnIndex = column;
        rowIndex = row;
        isMarkedForDeletion = false;
        isMarkedForConversion = false;

        UpdateVisual();
    }

    public void UpdateBoardPosition(int column, int row)
    {
        columnIndex = column;
        rowIndex = row;
    }

    public void MarkForDeletion()
    {
        isMarkedForDeletion = true;
    }

    public void MarkForConversion()
    {
        isMarkedForConversion = true;
    }

    public bool IsMarkedForDeletion() => isMarkedForDeletion;
    public bool IsMarkedForConversion() => isMarkedForConversion;

    public void ClearMarks()
    {
        isMarkedForDeletion = false;
        isMarkedForConversion = false;
    }

    public void ConvertToWall()
    {
        pieceType = PieceType.Wall;
        attack = 0;
        UpdateVisual();
        isMarkedForConversion = false;
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null) return;

        switch (pieceType)
        {
            case PieceType.Knight:
                spriteRenderer.sprite = knightSprite;
                break;
            case PieceType.Archer:
                spriteRenderer.sprite = archerSprite;
                break;
            case PieceType.Mage:
                spriteRenderer.sprite = mageSprite;
                break;
            case PieceType.Wall:
                spriteRenderer.sprite = wallSprite;
                break;
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }

    public void DestroyPiece()
    {
        Destroy(gameObject);
    }
}