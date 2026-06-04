using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jiantou.ArrowEscape
{
    public sealed class ArrowEscapeGame : MonoBehaviour
    {
        private const float CellSize = 1f;

        private readonly Dictionary<string, ArrowEscapeUnitView> _views = new Dictionary<string, ArrowEscapeUnitView>();

        private LevelPackData _levelPack;
        private ArrowEscapeSimulator _simulator;
        private Camera _mainCamera;
        private Transform _boardRoot;
        private Transform _unitRoot;
        private Sprite _sprite;
        private Font _font;
        private int _currentLevelIndex;
        private int _mistakes;
        private int _successfulMoves;
        private bool _inputLocked;

        private Text _titleText;
        private Text _subtitleText;
        private Text _statsText;
        private GameObject _victoryPanel;
        private Text _victoryText;
        private Button _nextButton;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _font = LoadBuiltinFont();
            _sprite = CreateSprite();
            EnsureCamera();
            EnsureBoardRoots();
            EnsureEventSystem();
            BuildUi();
            LoadLevelPack();
            LoadLevel(0);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartLevel();
            }

            if (Input.GetKeyDown(KeyCode.N) && _victoryPanel.activeSelf)
            {
                NextLevel();
            }

            if (Input.GetMouseButtonDown(0))
            {
                TryHandleBoardClick();
            }
        }

        public void TrySelectUnit(string unitId)
        {
            if (_inputLocked)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (!_simulator.TryGetUnit(unitId, out _))
            {
                return;
            }

            if (_simulator.CanEscape(unitId))
            {
                StartCoroutine(ResolveSuccess(unitId));
                return;
            }

            _mistakes++;
            RefreshUi();

            if (_views.TryGetValue(unitId, out var view))
            {
                StartCoroutine(view.FlashInvalid());
            }
        }

        public void RestartLevel()
        {
            LoadLevel(_currentLevelIndex);
        }

        public void NextLevel()
        {
            var next = _currentLevelIndex + 1;
            if (next >= _levelPack.levels.Length)
            {
                next = 0;
            }

            LoadLevel(next);
        }

        private void LoadLevelPack()
        {
            _levelPack = ArrowEscapeLevelPackFactory.Create();
        }

        private void LoadLevel(int levelIndex)
        {
            if (_levelPack == null || _levelPack.levels == null || _levelPack.levels.Length == 0)
            {
                return;
            }

            _currentLevelIndex = Mathf.Clamp(levelIndex, 0, _levelPack.levels.Length - 1);
            _simulator = new ArrowEscapeSimulator(_levelPack.levels[_currentLevelIndex]);
            _mistakes = 0;
            _successfulMoves = 0;
            _inputLocked = false;
            _victoryPanel.SetActive(false);
            ClearBoard();
            BuildBoard();
            RefreshUi();
            FrameBoard();
        }

        private IEnumerator ResolveSuccess(string unitId)
        {
            _inputLocked = true;
            _successfulMoves++;
            RefreshUi();

            if (!_simulator.TryGetUnit(unitId, out var unit))
            {
                _inputLocked = false;
                yield break;
            }

            _simulator.RemoveUnit(unitId);

            if (_views.TryGetValue(unitId, out var view))
            {
                yield return view.AnimateExit(_simulator.Width, _simulator.Height);
                _views.Remove(unitId);
                Destroy(view.gameObject);
            }

            if (_simulator.IsComplete())
            {
                ShowVictory();
            }
            else
            {
                _inputLocked = false;
                RefreshUi();
            }
        }

        private void ShowVictory()
        {
            _inputLocked = true;
            RefreshUi();
            _victoryPanel.SetActive(true);

            var lastLevel = _currentLevelIndex >= _levelPack.levels.Length - 1;
            _victoryText.text = lastLevel ? "Pack Cleared" : "Level Cleared";
            var buttonLabel = _nextButton.GetComponentInChildren<Text>();
            buttonLabel.text = lastLevel ? "Replay Pack" : "Next Level";
        }

        private void EnsureCamera()
        {
            _mainCamera = Camera.main;

            if (_mainCamera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                _mainCamera = cameraObject.AddComponent<Camera>();
                _mainCamera.orthographic = true;
            }

            _mainCamera.orthographic = true;
            _mainCamera.clearFlags = CameraClearFlags.SolidColor;
            _mainCamera.backgroundColor = new Color(0.95f, 0.91f, 0.84f);
            _mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        }

        private void EnsureBoardRoots()
        {
            _boardRoot = new GameObject("BoardRoot").transform;
            _boardRoot.SetParent(transform, false);

            _unitRoot = new GameObject("UnitRoot").transform;
            _unitRoot.SetParent(transform, false);
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private void BuildUi()
        {
            var canvasObject = new GameObject("Canvas");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            var topPanel = CreatePanel("TopPanel", canvasObject.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), 130f);
            _titleText = CreateText("Title", topPanel.transform, 42, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -24f), new Vector2(920f, 60f));
            _subtitleText = CreateText("Subtitle", topPanel.transform, 24, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -74f), new Vector2(1100f, 50f));
            _statsText = CreateText("Stats", topPanel.transform, 24, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -34f), new Vector2(700f, 60f));

            var bottomPanel = CreatePanel("BottomPanel", canvasObject.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), 130f);
            bottomPanel.GetComponent<RectTransform>().sizeDelta = new Vector2(460f, 90f);
            bottomPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 36f);

            CreateButton("RestartButton", bottomPanel.transform, "Restart", new Vector2(-110f, 0f), RestartLevel);
            CreateButton("HintButton", bottomPanel.transform, "Next Level", new Vector2(110f, 0f), NextLevel);

            _victoryPanel = CreatePanel("VictoryPanel", canvasObject.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), 0f);
            var victoryRect = _victoryPanel.GetComponent<RectTransform>();
            victoryRect.sizeDelta = new Vector2(520f, 260f);
            victoryRect.anchoredPosition = new Vector2(0f, 0f);
            _victoryPanel.GetComponent<Image>().color = new Color(0.10f, 0.15f, 0.20f, 0.85f);

            _victoryText = CreateText("VictoryText", _victoryPanel.transform, 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 48f), new Vector2(400f, 60f));
            _nextButton = CreateButton("NextButton", _victoryPanel.transform, "Next Level", new Vector2(0f, -54f), NextLevel);
            _victoryPanel.SetActive(false);
        }

        private void BuildBoard()
        {
            var level = _simulator.Level;

            for (var x = 0; x < level.width; x++)
            {
                for (var y = 0; y < level.height; y++)
                {
                    var tile = new GameObject("Tile_" + x + "_" + y);
                    tile.transform.SetParent(_boardRoot, false);
                    tile.transform.position = GridToWorld(new Vector2Int(x, y));
                    tile.transform.localScale = Vector3.one * 0.92f;

                    var renderer = tile.AddComponent<SpriteRenderer>();
                    renderer.sprite = _sprite;
                    renderer.sortingOrder = 0;
                    renderer.color = ((x + y) % 2 == 0)
                        ? new Color(0.91f, 0.85f, 0.75f)
                        : new Color(0.88f, 0.81f, 0.70f);
                }
            }

            foreach (var unit in _simulator.ActiveUnits())
            {
                var unitObject = new GameObject("UnitView_" + unit.Id);
                unitObject.transform.SetParent(_unitRoot, false);
                var view = unitObject.AddComponent<ArrowEscapeUnitView>();
                view.Build(unit, _sprite, CellSize, GridToWorld);
                _views[unit.Id] = view;
            }
        }

        private void ClearBoard()
        {
            _views.Clear();

            if (_boardRoot != null)
            {
                for (var index = _boardRoot.childCount - 1; index >= 0; index--)
                {
                    Destroy(_boardRoot.GetChild(index).gameObject);
                }
            }

            if (_unitRoot != null)
            {
                for (var index = _unitRoot.childCount - 1; index >= 0; index--)
                {
                    Destroy(_unitRoot.GetChild(index).gameObject);
                }
            }
        }

        private void RefreshUi()
        {
            var level = _simulator.Level;
            _titleText.text = "Arrow Escape  " + (_currentLevelIndex + 1) + "/" + _levelPack.levels.Length + "  " + level.title;
            _subtitleText.text = level.hint;
            _statsText.text = "Par " + level.optimalSteps + "  Escapes " + _successfulMoves + "  Errors " + _mistakes;
        }

        private void TryHandleBoardClick()
        {
            if (_inputLocked)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            var mousePosition = Input.mousePosition;
            var world = _mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -_mainCamera.transform.position.z));
            world.z = 0f;

            foreach (var pair in _views)
            {
                if (pair.Value != null && pair.Value.ContainsWorldPoint(world))
                {
                    TrySelectUnit(pair.Key);
                    return;
                }
            }
        }

        private void FrameBoard()
        {
            var width = _simulator.Width;
            var height = _simulator.Height;
            var aspect = Mathf.Max(1f, _mainCamera.aspect);
            var verticalFit = (height * 0.5f) + 2.3f;
            var horizontalFit = ((width * 0.5f) + 1.6f) / aspect;
            _mainCamera.transform.position = new Vector3(0f, 0f, -10f);
            _mainCamera.orthographicSize = Mathf.Max(5.4f, Mathf.Max(verticalFit, horizontalFit));
        }

        private Vector3 GridToWorld(Vector2Int cell)
        {
            var xOffset = -(_simulator.Width - 1) * 0.5f;
            var yOffset = -(_simulator.Height - 1) * 0.5f;
            return new Vector3(xOffset + cell.x * CellSize, yOffset + cell.y * CellSize, 0f);
        }

        private GameObject CreatePanel(
            string label,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            float height)
        {
            var panel = new GameObject(label);
            panel.transform.SetParent(parent, false);

            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(0f, height);

            var image = panel.AddComponent<Image>();
            image.color = new Color(0.12f, 0.16f, 0.19f, 0.80f);
            return panel;
        }

        private Text CreateText(
            string label,
            Transform parent,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            var textObject = new GameObject(label);
            textObject.transform.SetParent(parent, false);

            var rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var text = textObject.AddComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            return text;
        }

        private Button CreateButton(string label, Transform parent, string text, Vector2 anchoredPosition, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = new GameObject(label);
            buttonObject.transform.SetParent(parent, false);

            var rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(180f, 52f);

            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.95f, 0.62f, 0.21f, 1f);

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var textObject = new GameObject("Label");
            textObject.transform.SetParent(buttonObject.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var labelText = textObject.AddComponent<Text>();
            labelText.font = _font;
            labelText.fontSize = 24;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = new Color(0.16f, 0.12f, 0.08f);
            labelText.text = text;

            return button;
        }

        private static Sprite CreateSprite()
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }

        private static Font LoadBuiltinFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }
}
