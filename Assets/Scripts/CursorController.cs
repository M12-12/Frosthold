using UnityEngine;

public class CursorController : MonoBehaviour
{
    [Header("References")]
    public BoardManager boardManager;

    [Header("Cursor Settings")]
    public Color cursorColor = Color.yellow;
    public float cursorBorderThickness = 0.05f;

    [Header("Column Selector")]
    private GameObject columnSelector;
    private int selectedTargetColumn = -1;
    private bool isSelectingColumn = false;

    private int currentColumn = 0;
    private int currentRow = 0;

    public bool moveCheck = false;
    public int move = 0;

    // LineRenderers del cursor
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

        // Crear 4 GameObjects, cada uno con su LineRenderer
        topLine = CreateCursorLine("Top");
        bottomLine = CreateCursorLine("Bottom");
        leftLine = CreateCursorLine("Left");
        rightLine = CreateCursorLine("Right");

        // Configurar las posiciones de cada línea (en espacio local)
        // Línea superior
        topLine.SetPosition(0, new Vector3(0, cellSize, 0));
        topLine.SetPosition(1, new Vector3(cellSize, cellSize, 0));

        // Línea inferior
        bottomLine.SetPosition(0, new Vector3(0, 0, 0));
        bottomLine.SetPosition(1, new Vector3(cellSize, 0, 0));

        // Línea izquierda
        leftLine.SetPosition(0, new Vector3(0, 0, 0));
        leftLine.SetPosition(1, new Vector3(0, cellSize, 0));

        // Línea derecha
        rightLine.SetPosition(0, new Vector3(cellSize, 0, 0));
        rightLine.SetPosition(1, new Vector3(cellSize, cellSize, 0));

        Debug.Log("Marco del cursor creado con 4 LineRenderers");
    }

    LineRenderer CreateCursorLine(string name)
    {
        GameObject lineObj = new GameObject($"CursorLine_{name}");
        lineObj.transform.SetParent(transform); // Hijo directo del cursor
        lineObj.transform.localPosition = Vector3.zero;

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = cursorColor;
        lr.endColor = cursorColor;
        lr.startWidth = cursorBorderThickness;
        lr.endWidth = cursorBorderThickness;
        lr.sortingOrder = 15;
        lr.useWorldSpace = false; // IMPORTANTE: Usar espacio local

        lr.positionCount = 2;

        return lr;
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (isSelectingColumn)
        {
            HandleColumnSelection();
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveCursor(-1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveCursor(1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            MoveCursor(0, 1);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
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
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            selectedTargetColumn++;
            if (selectedTargetColumn >= boardManager.boardWidth)
                selectedTargetColumn = 0;
            UpdateColumnSelector();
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

        // Posicionar el cursor en la esquina inferior izquierda de la celda
        Vector3 worldPos = boardManager.GetWorldPosition(currentColumn, currentRow);
        transform.position = worldPos;

        Debug.Log($"Cursor movido a columna {currentColumn}, fila {currentRow}, posición {worldPos}");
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

        // Crear líneas verticales en los bordes de la columna seleccionada
        for (int row = 0; row <= boardManager.boardHeight; row++)
        {
            GameObject lineObj = new GameObject($"SelectorLine_{row}");
            lineObj.transform.SetParent(columnSelector.transform);

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(0f, 1f, 1f, 0.6f);
            lr.endColor = new Color(0f, 1f, 1f, 0.6f);
            lr.startWidth = 0.05f;
            lr.endWidth = 0.05f;
            lr.sortingOrder = 12;
            lr.useWorldSpace = true;

            float y = boardManager.boardOrigin.y + (row * boardManager.cellSize);
            float x = boardManager.boardOrigin.x + (selectedTargetColumn * boardManager.cellSize);

            lr.positionCount = 2;
            lr.SetPosition(0, new Vector3(x, y, 0));
            lr.SetPosition(1, new Vector3(x + boardManager.cellSize, y, 0));
        }

        UpdateColumnSelector();
    }

    void UpdateColumnSelector()
    {
        if (columnSelector == null) return;

        LineRenderer[] lines = columnSelector.GetComponentsInChildren<LineRenderer>();

        for (int i = 0; i < lines.Length; i++)
        {
            float y = boardManager.boardOrigin.y + (i * boardManager.cellSize);
            float x = boardManager.boardOrigin.x + (selectedTargetColumn * boardManager.cellSize);

            lines[i].SetPosition(0, new Vector3(x, y, 0));
            lines[i].SetPosition(1, new Vector3(x + boardManager.cellSize, y, 0));
        }
    }

    void ConfirmPieceMove()
    {
        bool moved = boardManager.MovePiece(currentColumn, selectedTargetColumn);

        if (moved)
        {
            Debug.Log($"Pieza movida de columna {currentColumn} a {selectedTargetColumn}");
            move++;
            moveCheck = true;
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