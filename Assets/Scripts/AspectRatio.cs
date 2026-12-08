using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class AspectRatio : MonoBehaviour
{
    private static AspectRatio _instance;

    [SerializeField] private Vector2 _minimumAspect = new(16.0f, 9.0f);
    [SerializeField] private Vector2 _maximumAspect = new(16.0f, 9.0f);
    [SerializeField] private List<Camera> _cameras = new();
    [SerializeField] private RectTransform[] _uiContainers;

    private Rect _lastSafeArea;
    private int _lastScreenWidth;
    private int _lastScreenHeight;
    private int _clampedWidth;
    private int _clampedHeight;

    public event Action OnLayoutChanged;
    public event Action OnSafeAreaChanged;

    public int ClampedWidth => _clampedWidth;
    public int ClampedHeight => _clampedHeight;

    private void Awake()
    {
        if (Application.isPlaying)
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        RefreshCameras();
        UpdateLayout();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshCameras();
        UpdateLayout();
        OnSafeAreaChanged?.Invoke();
    }

    private void RefreshCameras()
    {
        _cameras ??= new List<Camera>();
        _cameras.Clear();

        Camera[] foundCameras = FindObjectsByType<Camera>();
        for (int i = 0; i < foundCameras.Length; ++i)
        {
            if (foundCameras[i] != null)
            {
                _cameras.Add(foundCameras[i]);
            }
        }
    }

    private void Update()
    {
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
        {
            UpdateLayout();
            OnSafeAreaChanged?.Invoke();
        }
        else if (Screen.safeArea != _lastSafeArea)
        {
            _lastSafeArea = Screen.safeArea;
            OnSafeAreaChanged?.Invoke();
        }
    }

    private void UpdateLayout()
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        if (_lastScreenWidth <= 0 || _lastScreenHeight <= 0)
        {
            return;
        }

        float currentAspect = (float)_lastScreenWidth / _lastScreenHeight;
        float minAspectVal = _minimumAspect.x / _minimumAspect.y;
        float maxAspectVal = _maximumAspect.x / _maximumAspect.y;
        float targetAspect = Mathf.Clamp(currentAspect, minAspectVal, maxAspectVal);
        float scaleHeight = currentAspect / targetAspect;

        Rect targetRect;
        if (scaleHeight < 1.0f)
        {
            targetRect = new(0.0f, (1.0f - scaleHeight) / 2.0f, 1.0f, scaleHeight);
        }
        else
        {
            float scaleWidth = 1.0f / scaleHeight;
            targetRect = new((1.0f - scaleWidth) / 2.0f, 0.0f, scaleWidth, 1.0f);
        }

        if (_cameras != null)
        {
            for (int i = 0; i < _cameras.Count; ++i)
            {
                if (_cameras[i] != null)
                {
                    _cameras[i].rect = targetRect;
                }
            }
        }

        if (_uiContainers != null)
        {
            for (int i = 0; i < _uiContainers.Length; ++i)
            {
                if (_uiContainers[i] != null)
                {
                    _uiContainers[i].anchorMin = targetRect.min;
                    _uiContainers[i].anchorMax = targetRect.max;
                    _uiContainers[i].offsetMin = Vector2.zero;
                    _uiContainers[i].offsetMax = Vector2.zero;
                }
            }
        }

        _lastSafeArea = Screen.safeArea;
        _clampedWidth = Mathf.RoundToInt(targetRect.width * _lastScreenWidth);
        _clampedHeight = Mathf.RoundToInt(targetRect.height * _lastScreenHeight);
        OnLayoutChanged?.Invoke();
    }
}