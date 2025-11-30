using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class DebugConsole : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void AIT_InstallWebConsole(string goName, string methodName);

    [Serializable]
    private sealed class WebConsolePayload
    {
        public string level;
        public string[] args;
        public long ts;
    }
#endif

    [Serializable]
    private sealed class ConsoleEntry
    {
        public string Source;
        public LogType Type;
        public string Message;
        public long Timestamp;
    }

    [Header("Display Settings")]
    [SerializeField] private bool startVisible = false;
    [SerializeField] private int maxEntries = 300;
    [SerializeField] private Vector2 anchorMin = new Vector2(0.02f, 0.05f);
    [SerializeField] private Vector2 anchorMax = new Vector2(0.5f, 0.6f);
    [SerializeField] private int maxRenderedCharacters = 60000;

    private static DebugConsole _instance;
    private readonly List<ConsoleEntry> _entries = new();
    private bool _isVisible;
    private bool _uiBuilt;
    private bool _autoScroll = true;
    private readonly StringBuilder _renderBuffer = new(4096);

    private Canvas _canvas;
    private ScrollRect _scrollRect;
    private TextMeshProUGUI _logText;
    private GameObject _panelRoot;
    private TextMeshProUGUI _toggleButtonLabel;

    private void Awake()
    {
        if (!IsSupportedRuntime())
        {
            Destroy(this);
            return;
        }

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        _isVisible = startVisible;
        BuildUi();
        RefreshLogView();
        ApplyVisibility();
    }

    private void OnEnable()
    {
        Application.logMessageReceived += HandleUnityLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= HandleUnityLog;
    }

    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            AIT_InstallWebConsole(gameObject.name, nameof(ReceiveWebLog));
            AddEntry("[DebugConsole] Web console bridge installed.", LogType.Log, "WEB", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
        catch (Exception ex)
        {
            AddEntry($"[DebugConsole] Failed to install web console bridge: {ex.Message}", LogType.Warning, "WEB", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
#endif
    }

    private void HandleUnityLog(string condition, string stackTrace, LogType type)
    {
        var builder = new StringBuilder(condition ?? string.Empty);

        if (!string.IsNullOrEmpty(stackTrace) && type != LogType.Log)
        {
            builder.AppendLine()
                   .Append(stackTrace);
        }

        AddEntry(builder.ToString(), type, "UNITY", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }

    private void AddEntry(string message, LogType type, string source, long timestamp)
    {
        _entries.Add(new ConsoleEntry
        {
            Message = message,
            Type = type,
            Source = source,
            Timestamp = timestamp,
        });

        if (_entries.Count > maxEntries)
        {
            _entries.RemoveRange(0, _entries.Count - maxEntries);
        }

        RefreshLogView();
    }

    public void Clear()
    {
        _entries.Clear();
        RefreshLogView();
    }

    public void ReceiveWebLog(string payloadJson)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (string.IsNullOrEmpty(payloadJson))
        {
            return;
        }

        try
        {
            var payload = JsonUtility.FromJson<WebConsolePayload>(payloadJson);
            if (payload == null)
            {
                return;
            }

            var args = payload.args != null && payload.args.Length > 0
                ? string.Join(" ", payload.args)
                : string.Empty;

            var level = (payload.level ?? "log").ToLowerInvariant();
            var logType = level switch
            {
                "warn" => LogType.Warning,
                "error" => LogType.Error,
                "debug" => LogType.Log,
                "info" => LogType.Log,
                _ => LogType.Log,
            };

            var prefix = $"[WEB::{level.ToUpperInvariant()}]";
            AddEntry($"{prefix} {args}", logType, "WEB", payload.ts);
        }
        catch (Exception ex)
        {
            AddEntry($"[DebugConsole] Failed to parse web log: {ex.Message}", LogType.Warning, "WEB", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
#endif
    }

    private void BuildUi()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;

        var canvasGo = new GameObject("DebugConsoleCanvas", typeof(RectTransform));
        canvasGo.transform.SetParent(transform, false);
        _canvas = canvasGo.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 5000;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        canvasGo.AddComponent<GraphicRaycaster>();

        var toggleButtonGo = CreateUiObject("ToggleButton", canvasGo.transform);
        var toggleRect = toggleButtonGo.GetComponent<RectTransform>();
        toggleRect.anchorMin = new Vector2(0.02f, 0.92f);
        toggleRect.anchorMax = new Vector2(0.18f, 0.98f);
        toggleRect.offsetMin = Vector2.zero;
        toggleRect.offsetMax = Vector2.zero;
        toggleRect.pivot = new Vector2(0f, 1f);

        var toggleImage = toggleButtonGo.AddComponent<Image>();
        toggleImage.color = new Color(0.13f, 0.18f, 0.3f, 0.95f);

        var toggleButton = toggleButtonGo.AddComponent<Button>();
        toggleButton.targetGraphic = toggleImage;
        toggleButton.onClick.AddListener(ToggleVisibilityViaButton);

        var toggleLabelGo = CreateUiObject("Label", toggleButtonGo.transform);
        var labelRect = toggleLabelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(6f, 4f);
        labelRect.offsetMax = new Vector2(-6f, -4f);

        _toggleButtonLabel = toggleLabelGo.AddComponent<TextMeshProUGUI>();
        _toggleButtonLabel.fontSize = 16f;
        _toggleButtonLabel.fontStyle = FontStyles.Bold;
        _toggleButtonLabel.alignment = TextAlignmentOptions.Center;
        _toggleButtonLabel.color = new Color(0.9f, 0.95f, 1f, 1f);

        var panelGo = CreateUiObject("Panel", canvasGo.transform);
        var panelRect = panelGo.GetComponent<RectTransform>();
        panelRect.anchorMin = anchorMin;
        panelRect.anchorMax = anchorMax;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panelRect.pivot = new Vector2(0f, 0f);

        var panelImage = panelGo.AddComponent<Image>();
        panelImage.color = new Color(0.02f, 0.05f, 0.12f, 0.92f);
        _panelRoot = panelGo;

        var scrollGo = CreateUiObject("LogScroll", panelGo.transform);
        var scrollRectTransform = scrollGo.GetComponent<RectTransform>();
        scrollRectTransform.anchorMin = Vector2.zero;
        scrollRectTransform.anchorMax = Vector2.one;
        scrollRectTransform.offsetMin = new Vector2(12f, 12f);
        scrollRectTransform.offsetMax = new Vector2(-12f, -12f);

        var scrollRect = scrollGo.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.inertia = true;

        var viewportGo = CreateUiObject("Viewport", scrollGo.transform);
        var viewportRect = viewportGo.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;
        viewportGo.AddComponent<RectMask2D>();

        var viewportImage = viewportGo.AddComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.02f);

        var contentGo = CreateUiObject("Content", viewportGo.transform);
        var contentRect = contentGo.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;

        var text = contentGo.AddComponent<TextMeshProUGUI>();
        text.fontSize = 18f;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.color = new Color(0.89f, 0.94f, 1f, 1f);
        text.richText = true;

        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;

        var contentFitter = contentGo.AddComponent<ContentSizeFitter>();
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        _scrollRect = scrollRect;
        _logText = text;
        _scrollRect.onValueChanged.AddListener(OnScrollChanged);
    }

    private void ApplyVisibility()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(_isVisible);
        }

        if (_toggleButtonLabel != null)
        {
            _toggleButtonLabel.text = _isVisible ? "Hide Console" : "Show Console";
        }
    }

    private void RefreshLogView()
    {
        if (_logText == null)
        {
            return;
        }

        _renderBuffer.Clear();

        foreach (var entry in _entries)
        {
            AppendEntry(entry, _renderBuffer);
        }

        TrimRenderBuffer();

        if (_renderBuffer.Length > 0)
        {
            _logText.SetText(_renderBuffer);
        }
        else
        {
            _logText.SetText("<color=#94A3B8>표시할 로그가 없습니다.</color>");
        }

        if (_autoScroll && _scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 0f;
        }
    }

    private void OnScrollChanged(Vector2 position)
    {
        if (_scrollRect == null)
        {
            return;
        }

        _autoScroll = _scrollRect.verticalNormalizedPosition <= 0.05f;
    }

    private void AppendEntry(ConsoleEntry entry, StringBuilder target)
    {
        var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(entry.Timestamp)
            .ToLocalTime()
            .ToString("HH:mm:ss");

        var color = entry.Type switch
        {
            LogType.Warning => "FACC15",
            LogType.Error => "F87171",
            LogType.Assert => "F87171",
            LogType.Exception => "F87171",
            _ => "E2E8F0",
        };

        target.Append("<color=#")
              .Append(color)
              .Append(">[")
              .Append(timestamp)
              .Append("] [")
              .Append(entry.Source)
              .Append("] ")
              .Append(entry.Message ?? string.Empty)
              .AppendLine("</color>");
    }

    private void TrimRenderBuffer()
    {
        if (_renderBuffer.Length <= maxRenderedCharacters)
        {
            return;
        }

        var removeCount = _renderBuffer.Length - maxRenderedCharacters;
        var trimIndex = removeCount;

        if (trimIndex < _renderBuffer.Length)
        {
            while (trimIndex < _renderBuffer.Length && _renderBuffer[trimIndex] != '\n')
            {
                trimIndex++;
            }

            if (trimIndex < _renderBuffer.Length)
            {
                removeCount = trimIndex + 1;
            }
        }

        _renderBuffer.Remove(0, removeCount);
    }

    private GameObject CreateUiObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private void ToggleVisibilityViaButton()
    {
        _isVisible = !_isVisible;
        ApplyVisibility();
    }

    private static bool IsSupportedRuntime()
    {
#if UNITY_EDITOR
        return true;
#else
        return true;
#endif
    }
}