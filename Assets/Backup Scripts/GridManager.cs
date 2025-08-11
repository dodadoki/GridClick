using UnityEngine;
using System.Collections;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 5;
    public int gridHeight = 5;
    public float cellSize = 1.0f;
    public float cellSpacing = 0.1f;

    [Header("Prefabs")]
    public GameObject cellPrefab;

    // 2D array za èuvanje svih cell-ova
    private EnhancedPuzzleCell[,] grid;

    void Start()
    {
        Debug.Log("GridManager Start() called!");
        CreateGrid();
        Debug.Log("GridManager Start() finished!");
    }

    void CreateGrid()
    {
        Debug.Log(" CreateGrid() started...");
        
        if (cellPrefab == null)
        {
            Debug.LogError("ERROR: cellPrefab is NULL! Grid neæe biti kreiran!");
            return;
        }
        Debug.Log(" cellPrefab is assigned: " + cellPrefab.name);

        grid = new EnhancedPuzzleCell[gridWidth, gridHeight];
        Debug.Log($" Creating {gridWidth}x{gridHeight} grid...");

        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Debug.Log($" Creating cell ({x}, {y})...");
                CreateCell(x, y);
            }
        }
        Debug.Log($" Grid creation finished! Total cells should be: {gridWidth * gridHeight}");
        CenterGrid();
    }
    public void EnsureGridInitialized()
    {
        if (grid == null)
        {
            CreateGrid(); 
            Debug.Log("Grid initialized on demand!");
        }
    }


    void CreateCell(int x, int y)
    {
        Debug.Log($"CreateCell({x}, {y}) started...");
        
        Vector3 position = new Vector3(
            x * (cellSize + cellSpacing),
            y * (cellSize + cellSpacing),
            0
        );
        Debug.Log($" Cell position: {position}");

        
        GameObject cellObject = Instantiate(cellPrefab, position, Quaternion.identity);
        Debug.Log($" Cell object created: {cellObject.name}");

        
        cellObject.transform.SetParent(transform);
        Debug.Log($"Parent set to GridContainer");

        
        SpriteRenderer sr = cellObject.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = cellObject.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd");
            sr.color = Color.white;
            Debug.Log($" Added SpriteRenderer to cell ({x}, {y})");
        }

        
        BoxCollider2D collider = cellObject.GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = cellObject.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(cellSize, cellSize);
            Debug.Log($"BoxCollider2D added");
        }

        
        EnhancedPuzzleCell cell = cellObject.GetComponent<EnhancedPuzzleCell>();
        if (cell != null)
        {
            cell.SetCoordinates(x, y);
            grid[x, y] = cell;
            Debug.Log($" EnhancedPuzzleCell configured for ({x}, {y})");
        }
        else
        {
            Debug.LogError($" EnhancedPuzzleCell component missing on cell ({x}, {y})!");
        }

        
        Debug.Log($"Final cell position: {cellObject.transform.position}");
        Debug.Log($"Cell parent: {cellObject.transform.parent?.name}");
        Debug.Log($" Cell active in hierarchy: {cellObject.activeInHierarchy}");
        Debug.Log($" SpriteRenderer found, sprite: {sr.sprite?.name}");
    }

    void CenterGrid()
    {
        
        float offsetX = (gridWidth - 1) * (cellSize + cellSpacing) * 0.5f;
        float offsetY = (gridHeight - 1) * (cellSize + cellSpacing) * 0.5f;
        transform.position = new Vector3(-offsetX, -offsetY, 0);
    }

    
    public EnhancedPuzzleCell GetCell(int x, int y)
    {
        if (x >= 0 && x < gridWidth && y >= 0 && y < gridHeight)
        {
            return grid[x, y];
        }
        return null;
    }

    
    public void ResetGrid()
    {
        
        if (grid == null)
        {
            Debug.LogWarning("Grid is not initialized yet!");
            return;
        }

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y].ResetCell();
                }
            }
        }
        Debug.Log("Grid reset!");
    }

    
    public bool CheckWinCondition()
    {
        return CheckCrossPattern();
    }

    bool CheckCrossPattern()
    {
        
        int centerX = gridWidth / 2;
        int centerY = gridHeight / 2;
        if (!grid[centerX, centerY].isMarked) return false;
        if (!grid[centerX - 1, centerY].isMarked) return false;
        if (!grid[centerX + 1, centerY].isMarked) return false;
        if (!grid[centerX, centerY - 1].isMarked) return false;
        if (!grid[centerX, centerY + 1].isMarked) return false;
        return true;
    }
}
