using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PerformanceMetrics : MonoBehaviour
{
    public static PerformanceMetrics Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TMP_Text _fpsText;
    [SerializeField] private TMP_Text _lowestFpsText;

    [Header("Settings")]
    [SerializeField] private float _updateInterval = 0.1f;
    [SerializeField] private bool _requireDebug = true;
    [SerializeField] private string _hudCameraTag = "HUDCamera";

    [Header("Bottom-Right Stacked World Space Layout")]
    [SerializeField] private float _distanceFromCamera = 0.6f;
    [SerializeField] private float _rightMarginViewport = 0.04f;
    [SerializeField] private float _bottomMarginViewport = 0.04f;
    [SerializeField] private float _verticalSpacingViewport = 0.05f;
    [SerializeField] private bool _lowestOnTop = true;

    private float _frameTimer;
    private int _frameCounter;
    private readonly List<int> _fps = new();
    private int _skipFrames;
    private Camera _hudCamera;
    private Transform _fpsTarget;
    private Transform _lowestFpsTarget;
    private bool _isRecording = false;

    public void Toggle()
    {
        _isRecording = !_isRecording;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!Debug.isDebugBuild && _requireDebug)
        {
            enabled = false;
            SetTextsActive(false);
            return;
        }

        _skipFrames = Mathf.RoundToInt(1.0f / _updateInterval);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (enabled)
        {
            AttachToHudCamera();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!enabled) return;

        AttachToHudCamera();
    }

    private void AttachToHudCamera()
    {
        GameObject cameraObj = GameObject.FindWithTag(_hudCameraTag);
        if (cameraObj == null || !cameraObj.TryGetComponent(out _hudCamera))
        {
            _hudCamera = null;
            _fpsTarget = null;
            _lowestFpsTarget = null;
            return;
        }

        _fpsTarget = PrepareTarget(_fpsText);
        _lowestFpsTarget = PrepareTarget(_lowestFpsText);
        UpdateStackedPositions();
    }

    private Transform PrepareTarget(TMP_Text targetText)
    {
        if (targetText == null) return null;

        // Keep under the persistent PerformanceMetrics object so scene unloads do not destroy it
        targetText.transform.SetParent(transform, worldPositionStays: true);
        return targetText.transform;
    }

    private void ApplyViewportPosition(Transform target, float viewportX, float viewportY, float distance)
    {
        if (target == null || _hudCamera == null) return;

        target.position = _hudCamera.ViewportToWorldPoint(new Vector3(viewportX, viewportY, distance));
        target.rotation = _hudCamera.transform.rotation;
    }

    private void LateUpdate()
    {
        if (_hudCamera == null) return;

        UpdateStackedPositions();
    }

    private void UpdateStackedPositions()
    {
        float safeDistance = Mathf.Clamp(
            _distanceFromCamera,
            _hudCamera.nearClipPlane + 0.05f,
            _hudCamera.farClipPlane - 0.1f
        );

        float rightX = 1.0f - _rightMarginViewport;
        float lowerY = _bottomMarginViewport;
        float upperY = _bottomMarginViewport + _verticalSpacingViewport;

        float fpsY = _lowestOnTop ? lowerY : upperY;
        float lowestY = _lowestOnTop ? upperY : lowerY;

        ApplyViewportPosition(_fpsTarget, rightX, fpsY, safeDistance);
        ApplyViewportPosition(_lowestFpsTarget, rightX, lowestY, safeDistance);
    }

    private void SetTextsActive(bool active)
    {
        if (_fpsText != null) _fpsText.gameObject.SetActive(active);
        if (_lowestFpsText != null) _lowestFpsText.gameObject.SetActive(active);
    }

    private void Update()
    {
        _frameTimer += Time.unscaledDeltaTime;
        _frameCounter++;

        if (_frameTimer >= _updateInterval)
        {
            if (_skipFrames > 0)
            {
                _frameTimer = 0.0f;
                _frameCounter = 0;
                _skipFrames--;
                return;
            }

            _fps.Add(Mathf.RoundToInt(_frameCounter / _frameTimer));
            if (_fps.Count > Mathf.RoundToInt(10.0f / _updateInterval))
            {
                _fps.RemoveAt(0);
            }

            if (_fpsText != null)
            {
                if (_isRecording)
                {
                    _fpsText.SetText("{0}", _fps[^1]);
                }
                else
                {
                    _fpsText.text = "";
                }
            }

            int lowestFps = int.MaxValue;
            for (int i = 0; i < _fps.Count; ++i)
            {
                if (_fps[i] < lowestFps)
                {
                    lowestFps = _fps[i];
                }
            }

            if (_lowestFpsText != null)
            {
                if (_isRecording)
                {
                    _lowestFpsText.SetText("{0}", lowestFps);                    
                }
                else
                {
                    _lowestFpsText.text = "";                   
                }
            }

            _frameTimer = 0.0f;
            _frameCounter = 0;
        }
    }
}