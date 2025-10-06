using TMPro;
using UnityEngine;
#nullable enable
public class SSHitMarkers : MonoBehaviour, IScreenSpacePropeties, IPoolable
{
    private PoolingManager? _poolingManager;
    private int _poolid = -1;
    public PoolingManager poolingManager { get => _poolingManager!; set => _poolingManager = value; }
    public int pool_id { get => _poolid; set => _poolid = value; }
    public bool start_enabled { get => false; set => _ = value; }
    private Vector3 currentSpeed;
    private Vector3 currentWorldPos;
    private TextMeshProUGUI tmp;
    private RectTransform? rectTransform;
    private SSHitMarkersParams? _params;
    private float _lastStateTime;
    private enum SSHitMarkersStates
    {
        FadeIn,
        Visible,
        FadeOut
    }
    private SSHitMarkersStates _currentState;
    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }
    public string GetInstanceType()
    {
        return nameof(SSHitMarkers);
    }

    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity)
    {
        if (rectTransform != null)
        {
            rectTransform.localPosition = Camera.main.WorldToScreenPoint(world_coord);
        }
    }

    public void OnAllocate(object? initialParams)
    {
        this.gameObject.SetActive(true);
        if (initialParams == null) return;
        _params = (SSHitMarkersParams)initialParams;
        if (_params == null)
        {
            Expire();
            return;
        }
        Start();
        SetColor(_params.textColor);
        SetAlpha(0);
        tmp.SetText(_params.value);
        _lastStateTime = Time.time;
        _currentState = SSHitMarkersStates.FadeIn;
        currentSpeed = _params.Speed;
        currentWorldPos = _params.followObject!.transform.position + (Vector3)_params.Offset;
        currentWorldPos.z = 0;
        //Debug.Log("Hit:" + currentWorldPos + " " + currentSpeed);
    }

    public void OnRelease()
    {
        this.gameObject.SetActive(false);
    }

    public void OverrideTransform(Vector3 newPosition)
    {
        this.gameObject.transform.position = newPosition;
    }

    public void ResetToReady()
    {
        this.gameObject.transform.position = Vector3.zero;
        this._params = null;
    }

    public void SetAlpha(float value)
    {
        var c = tmp.color;
        c.a = value;
        tmp.color = c;
    }

    public void SetColor(Color color)
    {
        tmp.color = color;
    }
    public void Update()
    {
        var _cTime = Time.time - _lastStateTime;
        currentWorldPos += Time.deltaTime * currentSpeed;
        var screenPt = Camera.main.WorldToScreenPoint(currentWorldPos);
        rectTransform!.position = screenPt; 
//        Debug.LogWarning("Hit Rect: " + rectTransform.position + " " +tmp.color);
        if (_currentState == SSHitMarkersStates.FadeIn)
        {
            SetAlpha(Mathf.Clamp01(_cTime / _params!.fadeInTime));
            if (_cTime >= _params!.fadeInTime)
            {
                _lastStateTime = Time.time;
                _currentState = SSHitMarkersStates.Visible;
            }
            return;
        }
        if (_currentState == SSHitMarkersStates.Visible)
        {
            
            if (_cTime >= _params!.activeTime)
            {
                _lastStateTime = Time.time;
                _currentState = SSHitMarkersStates.FadeOut;
            }
            return;
        }
        if (_currentState == SSHitMarkersStates.FadeOut)
        {
            SetAlpha(1-Mathf.Clamp01(_cTime / _params!.fadeOutTime));
            if (_cTime >= _params!.fadeOutTime)
            {
                Expire();
            }
            return;
        }
    }
    private void Expire()
    {
        poolingManager.Despawn(pool_id);
    }
    public class SSHitMarkersParams
    {
        public string value = string.Empty;
        public GameObject? followObject;
        public Vector2 Offset = Vector2.zero;
        public Vector2 Speed = Vector2.up;
        public int fontSize = 24;
        public float activeTime = 1f;
        public float fadeInTime = 0.15f;
        public float fadeOutTime = 0.15f;
        public float scaleDrift = 0.1f;
        public Color textColor = Color.white;
    }
}