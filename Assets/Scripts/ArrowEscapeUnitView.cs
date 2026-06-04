using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jiantou.ArrowEscape
{
    public sealed class ArrowEscapeUnitView : MonoBehaviour
    {
        private const float OutsideAlpha = 0.12f;

        private readonly List<Vector2Int> _segmentCells = new List<Vector2Int>();
        private readonly List<SpriteRenderer> _tailRenderers = new List<SpriteRenderer>();
        private SpriteRenderer _headRenderer;
        private SpriteRenderer _headTipRenderer;
        private Color _headColor;
        private Vector3 _headPosition;
        private float _hitRadius;
        private System.Func<Vector2Int, Vector3> _gridToWorld;
        private float _cellSize;

        public string UnitId { get; private set; }
        public Direction4 Direction { get; private set; }

        public void Build(
            ArrowUnitState unit,
            Sprite sprite,
            float cellSize,
            System.Func<Vector2Int, Vector3> gridToWorld)
        {
            UnitId = unit.Id;
            Direction = unit.Direction;
            name = "Unit_" + unit.Id;
            _gridToWorld = gridToWorld;
            _cellSize = cellSize;
            _segmentCells.Clear();
            _segmentCells.Add(unit.Head);

            for (var index = 0; index < unit.Tail.Count; index++)
            {
                _segmentCells.Add(unit.Tail[index]);
            }

            foreach (var cell in unit.Tail)
            {
                var tail = CreateCell("Tail", sprite, new Vector2(cellSize * 0.66f, cellSize * 0.66f), gridToWorld(cell), Darken(unit.Color, 0.18f), 10);
                _tailRenderers.Add(tail);
            }

            _headRenderer = CreateCell("Head", sprite, new Vector2(cellSize * 0.78f, cellSize * 0.78f), gridToWorld(unit.Head), unit.Color, 20);
            _headTipRenderer = CreateCell("HeadTip", sprite, HeadTipScale(cellSize), HeadTipPosition(gridToWorld(unit.Head)), unit.Color, 21);
            _headColor = unit.Color;
            _headPosition = gridToWorld(unit.Head);
            _hitRadius = cellSize * 0.48f;
        }

        public bool ContainsWorldPoint(Vector3 worldPoint)
        {
            return Vector2.Distance(worldPoint, _headPosition) <= _hitRadius;
        }

        public IEnumerator FlashInvalid()
        {
            if (_headRenderer == null)
            {
                yield break;
            }

            var invalidColor = new Color(0.92f, 0.26f, 0.24f);
            _headRenderer.color = invalidColor;
            _headTipRenderer.color = invalidColor;
            transform.localScale = Vector3.one * 1.05f;
            yield return new WaitForSeconds(0.18f);
            _headRenderer.color = _headColor;
            _headTipRenderer.color = _headColor;
            transform.localScale = Vector3.one;
        }

        public IEnumerator AnimateExit(int boardWidth, int boardHeight)
        {
            var stepDirection = ArrowEscapeSimulator.ToVector(Direction);
            var current = new List<Vector2Int>(_segmentCells);

            do
            {
                var next = BuildNextCells(current, stepDirection);
                yield return AnimateStep(current, next, boardWidth, boardHeight);
                current = next;
            }
            while (HasAnyInside(current, boardWidth, boardHeight));

            _segmentCells.Clear();
            _segmentCells.AddRange(current);
            SetAlpha(0f);
        }

        private IEnumerator AnimateStep(List<Vector2Int> fromCells, List<Vector2Int> toCells, int boardWidth, int boardHeight)
        {
            const float stepDuration = 0.12f;
            var elapsed = 0f;

            while (elapsed < stepDuration)
            {
                elapsed += Time.deltaTime;
                var progress = Mathf.Clamp01(elapsed / stepDuration);
                var eased = 1f - Mathf.Pow(1f - progress, 3f);
                UpdateSegmentPositions(fromCells, toCells, eased, boardWidth, boardHeight);
                yield return null;
            }

            UpdateSegmentPositions(toCells, toCells, 1f, boardWidth, boardHeight);
        }

        private void UpdateSegmentPositions(IReadOnlyList<Vector2Int> fromCells, IReadOnlyList<Vector2Int> toCells, float progress, int boardWidth, int boardHeight)
        {
            var headWorld = Vector3.LerpUnclamped(_gridToWorld(fromCells[0]), _gridToWorld(toCells[0]), progress);
            SetHeadWorld(headWorld);
            SetRendererAlpha(_headRenderer, Mathf.Lerp(CellAlpha(fromCells[0], boardWidth, boardHeight), CellAlpha(toCells[0], boardWidth, boardHeight), progress));
            SetRendererAlpha(_headTipRenderer, Mathf.Lerp(CellAlpha(fromCells[0], boardWidth, boardHeight), CellAlpha(toCells[0], boardWidth, boardHeight), progress));

            for (var index = 1; index < toCells.Count; index++)
            {
                var renderer = _tailRenderers[index - 1];
                renderer.transform.position = Vector3.LerpUnclamped(_gridToWorld(fromCells[index]), _gridToWorld(toCells[index]), progress);
                SetRendererAlpha(renderer, Mathf.Lerp(CellAlpha(fromCells[index], boardWidth, boardHeight), CellAlpha(toCells[index], boardWidth, boardHeight), progress));
            }
        }

        private SpriteRenderer CreateCell(string label, Sprite sprite, Vector2 scale, Vector3 position, Color color, int sortingOrder)
        {
            var cell = new GameObject(label);
            cell.transform.SetParent(transform, false);
            cell.transform.position = position;
            cell.transform.localScale = new Vector3(scale.x, scale.y, 1f);

            var renderer = cell.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private List<Vector2Int> BuildNextCells(IReadOnlyList<Vector2Int> source, Vector2Int stepDirection)
        {
            var next = new List<Vector2Int>(source.Count)
            {
                source[0] + stepDirection
            };

            for (var index = 1; index < source.Count; index++)
            {
                next.Add(source[index - 1]);
            }

            return next;
        }

        private bool HasAnyInside(IReadOnlyList<Vector2Int> cells, int boardWidth, int boardHeight)
        {
            for (var index = 0; index < cells.Count; index++)
            {
                if (cells[index].x >= 0 && cells[index].x < boardWidth && cells[index].y >= 0 && cells[index].y < boardHeight)
                {
                    return true;
                }
            }

            return false;
        }

        private float CellAlpha(Vector2Int cell, int boardWidth, int boardHeight)
        {
            return cell.x >= 0 && cell.x < boardWidth && cell.y >= 0 && cell.y < boardHeight ? 1f : OutsideAlpha;
        }

        private void SetHeadWorld(Vector3 worldPosition)
        {
            _headPosition = worldPosition;
            _headRenderer.transform.position = worldPosition;
            _headTipRenderer.transform.position = HeadTipPosition(worldPosition);
        }

        private void SetAlpha(float alpha)
        {
            for (var index = 0; index < _tailRenderers.Count; index++)
            {
                var color = _tailRenderers[index].color;
                color.a = alpha;
                _tailRenderers[index].color = color;
            }

            if (_headRenderer != null)
            {
                SetRendererAlpha(_headRenderer, alpha);
            }

            if (_headTipRenderer != null)
            {
                SetRendererAlpha(_headTipRenderer, alpha);
            }
        }

        private void SetRendererAlpha(SpriteRenderer renderer, float alpha)
        {
            var color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }

        private Vector2 HeadTipScale(float cellSize)
        {
            return Direction == Direction4.Left || Direction == Direction4.Right
                ? new Vector2(cellSize * 0.26f, cellSize * 0.42f)
                : new Vector2(cellSize * 0.42f, cellSize * 0.26f);
        }

        private Vector3 HeadTipPosition(Vector3 headWorld)
        {
            return headWorld + (Vector3)((Vector2)ArrowEscapeSimulator.ToVector(Direction) * (_cellSize * 0.36f));
        }

        private static Color Darken(Color color, float amount)
        {
            return new Color(
                Mathf.Clamp01(color.r - amount),
                Mathf.Clamp01(color.g - amount),
                Mathf.Clamp01(color.b - amount),
                1f);
        }
    }
}
