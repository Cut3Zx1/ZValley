using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps; // thêm để dùng Tilemap

public class Pathfinding : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridSizeX = 50;
    public int gridSizeY = 50;
    public float cellSize = 1f;
    public Vector2 gridOffset;

    [Header("Obstacle")]
    public Tilemap wallTilemap; // gán Tilemap Walls (màu hồng) trong Inspector

    private Node[,] grid;
    private List<Node> lastPath; // lưu lại đường path cuối để vẽ

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPos = new Vector2(x * cellSize, y * cellSize) + gridOffset;

                // chuyển từ world -> cell của Tilemap Walls
                Vector3Int cellPos = wallTilemap.WorldToCell(worldPos);

                // nếu có tile trong Walls => blocked
                bool walkable = !wallTilemap.HasTile(cellPos);

                grid[x, y] = new Node(worldPos, x, y, walkable);
            }
        }
    }

    // ---- A* Pathfinding ----
    public List<Node> FindPath(Vector2 start, Vector2 end)
    {
        Node startNode = GetNodeFromPosition(start);
        Node endNode = GetNodeFromPosition(end);

        if (startNode == null || endNode == null || !endNode.isWalkable) return null;

        List<Node> openList = new List<Node> { startNode };
        HashSet<Node> closedList = new HashSet<Node>();

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, endNode);

        while (openList.Count > 0)
        {
            Node currentNode = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].fCost < currentNode.fCost ||
                    (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            if (currentNode == endNode)
            {
                lastPath = RetracePath(startNode, endNode); // lưu lại để debug vẽ
                return lastPath;
            }

            foreach (Node neighbor in GetNeighbors(currentNode))
            {
                if (!neighbor.isWalkable || closedList.Contains(neighbor)) continue;

                int newCost = currentNode.gCost + GetDistance(currentNode, neighbor);
                if (newCost < neighbor.gCost || !openList.Contains(neighbor))
                {
                    neighbor.gCost = newCost;
                    neighbor.hCost = GetDistance(neighbor, endNode);
                    neighbor.parent = currentNode;

                    if (!openList.Contains(neighbor))
                        openList.Add(neighbor);
                }
            }
        }

        lastPath = null;
        return null; // không tìm thấy đường
    }

    private Node GetNodeFromPosition(Vector2 position)
    {
        float percentX = (position.x - gridOffset.x) / (gridSizeX * cellSize);
        float percentY = (position.y - gridOffset.y) / (gridSizeY * cellSize);

        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);

        if (x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY)
            return grid[x, y];
        return null;
    }

    private int GetDistance(Node a, Node b)
    {
        int dx = Mathf.Abs(a.gridX - b.gridX);
        int dy = Mathf.Abs(a.gridY - b.gridY);

        if (dx > dy)
            return 14 * dy + 10 * (dx - dy);
        return 14 * dx + 10 * (dy - dx);
    }

    private List<Node> GetNeighbors(Node node)
    {
        List<Node> neighbors = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                    neighbors.Add(grid[checkX, checkY]);
            }
        }
        return neighbors;
    }

    private List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node current = endNode;

        while (current != startNode)
        {
            path.Add(current);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }

    // ---- Gizmos hiển thị grid + path ----
    void OnDrawGizmos()
    {
        GenerateGrid();

        if (grid == null) return;

        // vẽ grid
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Node n = grid[x, y];
                Gizmos.color = n.isWalkable ? Color.white : Color.red;
                Gizmos.DrawWireCube(n.position, new Vector3(cellSize * 0.9f, cellSize * 0.9f, 0f));
            }
        }

        // vẽ path cuối cùng tìm được
        if (lastPath != null)
        {
            Gizmos.color = Color.green;
            foreach (Node n in lastPath)
            {
                Gizmos.DrawCube(n.position, new Vector3(cellSize * 0.5f, cellSize * 0.5f, 0f));
            }
        }
    }
}
