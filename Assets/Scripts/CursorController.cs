using UnityEngine;

public class CursorController : MonoBehaviour
{
    public BoardManager boardManager;
    public GameManager gameManager;
    public CombatVisualizer combatVisualizer;

    public Color cursorColor = Color.yellow;
    public float cursorBorderThickness = 0.05f;

    private GameObject columnSelector;
    private int selectedTargetColumn = -1;
    private bool isSelectingColumn = false;

    private int currentColumn = 0;
    private int currentRow = 0;

    public bool moveCheck = false;
    public int move = 0;

    private LineRenderer topLine;
    private LineRenderer bottomLine;
    private LineRenderer leftLine;
    private LineRenderer rightLine;

    void Start()
    {
        CreateCursorFrame();
        UpdateCursorPosition();
    }

    void CreateCursorFrame()
    {
        float cellSize = boardManager.cellSize;

        topLine = CreateCursorLine("Top");
        bottomLine = CreateCursorLine("Bottom");
        leftLine = CreateCursorLine("Left");
        rightLine = CreateCursorLine("Right");

        topLine.SetPosition(0, new Vector3(0, cellSize, 0));
        topLine.SetPosition(1, new Vector3(cellSize, cellSize, 0));

        bottomLine.SetPosition(0, new Vector3(0, 0, 0));
        bottomLine.SetPosition(1, new Vector3(cellSize, 0, 0));

        leftLine.SetPosition(0, new Vector3(0, 0, 0));
        leftLine.SetPosition(1, new Vector3(0, cellSize, 0));

        rightLine.SetPosition(0, new Vector3(cellSize, 0, 0));
        rightLine.SetPosition(1, new Vector3(cellSize, cellSize, 0));

        Debug.Log("Marco del cursor creado con 4 LineRenderers");
    }

    LineRenderer CreateCursorLine(string name)
    {
        GameObject lineObj = new GameObject($"CursorLine_{name}");
        lineObj.transform.SetParent(transform);
        lineObj.transform.localPosition = Vector3.zero;

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = cursorColor;
        lr.endColor = cursorColor;
        lr.startWidth = cursorBorderThickness;
        lr.endWidth = cursorBorderThickness;
        lr.sortingOrder = 15;
        lr.useWorldSpace = false;

        lr.positionCount = 2;

        return lr;
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (gameManager != null && gameManager.IsWaitingBeforeMatch())
        {
            Debug.Log("[Cursor] BLOQUEADO - Esperando antes de procesar matches iniciales");
            return;
        }

        if (gameManager != null && gameManager.IsProcessingMatches())
        {
            Debug.Log("[Cursor] BLOQUEADO - Procesando matches");
            return;
        }

        if (combatVisualizer != null && combatVisualizer.IsShowingCombat())
        {
            Debug.Log("[Cursor] BLOQUEADO - Mostrando combate");
            return;
        }

        if (gameManager != null && !gameManager.start)
        {
            Debug.Log("[Cursor] BLOQUEADO - Juego no activo");
            return;
        }

        if (isSelectingColumn)
        {
            HandleColumnSelection();
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoveCursor(-1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoveCursor(1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            MoveCursor(0, 1);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            MoveCursor(0, -1);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            DeleteCurrentPiece();
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            StartPieceMove();
        }
    }

    void HandleColumnSelection()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            selectedTargetColumn--;
            if (selectedTargetColumn < 0)
                selectedTargetColumn = boardManager.boardWidth - 1;
            UpdateColumnSelector();
            UpdateCursorToSelectedColumn();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            selectedTargetColumn++;
            if (selectedTargetColumn >= boardManager.boardWidth)
                selectedTargetColumn = 0;
            UpdateColumnSelector();
            UpdateCursorToSelectedColumn();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.M))
        {
            ConfirmPieceMove();
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
        {
            CancelPieceMove();
        }
    }

    void MoveCursor(int deltaX, int deltaY)
    {
        if (deltaX != 0)
        {
            int newColumn = currentColumn + deltaX;

            if (newColumn < 0 || newColumn >= boardManager.boardWidth)
                return;

            currentColumn = newColumn;

            int columnHeight = boardManager.GetColumnHeight(currentColumn);
            if (columnHeight > 0)
            {
                if (currentRow >= columnHeight)
                    currentRow = columnHeight - 1;
            }
            else
            {
                currentRow = 0;
            }

            UpdateCursorPosition();
            return;
        }

        if (deltaY != 0)
        {
            int columnHeight = boardManager.GetColumnHeight(currentColumn);

            if (columnHeight == 0)
                return;

            int newRow = currentRow + deltaY;

            if (newRow < 0)
                newRow = 0;
            if (newRow >= columnHeight)
                newRow = columnHeight - 1;

            currentRow = newRow;
            UpdateCursorPosition();
        }
    }

    void UpdateCursorPosition()
    {
        int columnHeight = boardManager.GetColumnHeight(currentColumn);

        if (columnHeight == 0)
        {
            currentRow = 0;
        }
        else if (currentRow >= columnHeight)
        {
            currentRow = columnHeight - 1;
        }

        Vector3 worldPos = boardManager.GetWorldPosition(currentColumn, currentRow);
        transform.position = worldPos;
    }

    void UpdateCursorToSelectedColumn()
    {
        int targetColumnHeight = boardManager.GetColumnHeight(selectedTargetColumn);
        int targetRow = Mathf.Max(0, targetColumnHeight);

        Vector3 worldPos = boardManager.GetWorldPosition(selectedTargetColumn, targetRow);
        transform.position = worldPos;
    }

    void DeleteCurrentPiece()
    {
        if (boardManager.GetColumnHeight(currentColumn) == 0)
        {
            Debug.Log("No hay piezas en esta columna");
            return;
        }

        bool deleted = boardManager.DeletePieceAt(currentColumn, currentRow);

        if (deleted)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDeletePiece();
            }
            Debug.Log($"Pieza borrada en ({currentColumn}, {currentRow})");
            move++;
            moveCheck = true;
            UpdateCursorPosition();
        }
    }

    void StartPieceMove()
    {
        int columnHeight = boardManager.GetColumnHeight(currentColumn);
        if (columnHeight == 0)
        {
            Debug.Log("No hay piezas en esta columna");
            return;
        }

        int topRow = columnHeight - 1;

        if (currentRow != topRow)
        {
            Debug.Log("Solo se puede mover la pieza superior de la columna");
            return;
        }

        Piece topPiece = boardManager.GetPieceAt(currentColumn, topRow);
        if (topPiece != null && topPiece.pieceType == PieceType.Wall)
        {
            Debug.Log("Los muros no se pueden mover");
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPickupPiece();
        }

        isSelectingColumn = true;
        selectedTargetColumn = currentColumn;
        CreateColumnSelector();

        Debug.Log("Selecciona la columna destino con ←→. Confirma con ENTER o M. Cancela con ESC");
    }

    void CreateColumnSelector()
    {
        if (columnSelector != null)
        {
            Destroy(columnSelector);
        }

        columnSelector = new GameObject("ColumnSelector");

        for (int side = 0; side <= 1; side++)
        {
            GameObject lineObj = new GameObject($"SelectorLine_Side{side}");
            lineObj.transform.SetParent(columnSelector.transform);

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(0.6f, 0.8f, 1f, 0.7f);
            lr.endColor = new Color(0.6f, 0.8f, 1f, 0.7f);
            lr.startWidth = 0.08f;
            lr.endWidth = 0.08f;
            lr.sortingOrder = 12;
            lr.useWorldSpace = true;

            float x = boardManager.boardOrigin.x + (selectedTargetColumn * boardManager.cellSize) + (side * boardManager.cellSize);
            float yStart = boardManager.boardOrigin.y;
            float yEnd = boardManager.boardOrigin.y + (boardManager.boardHeight * boardManager.cellSize);

            lr.positionCount = 2;
            lr.SetPosition(0, new Vector3(x, yStart, 0));
            lr.SetPosition(1, new Vector3(x, yEnd, 0));
        }

        UpdateColumnSelector();
    }

    void UpdateColumnSelector()
    {
        if (columnSelector == null) return;

        LineRenderer[] lines = columnSelector.GetComponentsInChildren<LineRenderer>();

        for (int side = 0; side < lines.Length && side < 2; side++)
        {
            float x = boardManager.boardOrigin.x + (selectedTargetColumn * boardManager.cellSize) + (side * boardManager.cellSize);
            float yStart = boardManager.boardOrigin.y;
            float yEnd = boardManager.boardOrigin.y + (boardManager.boardHeight * boardManager.cellSize);

            lines[side].SetPosition(0, new Vector3(x, yStart, 0));
            lines[side].SetPosition(1, new Vector3(x, yEnd, 0));
        }
    }

    void ConfirmPieceMove()
    {
        bool moved = boardManager.MovePiece(currentColumn, selectedTargetColumn);

        if (moved)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDropPiece();
            }

            Debug.Log($"Pieza movida de columna {currentColumn} a {selectedTargetColumn}");
            move++;
            moveCheck = true;

            currentColumn = selectedTargetColumn;
            int newHeight = boardManager.GetColumnHeight(currentColumn);
            currentRow = Mathf.Max(0, newHeight - 1);
            UpdateCursorPosition();
        }

        CancelPieceMove();
    }

    void CancelPieceMove()
    {
        isSelectingColumn = false;

        if (columnSelector != null)
        {
            Destroy(columnSelector);
            columnSelector = null;
        }

        UpdateCursorPosition();
    }

    public int GetCurrentColumn() => currentColumn;
    public int GetCurrentRow() => currentRow;

    public int SendMoves(bool start)
    {
        if (start)
        {
            return move;
        }
        else
        {
            moveCheck = false;
            return move = 0;
        }
    }

    public bool SendMoveCheck()
    {
        return moveCheck;
    }
}