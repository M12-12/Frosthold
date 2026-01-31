using System.Collections.Generic;
using UnityEngine;

public class MatchDetector : MonoBehaviour
{
    [Header("References")]
    public BoardManager boardManager;

    [Header("Match Settings")]
    public int exactMatchLength = 3; // CAMBIADO: Solo matches de exactamente 3
    public int maxCascadeIterations = 10;

    public int attack, shield;

    // Estructuras para almacenar matches detectados
    private HashSet<Piece> verticalMatches = new HashSet<Piece>();
    private HashSet<Piece> horizontalMatches = new HashSet<Piece>();

    // Procesar cascada de matches
    public void ProcessMatchCascade()
    {
        int iterations = 0;

        while (iterations < maxCascadeIterations)
        {
            bool foundAnyMatch = false;

            // PASO 1: Detectar y procesar SOLO matches verticales
            bool foundVertical = ProcessVerticalMatches();
            if (foundVertical)
            {
                foundAnyMatch = true;
                Debug.Log($"Cascada iteración {iterations + 1} - Verticales procesados");
            }

            // PASO 2: Detectar y procesar SOLO matches horizontales
            bool foundHorizontal = ProcessHorizontalMatches();
            if (foundHorizontal)
            {
                foundAnyMatch = true;
                Debug.Log($"Cascada iteración {iterations + 1} - Horizontales procesados");
            }

            // Si no se encontró ningún match, terminar
            if (!foundAnyMatch)
            {
                break;
            }

            iterations++;
        }

        if (iterations >= maxCascadeIterations)
        {
            Debug.LogWarning("Se alcanzó el límite de iteraciones de cascada");
        }

        Debug.Log($"Cascada finalizada en {iterations} iteraciones. Attack: {attack}, Shield: {shield}");
    }

    // Procesar SOLO matches verticales
    private bool ProcessVerticalMatches()
    {
        verticalMatches.Clear();
        DetectVerticalMatches();

        if (verticalMatches.Count == 0)
            return false;

        // Eliminar piezas del match vertical
        List<Piece> toDelete = new List<Piece>(verticalMatches);

        foreach (Piece piece in toDelete)
        {
            if (piece.pieceType != PieceType.Wall)
            {
                Debug.Log($"Pieza en ({piece.columnIndex}, {piece.rowIndex}) eliminada por match vertical");
                boardManager.DeletePieceAt(piece.columnIndex, piece.rowIndex);
            }
        }

        // Aplicar gravedad
        boardManager.UpdateAllPiecePositions();

        return true;
    }

    // Procesar SOLO matches horizontales
    private bool ProcessHorizontalMatches()
    {
        horizontalMatches.Clear();
        DetectHorizontalMatches();

        if (horizontalMatches.Count == 0)
            return false;

        // Convertir piezas a muros
        List<Piece> toConvert = new List<Piece>(horizontalMatches);

        foreach (Piece piece in toConvert)
        {
            if (piece.pieceType != PieceType.Wall)
            {
                Debug.Log($"Pieza en ({piece.columnIndex}, {piece.rowIndex}) convertida a muro");
                piece.ConvertToWall();
                boardManager.MoveWallToBottom(piece);
            }
        }

        // Aplicar gravedad
        boardManager.UpdateAllPiecePositions();

        return true;
    }

    // Detectar matches verticales EXACTAMENTE DE 3 PIEZAS
    void DetectVerticalMatches()
    {
        for (int col = 0; col < boardManager.boardWidth; col++)
        {
            List<Piece> column = boardManager.GetColumn(col);
            if (column == null || column.Count < exactMatchLength) continue;

            int startIndex = 0;
            while (startIndex < column.Count)
            {
                Piece startPiece = column[startIndex];

                // Los muros no participan en matches
                if (startPiece.pieceType == PieceType.Wall)
                {
                    startIndex++;
                    continue;
                }

                // Buscar secuencia del mismo tipo
                int matchLength = 1;
                for (int i = startIndex + 1; i < column.Count; i++)
                {
                    if (column[i].pieceType == startPiece.pieceType &&
                        column[i].pieceType != PieceType.Wall)
                    {
                        matchLength++;
                    }
                    else
                    {
                        break;
                    }
                }

                // CRÍTICO: Solo aceptar EXACTAMENTE 3 piezas
                if (matchLength == exactMatchLength)
                {
                    // Añadir solo las 3 primeras piezas del match
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        verticalMatches.Add(column[i]);
                    }

                    attack++;
                    Debug.Log($"Match vertical de {exactMatchLength} piezas en columna {col}. Ataque total: {attack}");

                    // Avanzar solo 3 posiciones para buscar el siguiente match
                    startIndex += exactMatchLength;
                }
                else if (matchLength > exactMatchLength)
                {
                    // Si hay más de 3, tomar solo las 3 primeras y seguir buscando
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        verticalMatches.Add(column[i]);
                    }

                    attack++;
                    Debug.Log($"Match vertical de {exactMatchLength} piezas (de {matchLength} totales) en columna {col}. Ataque total: {attack}");

                    // Avanzar solo 3 para que pueda detectar el siguiente grupo
                    startIndex += exactMatchLength;
                }
                else
                {
                    // No es match, avanzar una posición
                    startIndex++;
                }
            }
        }
    }

    // Detectar matches horizontales EXACTAMENTE DE 3 PIEZAS
    void DetectHorizontalMatches()
    {
        for (int row = 0; row < boardManager.boardHeight; row++)
        {
            List<Piece> rowPieces = new List<Piece>();

            for (int col = 0; col < boardManager.boardWidth; col++)
            {
                Piece piece = boardManager.GetPieceAt(col, row);
                rowPieces.Add(piece);
            }

            int startIndex = 0;
            while (startIndex < rowPieces.Count)
            {
                Piece startPiece = rowPieces[startIndex];

                // Saltar posiciones vacías o muros
                if (startPiece == null || startPiece.pieceType == PieceType.Wall)
                {
                    startIndex++;
                    continue;
                }

                // Buscar secuencia del mismo tipo
                int matchLength = 1;
                for (int i = startIndex + 1; i < rowPieces.Count; i++)
                {
                    Piece currentPiece = rowPieces[i];
                    if (currentPiece != null &&
                        currentPiece.pieceType == startPiece.pieceType &&
                        currentPiece.pieceType != PieceType.Wall)
                    {
                        matchLength++;
                    }
                    else
                    {
                        break;
                    }
                }

                // CRÍTICO: Solo aceptar EXACTAMENTE 3 piezas
                if (matchLength == exactMatchLength)
                {
                    // Añadir solo las 3 primeras piezas
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        horizontalMatches.Add(rowPieces[i]);
                    }

                    shield++;
                    Debug.Log($"Match horizontal de {exactMatchLength} piezas en fila {row}. Escudo total: {shield}");

                    // Avanzar solo 3 posiciones
                    startIndex += exactMatchLength;
                }
                else if (matchLength > exactMatchLength)
                {
                    // Si hay más de 3, tomar solo las 3 primeras
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        horizontalMatches.Add(rowPieces[i]);
                    }

                    shield++;
                    Debug.Log($"Match horizontal de {exactMatchLength} piezas (de {matchLength} totales) en fila {row}. Escudo total: {shield}");

                    // Avanzar solo 3
                    startIndex += exactMatchLength;
                }
                else
                {
                    // No es match, avanzar una posición
                    startIndex++;
                }
            }
        }
    }

    public bool HasMatches()
    {
        return verticalMatches.Count > 0 || horizontalMatches.Count > 0;
    }
}