using System;
using System.Collections.Generic;
using UnityEngine;
#nullable enable

public class Goomba : EnemyBase, IDamageable, IHealthAttributes, IPoolable
{
    [SerializeField]
    private float damage;
    public List<HealthAttribute> healthAndAttributes = new();
    private List<HealthAttribute> _healthAttributes = new();
    private HealthAttribute? _basicHealth;
    private EffectController _effectsController = new();
    [Header("External Effects")]
    [SerializeField]
    private float knockBackAmount;
    [SerializeField]
    private float knockUpAmount;
    [SerializeField]
    private float expectedLockout = 2f;
    private SSFloatingHealthBar? sSFloatingHealthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected new void Start()
    {
        base.Start();
        foreach (var ha in healthAndAttributes)
        {
            _healthAttributes.Add(Instantiate(ha));
        }
        _basicHealth = HealthAttribute.GetBasicHealth(_healthAttributes);
        Debug.Log($"{gameObject.name} spawn health bar");
        sSFloatingHealthBar = SSHealthBarPool.Instance!.SpawnHealthBar(this.gameObject, new Vector3(0, 1), _basicHealth);

        _effectsController.AddEffect(
            nameof(GoombaDeathEffect),
            new GoombaDeathEffect(expectedLockout,
            this,
            new GoombaDeathEffect.GoombaDeathCompleteCallback[]
            {
                () =>
                {
                    _poolingManager!.Despawn(this.pool_id);
                }
            })
        );

        _effectsController.AddEffect(nameof(SSFadeInOutEffect), new SSFadeInOutEffect(0.5f, 2f, 2f, sSFloatingHealthBar));

    }
    protected new void FixedUpdate()
    {
        base.FixedUpdate();
    }
    protected void Update()
    {
        if (_basicHealth!.value <= 0 && _currentState != EnemyState.Die)
        {
            this._currentState = EnemyState.Die;
            Die();
        }
        if (_effectsController != null)
        {
            _effectsController.OnUpdate();
        }
    }
    public new void Die()
    {
        SSHealthBarPool.Instance!.DespawnHealthBar(sSFloatingHealthBar);
        var effect_params = new Vector3(rigidbody2D.linearVelocityX, rigidbody2D.linearVelocityY, rigidbody2D.linearVelocity.magnitude);
        _effectsController.GetEffect(nameof(GoombaDeathEffect)).Start(new Vector3[]
        {
            effect_params,
            new Vector3(5.0f,0,0),
        });

    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        var _dir = this.rigidbody2D.transform.position - coll.transform.position;
        var collision_tag = coll.gameObject.tag;
        var collision_layer = coll.gameObject.layer;
        ContactPoint2D[] contacts = new ContactPoint2D[coll.contactCount];
        if (collision_tag == "Player" && _currentState == EnemyState.Play)
        {
            //Die here if the collision came from above
            var c_count = coll.GetContacts(contacts);
            for (int i = 0; i < c_count; i++)
            {
                Debug.Log("Contacts:" + Vector2.Dot((contacts[i].point - (Vector2)this.transform.position).normalized, Vector2.up).ToString());//Should we directly get the componenet here or go through another manager so we can track stuff?
                                                                                                                                               //Test only to change later on
            }
            var player_rb = coll.gameObject.GetComponent<IDamageable>().TakeDamage(new Damage[] {
                new Damage(){
                    value = damage,
                    type= DamageType.Basic,
                    position_radius = this.rigidbody2D.position
                }
            });
        }
        else if (((1 << collision_layer)& LayerMask.GetMask(new string[] { "Obstacle", "Ground" }))!=0)
        {
            this.dir = Mathf.Sign(_dir.x);// >= 0 ? 1 : -1;
            //Debug.Log($"Goomba Hit something {_dir} {this.rigidbody2D.transform.position} {coll.otherCollider.transform.position}setting dir to {this.dir}");
            this.rigidbody2D.linearVelocityX = this.dir * this.Speed;
        }
    }

    private PoolingManager? _poolingManager;
    private int pool_id = -1;
    [Header("Pooling options")]
    public bool start_enabled = false;

    PoolingManager IPoolable.poolingManager { get => _poolingManager!; set => _poolingManager = value; }
    int IPoolable.pool_id { get => pool_id; set => pool_id = value; }
    bool IPoolable.start_enabled { get => start_enabled; set => start_enabled = value; }

    public HealthAttribute[] ReportHealthAttributes()
    {
        return healthAndAttributes.ToArray();
    }

    public void TakeHealth(HealthAttribute[] healthAndAttributes)
    {
        throw new NotImplementedException();
    }
    private int _OffsetSlot = 0;    
    public Rigidbody2D TakeDamage(Damage[] damages)
    {
        foreach (var damage in damages)
        {
            if (damage.type == DamageType.Basic)
            {
                _basicHealth!.value -= damage.value;
                this.rigidbody2D.AddForce(damage.position_radius * knockBackAmount + Vector3.up * knockUpAmount, ForceMode2D.Impulse);
                var _ssparams = new SSHitMarkers.SSHitMarkersParams();
                _ssparams.followObject = this.rigidbody2D.gameObject;
                _ssparams.Offset = new Vector2(-0.1f + _OffsetSlot*0.1f, 0.1f + _OffsetSlot*0.4f);
                _OffsetSlot++;
                _OffsetSlot %= 5;
                var _randx = UnityEngine.Random.Range(-0.1f,0.1f);
                var _randy = UnityEngine.Random.Range(1.7f,2f);
                _ssparams.Speed = new Vector2(_randx, _randy);
                _ssparams.value = Mathf.RoundToInt(damage.value).ToString();

                SSHitMarkerPool.Instance!.SpawnHitMarker(_ssparams);
            }
            else if (damage.type == DamageType.Blast)
            {
                var blast_pt = (Vector2)damage.position_radius;
                var dist = Vector2.Distance(this.rigidbody2D.position, blast_pt);
                var b_effect = damage.position_radius.z;
                var mag = b_effect > 0 ? dist / b_effect : 1;
                _basicHealth!.value -= damage.value * mag;
            }
        }
        _effectsController.GetEffect(nameof(SSFadeInOutEffect)).Start(null);

        return this.rigidbody2D;
    }

    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity)
    {
        Spawn(world_coord);
        this.rigidbody2D.linearVelocity = initial_velocity;
        Enable();
    }

    public void ResetToReady()
    {
        //Start();
        base.Start();
    }

    public string GetInstanceType()
    {
        return nameof(Goomba);
    }

    public void OnRelease()
    {
        //Debug.Log("Pool manager released this goomba!");
        this.Disable();
    }

    public void OnAllocate(object? goombaSpawnParams)
    {
        //Debug.Log("Pool manager allocated this goomba");
        this.Enable();
    }
    public class GoombaSpawnParams
    {
        
    }
#nullable disable
}
