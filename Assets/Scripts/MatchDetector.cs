using System.Collections.Generic;
using UnityEngine;

public class MatchDetector : MonoBehaviour
{

    public BoardManager boardManager;

    public int exactMatchLength = 3;
    public int maxCascadeIterations = 10;

    public int attack, shield;

    private HashSet<Piece> verticalMatches = new HashSet<Piece>();
    private HashSet<Piece> horizontalMatches = new HashSet<Piece>();

    
    public void ProcessMatchCascade()
    {
        int iterations = 0;

        while (iterations < maxCascadeIterations)
        {
            bool foundAnyMatch = false;

            bool foundVertical = ProcessVerticalMatches();
            if (foundVertical)
            {
                foundAnyMatch = true;
                Debug.Log($"Cascada iteración {iterations + 1} - Verticales procesados");
            }

            bool foundHorizontal = ProcessHorizontalMatches();
            if (foundHorizontal)
            {
                foundAnyMatch = true;
                Debug.Log($"Cascada iteración {iterations + 1} - Horizontales procesados");
            }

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

    private bool ProcessVerticalMatches()
    {
        verticalMatches.Clear();
        DetectVerticalMatches();

        if (verticalMatches.Count == 0)
            return false;

        List<Piece> toDelete = new List<Piece>(verticalMatches);

        foreach (Piece piece in toDelete)
        {
            if (piece.pieceType != PieceType.Wall)
            {
                Debug.Log($"Pieza en ({piece.columnIndex}, {piece.rowIndex}) eliminada por match vertical");
                boardManager.DeletePieceAtNoSave(piece.columnIndex, piece.rowIndex);
            }
        }

        boardManager.UpdateAllPiecePositions();

        return true;
    }

    private bool ProcessHorizontalMatches()
    {
        horizontalMatches.Clear();
        DetectHorizontalMatches();

        if (horizontalMatches.Count == 0)
            return false;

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

        boardManager.UpdateAllPiecePositions();

        return true;
    }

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

                if (startPiece.pieceType == PieceType.Wall)
                {
                    startIndex++;
                    continue;
                }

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

                if (matchLength == exactMatchLength)
                {
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        verticalMatches.Add(column[i]);
                    }

                    attack++;
                    Debug.Log($"Match vertical de {exactMatchLength} piezas en columna {col}. Ataque total: {attack}");

                    startIndex += exactMatchLength;
                }
                else if (matchLength > exactMatchLength)
                {
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        verticalMatches.Add(column[i]);
                    }

                    attack++;
                    Debug.Log($"Match vertical de {exactMatchLength} piezas (de {matchLength} totales) en columna {col}. Ataque total: {attack}");

                    startIndex += exactMatchLength;
                }
                else
                {
                    startIndex++;
                }
            }
        }
    }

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

                if (startPiece == null || startPiece.pieceType == PieceType.Wall)
                {
                    startIndex++;
                    continue;
                }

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

                if (matchLength == exactMatchLength)
                {
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        horizontalMatches.Add(rowPieces[i]);
                    }

                    shield++;
                    Debug.Log($"Match horizontal de {exactMatchLength} piezas en fila {row}. Escudo total: {shield}");

                    startIndex += exactMatchLength;
                }
                else if (matchLength > exactMatchLength)
                {
                    for (int i = startIndex; i < startIndex + exactMatchLength; i++)
                    {
                        horizontalMatches.Add(rowPieces[i]);
                    }

                    shield++;
                    Debug.Log($"Match horizontal de {exactMatchLength} piezas (de {matchLength} totales) en fila {row}. Escudo total: {shield}");

                    startIndex += exactMatchLength;
                }
                else
                {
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