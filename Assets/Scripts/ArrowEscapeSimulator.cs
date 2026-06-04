using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jiantou.ArrowEscape
{
    public sealed class ArrowEscapeSimulator
    {
        private readonly Dictionary<string, ArrowUnitState> _units = new Dictionary<string, ArrowUnitState>();

        public ArrowEscapeSimulator(LevelData level)
        {
            Level = level;

            for (var index = 0; index < level.units.Length; index++)
            {
                var unitData = level.units[index];
                var direction = ParseDirection(unitData.direction);
                var color = ParseColor(unitData.color, index);
                var head = new Vector2Int(unitData.head.x, unitData.head.y);
                var tail = new List<Vector2Int>();

                if (unitData.tail != null)
                {
                    for (var tailIndex = 0; tailIndex < unitData.tail.Length; tailIndex++)
                    {
                        var cell = unitData.tail[tailIndex];
                        tail.Add(new Vector2Int(cell.x, cell.y));
                    }
                }

                _units[unitData.id] = new ArrowUnitState(unitData.id, color, direction, head, tail);
            }
        }

        public LevelData Level { get; }
        public int Width => Level.width;
        public int Height => Level.height;

        public IEnumerable<ArrowUnitState> ActiveUnits()
        {
            foreach (var unit in _units.Values)
            {
                if (!unit.IsRemoved)
                {
                    yield return unit;
                }
            }
        }

        public bool TryGetUnit(string id, out ArrowUnitState unit)
        {
            if (_units.TryGetValue(id, out unit) && !unit.IsRemoved)
            {
                return true;
            }

            unit = null;
            return false;
        }

        public bool CanEscape(string id)
        {
            if (!TryGetUnit(id, out var unit))
            {
                return false;
            }

            var direction = ToVector(unit.Direction);
            var occupied = BuildOccupancy(unit.Id);
            var probe = unit.Head + direction;

            while (IsInside(probe))
            {
                if (occupied.Contains(probe))
                {
                    return false;
                }

                probe += direction;
            }

            return true;
        }

        public int TravelStepsToFullyExit(string id)
        {
            if (!TryGetUnit(id, out var unit))
            {
                return 0;
            }

            var longest = 0;

            foreach (var cell in unit.OccupiedCells())
            {
                longest = Math.Max(longest, StepsUntilOutside(cell, unit.Direction));
            }

            return longest;
        }

        public void RemoveUnit(string id)
        {
            if (TryGetUnit(id, out var unit))
            {
                unit.IsRemoved = true;
            }
        }

        public bool IsComplete()
        {
            foreach (var unit in _units.Values)
            {
                if (!unit.IsRemoved)
                {
                    return false;
                }
            }

            return true;
        }

        public static Vector2Int ToVector(Direction4 direction)
        {
            switch (direction)
            {
                case Direction4.Up:
                    return Vector2Int.up;
                case Direction4.Down:
                    return Vector2Int.down;
                case Direction4.Left:
                    return Vector2Int.left;
                default:
                    return Vector2Int.right;
            }
        }

        private HashSet<Vector2Int> BuildOccupancy(string ignoredUnitId)
        {
            var occupied = new HashSet<Vector2Int>();

            foreach (var pair in _units)
            {
                var unit = pair.Value;
                if (unit.IsRemoved || unit.Id == ignoredUnitId)
                {
                    continue;
                }

                foreach (var cell in unit.OccupiedCells())
                {
                    occupied.Add(cell);
                }
            }

            return occupied;
        }

        private bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
        }

        private int StepsUntilOutside(Vector2Int cell, Direction4 direction)
        {
            switch (direction)
            {
                case Direction4.Up:
                    return Height - cell.y;
                case Direction4.Down:
                    return cell.y + 1;
                case Direction4.Left:
                    return cell.x + 1;
                default:
                    return Width - cell.x;
            }
        }

        private static Direction4 ParseDirection(string direction)
        {
            switch ((direction ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "up":
                    return Direction4.Up;
                case "down":
                    return Direction4.Down;
                case "left":
                    return Direction4.Left;
                default:
                    return Direction4.Right;
            }
        }

        private static Color ParseColor(string colorText, int index)
        {
            if (!string.IsNullOrWhiteSpace(colorText) && ColorUtility.TryParseHtmlString(colorText, out var parsed))
            {
                return parsed;
            }

            var palette = new[]
            {
                new Color(0.93f, 0.43f, 0.26f),
                new Color(0.17f, 0.60f, 0.83f),
                new Color(0.33f, 0.71f, 0.35f),
                new Color(0.95f, 0.76f, 0.22f),
                new Color(0.57f, 0.45f, 0.82f),
                new Color(0.91f, 0.39f, 0.62f)
            };

            return palette[index % palette.Length];
        }
    }
}
