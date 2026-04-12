using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveFunction : MonoBehaviour
{
    public Tile[] tileObjects;
    public Cell cellObj;

    public int dimX = 16;
    public int dimY = 8;
    public int dimZ = 16;

    private Cell[,,] gridComponents;
    private int iterations = 0;

    void Awake()
    {
        gridComponents = new Cell[dimX, dimY, dimZ];
        InitializeGrid();
    }

    void Start()
    {
        StartCoroutine(CheckEntropy());
    }

    void InitializeGrid()
    {
        for (int x = 0; x < dimX; x++)
        for (int y = 0; y < dimY; y++)
        for (int z = 0; z < dimZ; z++)
        {
            Cell newCell = Instantiate(cellObj, new Vector3(x, y, z), Quaternion.identity);
            newCell.CreateCell(false, tileObjects);
            newCell.gx = x; newCell.gy = y; newCell.gz = z;
            gridComponents[x, y, z] = newCell;
        }
    }

    IEnumerator CheckEntropy()
    {
        List<Cell> tempGrid = new List<Cell>();

        for (int x = 0; x < dimX; x++)
        for (int y = 0; y < dimY; y++)
        for (int z = 0; z < dimZ; z++)
            if (!gridComponents[x, y, z].collapsed)
                tempGrid.Add(gridComponents[x, y, z]);

        if (tempGrid.Count == 0) yield break;

        tempGrid.Sort((a, b) => a.tileOptions.Length - b.tileOptions.Length);

        int arrLength = tempGrid[0].tileOptions.Length;
        int stopIndex = tempGrid.FindIndex(c => c.tileOptions.Length > arrLength);
        if (stopIndex > 0)
            tempGrid.RemoveRange(stopIndex, tempGrid.Count - stopIndex);

        yield return new WaitForSeconds(0.01f);

        CollapseCell(tempGrid);
    }

    void CollapseCell(List<Cell> tempGrid)
    {
        int randIndex = Random.Range(0, tempGrid.Count);
        Cell cellToCollapse = tempGrid[randIndex];

        cellToCollapse.collapsed = true;

        Tile[] options = cellToCollapse.tileOptions;
        float[] weights = new float[options.Length];
        float totalWeight = 0f;

        for (int i = 0; i < options.Length; i++)
        {
            weights[i] = GetWeight(options[i], cellToCollapse.gy);
            totalWeight += weights[i];
        }

        Tile selectedTile = options[0];
        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;
        for (int i = 0; i < options.Length; i++)
        {
            cumulative += weights[i];
            if (roll <= cumulative)
            {
                selectedTile = options[i];
                break;
            } }

        cellToCollapse.tileOptions = new Tile[] { selectedTile };
        Instantiate(selectedTile, cellToCollapse.transform.position, Quaternion.identity);

        CheckValidity(cellToCollapse.gx, cellToCollapse.gy, cellToCollapse.gz);

        iterations++;
        if (iterations < dimX * dimY * dimZ)
            StartCoroutine(CheckEntropy());
    }

    float GetWeight(Tile tile, int y)
    {
        float t = (float)y / (dimY - 1);

        switch (tile.blockType)
        {
            case BlockType.Stone:
                if (t < 0.25f) return 15f;           
                if (t < 0.45f) return 0.8f;          
                return 0.05f;                         

            case BlockType.Grass:
                return Mathf.Max(0.05f, 25f - Mathf.Abs(t - 0.35f) * 60f);

            case BlockType.Water:
                return Mathf.Max(0.05f, 5f - Mathf.Abs(t - 0.35f) * 60f);

            case BlockType.Air:
                if (t < 0.4f) return 0.05f;
                return Mathf.Lerp(5f, 30f, (t - 0.4f) / 0.6f);

            default:
                return 1f;
        }
    }

    void CheckValidity(int x, int y, int z)
    {
        Cell current = gridComponents[x, y, z];

        if (x > 0) FilterNeighbour(gridComponents[x - 1, y, z],
            current.tileOptions.SelectMany(t => t.leftNeighbours).Distinct().ToArray());

        if (x < dimX - 1) FilterNeighbour(gridComponents[x + 1, y, z],
            current.tileOptions.SelectMany(t => t.rightNeighbours).Distinct().ToArray());

        if (z > 0) FilterNeighbour(gridComponents[x, y, z - 1],
            current.tileOptions.SelectMany(t => t.downNeighbours).Distinct().ToArray());

        if (z < dimZ - 1) FilterNeighbour(gridComponents[x, y, z + 1],
            current.tileOptions.SelectMany(t => t.upNeighbours).Distinct().ToArray());

        if (y > 0) FilterNeighbour(gridComponents[x, y - 1, z],
            current.tileOptions.SelectMany(t => t.belowNeighbours).Distinct().ToArray());

        if (y < dimY - 1) FilterNeighbour(gridComponents[x, y + 1, z],
            current.tileOptions.SelectMany(t => t.aboveNeighbours).Distinct().ToArray());
    }

    void FilterNeighbour(Cell neighbour, Tile[] allowedFromCurrent)
    {
        if (neighbour.collapsed) return;

        var filtered = neighbour.tileOptions
            .Where(opt => allowedFromCurrent.Contains(opt))
            .ToArray();

        neighbour.RecreateCell(filtered);
    }
}