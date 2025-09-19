using UnityEngine;

public class Node
{
    public Vector2 position;
    public int gridX, gridY;
    public bool isWalkable;

    public int gCost;
    public int hCost;
    public Node parent;

    public Node(Vector2 pos, int x, int y, bool walkable = true)
    {
        position = pos;
        gridX = x;
        gridY = y;
        isWalkable = walkable;
        gCost = int.MaxValue;
        hCost = 0;
    }

    public int fCost => gCost + hCost;
}
