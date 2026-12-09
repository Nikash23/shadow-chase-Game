using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder2D : MonoBehaviour
{
    [Header("Сетка (мировые координаты)")]
    [SerializeField] private Vector2 gridOrigin = new Vector2(-8f, -4f);
    [SerializeField] private Vector2Int gridSize = new Vector2Int(32, 16);
    [SerializeField] private float cellSize = 0.5f;
    [SerializeField] private float checkSize = 0.8f;
    [SerializeField] private LayerMask obstacleMask;

    private static readonly Vector2Int[] Dirs =
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    private class Node
    {
        public Vector2Int pos;
        public Node parent;
        public float g, h;
        public float F => g + h;
        public Node(Vector2Int pos, Node parent, float g, float h)
        { this.pos = pos; this.parent = parent; this.g = g; this.h = h; }
    }

    public Vector2Int WorldToCell(Vector2 w) => new Vector2Int(
        Mathf.FloorToInt((w.x - gridOrigin.x) / cellSize),
        Mathf.FloorToInt((w.y - gridOrigin.y) / cellSize));

    public Vector2 CellToWorld(Vector2Int c) =>
        gridOrigin + new Vector2((c.x + 0.5f) * cellSize, (c.y + 0.5f) * cellSize);

    private bool InBounds(Vector2Int c) =>
        c.x >= 0 && c.y >= 0 && c.x < gridSize.x && c.y < gridSize.y;

    private bool IsWalkable(Vector2Int c) =>
        InBounds(c) && Physics2D.OverlapBox(CellToWorld(c), Vector2.one * checkSize, 0f, obstacleMask) == null;

    private float Heuristic(Vector2Int a, Vector2Int b) =>
        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    public List<Vector2> FindPath(Vector2 startWorld, Vector2 targetWorld)
    {
        Vector2Int start = WorldToCell(startWorld);
        Vector2Int target = WorldToCell(targetWorld);
        if (!InBounds(start) || !InBounds(target)) return null;

        var open = new List<Node>();
        var openLookup = new Dictionary<Vector2Int, Node>();
        var closed = new HashSet<Vector2Int>();

        var first = new Node(start, null, 0f, Heuristic(start, target));
        open.Add(first);
        openLookup[start] = first;

        while (open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
                if (open[i].F < open[best].F) best = i;

            Node current = open[best];
            open.RemoveAt(best);
            openLookup.Remove(current.pos);

            if (current.pos == target) return Reconstruct(current);
            closed.Add(current.pos);

            foreach (var dir in Dirs)
            {
                Vector2Int n = current.pos + dir;
                if (closed.Contains(n) || !InBounds(n)) continue;
                if (n != target && !IsWalkable(n)) continue;

                float g = current.g + 1f;
                if (openLookup.TryGetValue(n, out Node existing))
                {
                    if (g < existing.g) { existing.g = g; existing.parent = current; }
                }
                else
                {
                    var node = new Node(n, current, g, Heuristic(n, target));
                    open.Add(node);
                    openLookup[n] = node;
                }
            }
        }
        return null;
    }

    private List<Vector2> Reconstruct(Node end)
    {
        var path = new List<Vector2>();
        for (Node n = end; n.parent != null; n = n.parent)
            path.Add(CellToWorld(n.pos));
        path.Reverse();
        return path;
    }

    private void OnDrawGizmosSelected()
    {
        for (int x = 0; x < gridSize.x; x++)
            for (int y = 0; y < gridSize.y; y++)
            {
                var c = new Vector2Int(x, y);
                Gizmos.color = IsWalkable(c) ? new Color(0f, 1f, 0f, 0.12f) : new Color(1f, 0f, 0f, 0.45f);
                Gizmos.DrawCube(CellToWorld(c), Vector3.one * cellSize * 0.95f);
            }
    }
}