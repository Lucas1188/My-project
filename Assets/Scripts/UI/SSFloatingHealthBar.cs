using UnityEngine;
using UnityEngine.UI;

public class SSFloatingHealthBar : MonoBehaviour, IPoolable, IScreenSpacePropeties
{
    [Header("Animation properties")]
    public bool useVerticalLerp = false;
    [Range(-0.5f, 0.5f)]
    public float verticalLerpAmount = 0;
    public bool useHorizontalLerp = false;
    [Range(-1f, 1f)]
    public float horizontalLerpAmount = 0;
    [Range(0, 1f)]
    public float lerpAggression;
    public Vector3 lastWorldCoord;
    [Header("UX Properties")]
    public bool useVisibleOnHitOnly = true;
    public AnimationCurve fadeCurve;
    public float totalFadeTime = 2f;
    private Rigidbody2D parentRb;
    private RectTransform rectTransform;
    private Image parentImage;
    private Slider slider;
    [HideInInspector]
    public HealthAttribute Health;
    [HideInInspector]
    public Transform GoTransform;
    [HideInInspector]
    public Vector3 Offset;
    private PoolingManager _poolingManager;
    private int _poolid = -1;
    public PoolingManager poolingManager { get => _poolingManager; set => _poolingManager = value; }
    public int pool_id { get => _poolid; set => _poolid = value; }
    public bool start_enabled { get => false; set => _start_enabled = value; }
    private bool _start_enabled;
    // private float remainingTime = 0f;
    // private float last_health = 0f;
    // private bool fade_started =false;
    public string GetInstanceType()
    {
        return nameof(SSFloatingHealthBar);
    }

    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity)
    {
        if (rectTransform != null)
        {
            rectTransform.position = Camera.main.WorldToScreenPoint(world_coord);
        }
    }

    public void OnAllocate()
    {
        this.gameObject.SetActive(true);
    }

    public void OnRelease()
    {
        this.gameObject.SetActive(false);
    }

    public void ResetToReady()
    {
        //Remove all references
        Health = null;
        GoTransform = null;
        parentRb = null;
        Offset = Vector3.zero;
        // fade_started = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        if (slider == null) slider = GetComponent<Slider>();
        if (useVerticalLerp || useHorizontalLerp)
        {
            parentRb = GoTransform.gameObject.GetComponent<Rigidbody2D>();
            lastWorldCoord = (Vector3)parentRb.position + Offset;
        }
        if (parentImage == null) parentImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (Health != null && GoTransform != null)
        {
            var world_pt = GoTransform.position + Offset;
            if (parentRb != null)
            {
                var linear_vel = parentRb.linearVelocity;
                if (useVerticalLerp)
                {
                    world_pt += Vector3.up * linear_vel.y * verticalLerpAmount;
                }
                if (useHorizontalLerp)
                {
                    world_pt += Vector3.right * linear_vel.x * horizontalLerpAmount;
                }
                world_pt += (world_pt - lastWorldCoord) * lerpAggression;
            }
            rectTransform.position = Camera.main.WorldToScreenPoint(world_pt);
            lastWorldCoord = world_pt;
            slider.value = Health.value / Health.max;
        }
    }

    public void SetAlpha(float value)
    {
        var c = parentImage.color;
        c.a = value;
        parentImage.color = c;
    }

    public void SetColor(Color color)
    {
        throw new System.NotImplementedException();
    }

    public void OverrideTransform(Vector3 newPosition)
    {
        throw new System.NotImplementedException();
    }
    public void Release()
    {
        poolingManager.Despawn(this._poolid);
    }
}
