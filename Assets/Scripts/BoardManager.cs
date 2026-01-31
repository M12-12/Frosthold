using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [Header("Board Settings")]
    public int boardWidth = 6;
    public int boardHeight = 6;
    public float cellSize = 1f;
    public Vector2 boardOrigin = new Vector2(-2.5f, -2.5f);

    [Header("Grid Visualization")]
    public bool showGrid = true;
    public Color gridColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public float gridLineWidth = 0.02f;

    [Header("Piece Prefab")]
    public GameObject piecePrefab;

    [Header("Piece Types for Random Generation")]
    public PieceType[] availablePieceTypes = { PieceType.Knight, PieceType.Archer, PieceType.Mage };

    // Estructura de datos: array de listas (columnas)
    private List<Piece>[] columns;

    // Lista de líneas del grid para visualización en runtime
    private List<GameObject> gridLines = new List<GameObject>();

    void Awake()
    {
        InitializeBoard();
    }

    void Start()
    {
        // Crear visualización del grid
        if (showGrid)
        {
            CreateGridVisualization();
        }
    }

    // Crear líneas visuales del grid
    void CreateGridVisualization()
    {
        // Limpiar líneas anteriores si existen
        foreach (GameObject line in gridLines)
        {
            if (line != null) Destroy(line);
        }
        gridLines.Clear();

        // Líneas verticales
        for (int col = 0; col <= boardWidth; col++)
        {
            GameObject lineObj = new GameObject($"GridLine_Vertical_{col}");
            lineObj.transform.parent = transform;

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = gridColor;
            lr.endColor = gridColor;
            lr.startWidth = gridLineWidth;
            lr.endWidth = gridLineWidth;
            lr.sortingOrder = -1;

            Vector3 start = new Vector3(boardOrigin.x + col * cellSize, boardOrigin.y, 0);
            Vector3 end = new Vector3(boardOrigin.x + col * cellSize, boardOrigin.y + boardHeight * cellSize, 0);

            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);

            gridLines.Add(lineObj);
        }

        // Líneas horizontales
        for (int row = 0; row <= boardHeight; row++)
        {
            GameObject lineObj = new GameObject($"GridLine_Horizontal_{row}");
            lineObj.transform.parent = transform;

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            //lr.material = new Material(Shader.find("Sprites/Default"));
            lr.startColor = gridColor;
            lr.endColor = gridColor;
            lr.startWidth = gridLineWidth;
            lr.endWidth = gridLineWidth;
            lr.sortingOrder = -1;

            Vector3 start = new Vector3(boardOrigin.x, boardOrigin.y + row * cellSize, 0);
            Vector3 end = new Vector3(boardOrigin.x + boardWidth * cellSize, boardOrigin.y + row * cellSize, 0);

            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);

            gridLines.Add(lineObj);
        }

        Debug.Log("Grid visualizado con LineRenderer");
    }

    // Inicializar tablero
    void InitializeBoard()
    {
        columns = new List<Piece>[boardWidth];
        for (int i = 0; i < boardWidth; i++)
        {
            columns[i] = new List<Piece>();
        }
    }

    // Generar tablero inicial con piezas aleatorias
    public void GenerateInitialBoard()
    {
        for (int col = 0; col < boardWidth; col++)
        {
            // Generar entre 3 y 5 piezas por columna
            int piecesInColumn = Random.Range(3, 5);

            for (int row = 0; row < piecesInColumn; row++)
            {
                PieceType randomType = availablePieceTypes[Random.Range(0, availablePieceTypes.Length)];
                CreatePiece(randomType, col, row);
            }
        }

        UpdateAllPiecePositions();
    }

    public void ClearBoard()
    {
        if (columns == null) return;

        for (int col = 0; col < columns.Length; col++)
        {
            for (int i = columns[col].Count - 1; i >= 0; i--)
            {
                Piece piece = columns[col][i];
                if (piece != null)
                {
                    piece.DestroyPiece();
                }
            }
            columns[col].Clear();
        }

        Debug.Log("Tablero limpiado");
    }

    // Crear una pieza en una posición lógica
    private Piece CreatePiece(PieceType type, int column, int row)
    {
        if (piecePrefab == null)
        {
            Debug.LogError("Piece Prefab no asignado en BoardManager");
            return null;
        }

        GameObject pieceObj = Instantiate(piecePrefab, transform);
        Piece piece = pieceObj.GetComponent<Piece>();

        if (piece == null)
        {
            Debug.LogError("El prefab no tiene componente Piece");
            Destroy(pieceObj);
            return null;
        }

        piece.Initialize(type, column, row);
        columns[column].Add(piece);

        return piece;
    }

    // Recalcular posiciones de todas las piezas (gravedad ascendente)
    public void UpdateAllPiecePositions()
    {
        for (int col = 0; col < boardWidth; col++)
        {
            RecalculateColumnUpwards(col);
        }
    }

    // Recalcular una columna específica (gravedad ascendente)
    private void RecalculateColumnUpwards(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= boardWidth) return;

        List<Piece> column = columns[columnIndex];

        for (int row = 0; row < column.Count; row++)
        {
            Piece piece = column[row];
            piece.UpdateBoardPosition(columnIndex, row);

            // Calcular posición visual CENTRADA en la celda
            Vector3 worldPos = GetWorldPositionCentered(columnIndex, row);
            piece.transform.position = worldPos;
        }
    }

    // NUEVO: Convertir posición lógica a posición mundial CENTRADA
    public Vector3 GetWorldPositionCentered(int column, int row)
    {
        // Centrar la pieza sumando la mitad del tamaño de celda
        float x = boardOrigin.x + (column * cellSize) + (cellSize * 0.5f);
        float y = boardOrigin.y + (row * cellSize) + (cellSize * 0.5f);
        return new Vector3(x, y, 0);
    }

    // Mantener el método original para compatibilidad (esquina inferior izquierda)
    public Vector3 GetWorldPosition(int column, int row)
    {
        float x = boardOrigin.x + (column * cellSize);
        float y = boardOrigin.y + (row * cellSize);
        return new Vector3(x, y, 0);
    }

    // Obtener pieza en posición lógica
    public Piece GetPieceAt(int column, int row)
    {
        if (column < 0 || column >= boardWidth) return null;
        if (row < 0 || row >= columns[column].Count) return null;

        return columns[column][row];
    }

    // Obtener altura de una columna
    public int GetColumnHeight(int column)
    {
        if (column < 0 || column >= boardWidth) return 0;
        return columns[column].Count;
    }

    // Mover pieza SUPERIOR de una columna a ARRIBA de otra
    public bool MovePiece(int fromColumn, int toColumn)
    {
        if (fromColumn < 0 || fromColumn >= boardWidth) return false;
        if (toColumn < 0 || toColumn >= boardWidth) return false;
        if (columns[fromColumn].Count == 0) return false;

        int topIndex = columns[fromColumn].Count - 1;
        Piece piece = columns[fromColumn][topIndex];

        if (piece.pieceType == PieceType.Wall)
        {
            Debug.Log("Los muros no se pueden mover");
            return false;
        }

        columns[fromColumn].RemoveAt(topIndex);
        columns[toColumn].Add(piece);

        RecalculateColumnUpwards(fromColumn);
        RecalculateColumnUpwards(toColumn);

        return true;
    }

    // Mover un muro al fondo de su columna
    public void MoveWallToBottom(Piece wallPiece)
    {
        if (wallPiece == null || wallPiece.pieceType != PieceType.Wall) return;

        int column = wallPiece.columnIndex;
        if (column < 0 || column >= boardWidth) return;

        columns[column].Remove(wallPiece);
        columns[column].Insert(0, wallPiece);
        RecalculateColumnUpwards(column);

        Debug.Log($"Muro movido al fondo de la columna {column}");
    }

    // Borrar pieza en posición específica
    public bool DeletePieceAt(int column, int row)
    {
        Piece piece = GetPieceAt(column, row);
        if (piece == null) return false;

        if (piece.pieceType == PieceType.Wall)
        {
            Debug.Log("Los muros no se pueden borrar");
            return false;
        }

        columns[column].RemoveAt(row);
        piece.DestroyPiece();
        RecalculateColumnUpwards(column);

        return true;
    }

    // Obtener todas las piezas del tablero
    public List<Piece> GetAllPieces()
    {
        List<Piece> allPieces = new List<Piece>();

        for (int col = 0; col < boardWidth; col++)
        {
            allPieces.AddRange(columns[col]);
        }

        return allPieces;
    }

    // Obtener columna
    public List<Piece> GetColumn(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= boardWidth) return null;
        return columns[columnIndex];
    }

    // Verificar si una posición está vacía
    public bool IsPositionEmpty(int column, int row)
    {
        return GetPieceAt(column, row) == null;
    }

    // Debug: dibujar grid en editor (Gizmos)
    void OnDrawGizmos()
    {
        if (!showGrid) return;

        Gizmos.color = gridColor;

        for (int col = 0; col <= boardWidth; col++)
        {
            Vector3 start = new Vector3(boardOrigin.x + col * cellSize, boardOrigin.y, 0);
            Vector3 end = new Vector3(boardOrigin.x + col * cellSize, boardOrigin.y + boardHeight * cellSize, 0);
            Gizmos.DrawLine(start, end);
        }

        for (int row = 0; row <= boardHeight; row++)
        {
            Vector3 start = new Vector3(boardOrigin.x, boardOrigin.y + row * cellSize, 0);
            Vector3 end = new Vector3(boardOrigin.x + boardWidth * cellSize, boardOrigin.y + row * cellSize, 0);
            Gizmos.DrawLine(start, end);
        }
    }
}