using System.Collections.Concurrent;
using UnityEngine;

#nullable enable
public class Handgun : MonoBehaviour, IWieldable
{
    [Header("Gun Attributes")]
    public float fireRate;
    public float degreeVariance;
    public int seed;
    public float maxDistance;
    public float gunDamage;
    public LayerMask canDamage;
    public Transform gunPoint;
    private Animator animator;
    private ParticleSystem bulletLine;
    private ParticleSystem bulletCasing;
    private WeaponsController? parentController;
    private bool firing = false;
    private float lastFireTime;
    private float lastTriggerResetTime;
    private bool isTriggerDown = false;
    public bool allowAuto;
    private float fire_interval;
    //We want to do async raycasts later

    public string GetWeaponName()
    {
        return nameof(Handgun);
    }
    private void triggerDown()
    {
        isTriggerDown = true;
    }
    private void triggerRelease()
    {
        lastTriggerResetTime = Time.time;
        isTriggerDown = false;
    }
    private void HandleWeaponActionChanged(WeaponsController.WeaponAction actionStateChanged)
    {
        Debug.Log("Action State Changed");
        switch (actionStateChanged)
        {
            case WeaponsController.WeaponAction.None:
                firing = false;
                break;
            case WeaponsController.WeaponAction.PrimaryFire:
                triggerDown();
                break;
            case WeaponsController.WeaponAction.PrimaryRelease:
                triggerRelease();
                break;
            default:
                firing = false;
                break;
        }
    }
    public void UnWielded(int next, WeaponsController weaponsController)
    {
        parentController = null;
        weaponsController.OnActionStateChanged -= HandleWeaponActionChanged;
    }

    public void Wielded(int previous, WeaponsController weaponsController)
    {
        Debug.Log("Weapons Controller attached");
        parentController = weaponsController;
        weaponsController.OnActionStateChanged += HandleWeaponActionChanged;
    }

    void Awake()
    {
        _raycastHits = new();
        animator = this.gameObject.GetComponent<Animator>();
        bulletLine = this.gameObject.GetComponent<ParticleSystem>();
        bulletCasing = this.gameObject.GetComponentInChildren<ParticleSystem>();
        SetAnimatorToFiringSpeed();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fire_interval = fireRate < float.MinValue ? float.MaxValue : 1 / fireRate;
        SetAnimatorToIdle();
    }
    // Update is called once per frame

    void Update()
    {
        if (isTriggerDown)
        {
            var cur_time = Time.time;
            if (lastFireTime + fire_interval < cur_time)//Fire time has elapsed, we should keep a bank of this since framerate will definately affect this
            {
                if (allowAuto || cur_time - lastTriggerResetTime > fire_interval)
                {
                    if (!firing)
                    {
                        SetAnimatorToFiringSpeed();
                        firing = true;
                    }
                    int total_fires = (int)((cur_time - lastFireTime) / fire_interval);
                    //Schedule raycast?
                    _total_fire += total_fires;
                    lastFireTime = cur_time;
                    return;
                }
            }
        }
        else
        {
            firing = false;
            SetAnimatorToIdle();    
        }
        
    }
    private int _total_fire = 0;
    private ConcurrentQueue<RaycastHit2D> _raycastHits;
    void FixedUpdate()
    {
        if (_total_fire > 0)
        {
            for (int i = _total_fire - 1; i >= 0; i--)
            {
                _raycastHits.Enqueue(Physics2D.Raycast(this.gunPoint.position, Vector2.right * Mathf.Sign(this.transform.lossyScale.x), maxDistance,canDamage));
                _total_fire--;
            }
        }
    }
    private void SetAnimatorToIdle()
    {
        if (animator != null)
        {
            animator.SetBool("firing", false);
        }
        if (bulletLine != null)
        {
            bulletLine.Stop();
        }
        if (bulletCasing != null)
        {
            bulletCasing.Stop();
        }
    }
    private void SetAnimatorToFiringSpeed()
    {
        if (animator != null)
        {
            animator.SetBool("firing", true);
            animator.SetFloat("speed", fireRate * 3);
            //animator.speed = fireRate * animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
            Debug.Log($"Animator set to firing {animator.speed}");
        }
        if (bulletLine != null)
        {
            bulletLine.Play();
        }
        if (bulletCasing != null)
        {
            bulletCasing.Play();
        }
    }
    void LateUpdate()
    {
        while (_raycastHits.TryDequeue(out var result))
        {
            if (result.collider != null)
            {
                var _damageable = result.collider.gameObject.GetComponent<IDamageable>();
                if (_damageable == null) continue;
                _damageable.TakeDamage(new Damage [] {new(){
                    type = DamageType.Basic,
                    value = gunDamage,
                    position_radius = ((Vector3)result.point- this.gunPoint.position).normalized,
                } });
            }
        }
    }
    void OnDestroy()
    {
        _raycastHits.Clear();
    }
}
