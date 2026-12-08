using UnityEngine;

[ExecuteInEditMode]
public class ScreenPlacement : MonoBehaviour
{
    public enum Anchor
    {
        Left = 0,
        Right = 1
    }

    private const string HudCameraTag = "HUDCamera";

    public Anchor m_anchor;
    public float relativePosition;
    [SerializeField] private Vector2 _minimumAspect = new(16.0f, 10.0f);
    [SerializeField] private Vector2 _maximumAspect = new(16.0f, 9.0f);

    public const float DefaultScreenWidth = 1024f;
    public const float DefaultScreenHeight = 768f;
    public const float DefaultScreenHalfWidth = 512f;
    public const float DefaultScreenHalfHeight = 384f;
    public const float DefaultCameraSize = 10f;

    private int _lastScreenWidth;
    private int _lastScreenHeight;
    private float _lastRelativePosition;
    private Anchor _lastAnchor;
    private Vector2 _lastMinAspect;
    private Vector2 _lastMaxAspect;
    private float _lastCamX;
    private float _lastCamOrthoSize;
    private bool _hasHudCam;

    private Camera _cachedHudCamera;

    public static bool IsAspectRatioNarrowerThan(float width, float height)
    {
        if (Screen.height <= 0 || height <= 0f)
        {
            return false;
        }

        return (float)Screen.width / Screen.height < width / height - 0.01f;
    }

    public void Refresh()
    {
        PlaceHorizontal(force: true);
    }

    private void GetClampedViewport(
        int screenWidth,
        int screenHeight,
        out float clampedAspect,
        out float clampedWidth,
        out float clampedHeight)
    {
        if (screenWidth <= 0 || screenHeight <= 0)
        {
            clampedAspect = DefaultScreenWidth / DefaultScreenHeight;
            clampedWidth = DefaultScreenWidth;
            clampedHeight = DefaultScreenHeight;
            return;
        }

        float currentAspect = (float)screenWidth / screenHeight;
        float minAspectVal = _minimumAspect.y > 0f ? _minimumAspect.x / _minimumAspect.y : currentAspect;
        float maxAspectVal = _maximumAspect.y > 0f ? _maximumAspect.x / _maximumAspect.y : currentAspect;
        float clampedMax = Mathf.Max(minAspectVal, maxAspectVal);

        clampedAspect = Mathf.Clamp(currentAspect, minAspectVal, clampedMax);

        float scaleHeight = currentAspect / clampedAspect;
        if (scaleHeight < 1.0f)
        {
            // Letterboxed vertically: full width, scaled height
            clampedWidth = screenWidth;
            clampedHeight = screenHeight * scaleHeight;
        }
        else
        {
            // Pillarboxed horizontally: scaled width, full height
            float scaleWidth = 1.0f / scaleHeight;
            clampedWidth = screenWidth * scaleWidth;
            clampedHeight = screenHeight;
        }
    }

    private Camera ResolveHudCamera()
    {
        if (_cachedHudCamera != null)
        {
            return _cachedHudCamera;
        }

        try
        {
            GameObject hudCameraObj = GameObject.FindWithTag(HudCameraTag);
            if (hudCameraObj != null && hudCameraObj.TryGetComponent(out Camera cam))
            {
                _cachedHudCamera = cam;
            }
        }
        catch (UnityException)
        {
            // Tag not defined in Tag Manager; fall back to defaults safely.
        }

        return _cachedHudCamera;
    }

    private bool HasInputsChanged(Camera hudCam)
    {
        bool hasCam = hudCam != null;
        float camX = hasCam ? hudCam.transform.position.x : 0f;
        float camOrtho = (hasCam && hudCam.orthographic) ? hudCam.orthographicSize : DefaultCameraSize;

        return Screen.width != _lastScreenWidth ||
               Screen.height != _lastScreenHeight ||
               !Mathf.Approximately(relativePosition, _lastRelativePosition) ||
               m_anchor != _lastAnchor ||
               _minimumAspect != _lastMinAspect ||
               _maximumAspect != _lastMaxAspect ||
               hasCam != _hasHudCam ||
               !Mathf.Approximately(camX, _lastCamX) ||
               !Mathf.Approximately(camOrtho, _lastCamOrthoSize);
    }

    private void CacheInputs(Camera hudCam)
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;
        _lastRelativePosition = relativePosition;
        _lastAnchor = m_anchor;
        _lastMinAspect = _minimumAspect;
        _lastMaxAspect = _maximumAspect;
        _hasHudCam = hudCam != null;
        _lastCamX = _hasHudCam ? hudCam.transform.position.x : 0f;
        _lastCamOrthoSize = (_hasHudCam && hudCam.orthographic) ? hudCam.orthographicSize : DefaultCameraSize;
    }

    private void OnEnable()
    {
        _cachedHudCamera = null;
        PlaceHorizontal(force: true);
    }

    private void Start()
    {
        PlaceHorizontal(force: true);
    }

    private void LateUpdate()
    {
        Camera hudCam = ResolveHudCamera();
        if (HasInputsChanged(hudCam))
        {
            PlaceHorizontal(force: true, hudCam: hudCam);
        }
    }

    private void OnValidate()
    {
        PlaceHorizontal(force: true);
    }

    private void PlaceHorizontal(bool force = false, Camera hudCam = null)
    {
        hudCam ??= ResolveHudCamera();
        if (!force && !HasInputsChanged(hudCam))
        {
            return;
        }

        int width = Screen.width > 0 ? Screen.width : (int)DefaultScreenWidth;
        int height = Screen.height > 0 ? Screen.height : (int)DefaultScreenHeight;

        GetClampedViewport(width, height, out float clampedAspect, out float clampedWidth, out float clampedHeight);

        float cameraOffsetX = hudCam != null ? hudCam.transform.position.x : 0f;
        float orthoSize = (hudCam != null && hudCam.orthographic) ? hudCam.orthographicSize : DefaultCameraSize;
        float viewHalfWidth = orthoSize * clampedAspect;

        float heightScale = clampedHeight / DefaultScreenHeight;
        float halfClampedWidth = 0.5f * clampedWidth;

        Vector3 position = transform.position;

        if (m_anchor == Anchor.Left)
        {
            float normalizedX = (-halfClampedWidth + heightScale * relativePosition) / halfClampedWidth;
            position.x = normalizedX * viewHalfWidth + cameraOffsetX;
        }
        else if (m_anchor == Anchor.Right)
        {
            float normalizedX = (halfClampedWidth + heightScale * relativePosition) / halfClampedWidth;
            position.x = normalizedX * viewHalfWidth + cameraOffsetX;
        }

        if (!Mathf.Approximately(transform.position.x, position.x))
        {
            transform.position = position;
        }

        CacheInputs(hudCam);
    }
}