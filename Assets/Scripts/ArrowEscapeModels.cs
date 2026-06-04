using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jiantou.ArrowEscape
{
    [Serializable]
    public class LevelPackData
    {
        public LevelData[] levels;
    }

    [Serializable]
    public class LevelData
    {
        public string id;
        public string title;
        public string hint;
        public int width;
        public int height;
        public int optimalSteps;
        public ArrowUnitData[] units;
    }

    [Serializable]
    public class ArrowUnitData
    {
        public string id;
        public string color;
        public string direction;
        public GridCellData head;
        public GridCellData[] tail;
    }

    [Serializable]
    public class GridCellData
    {
        public int x;
        public int y;
    }

    public enum Direction4
    {
        Up,
        Down,
        Left,
        Right
    }

    public sealed class ArrowUnitState
    {
        public ArrowUnitState(string id, Color color, Direction4 direction, Vector2Int head, List<Vector2Int> tail)
        {
            Id = id;
            Color = color;
            Direction = direction;
            Head = head;
            Tail = tail;
        }

        public string Id { get; }
        public Color Color { get; }
        public Direction4 Direction { get; }
        public Vector2Int Head { get; }
        public List<Vector2Int> Tail { get; }
        public bool IsRemoved { get; set; }

        public IEnumerable<Vector2Int> OccupiedCells()
        {
            yield return Head;

            for (var index = 0; index < Tail.Count; index++)
            {
                yield return Tail[index];
            }
        }
    }
}
