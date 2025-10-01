using UnityEngine;
#nullable enable
public class GoombaDeathEffect : IEffect
{
    private bool _dying = false;
    private float _timeToDeath;
    private float _currentTime;
    private Goomba _goomba;
    private Rigidbody2D _rb2d;
    public delegate void GoombaDeathCompleteCallback();
    private GoombaDeathCompleteCallback[]? goombaDeathCompleteCallbacks;
    private Collider2D[]? attachedColliders = new Collider2D[1];
    private RigidbodyConstraints2D originalContraints;
    public GoombaDeathEffect(float timeToDie, Goomba goomba, GoombaDeathCompleteCallback[]? callbacks)
    {
        _timeToDeath = timeToDie;
        _currentTime = timeToDie;
        _goomba = goomba;
        _rb2d = _goomba.GetComponent<Rigidbody2D>();
        goombaDeathCompleteCallbacks = callbacks;
    }
    public void actionInUpdate()
    {
        if (_dying)
        {
            _currentTime -= Time.deltaTime;
            if (_currentTime <= 0f)
            {
                Stop();
                return;
            }
        }
    }
    
    public bool IsInEffect()
    {
        return _dying;
    }
    /// <summary>
    /// Give starting params for the translation effect
    /// Vector3 0 [x,y = direction impulse, z = rotational in degrees per second]
    /// Vector3 1 [x = gravity]
    /// </summary>
    /// <param name="values"></param>
    public void Start(Vector3[] values)
    {
        _dying = true;
        if (values == null || values.Length < 2)
        {
            Stop();
            return;
        }
        originalContraints = _rb2d.constraints;
        _rb2d.constraints = RigidbodyConstraints2D.None;
        _rb2d.GetAttachedColliders(attachedColliders);
        foreach (var ac in attachedColliders!)
        {
            ac.enabled = false;
        }
        _rb2d.AddForce(values[0], ForceMode2D.Force);
        _rb2d.AddTorque(values[0].z, ForceMode2D.Force);
        _rb2d.gravityScale = values[1].x;
    }

    public void Stop()
    {
        _dying = false;
        _rb2d.constraints = originalContraints;
        if (attachedColliders != null)
        {
            foreach (var ac in attachedColliders)
            {
                ac.enabled = true;
            }
            attachedColliders = null;
        }
        _currentTime = _timeToDeath;
        if (goombaDeathCompleteCallbacks != null)
        {
            foreach (var _d in goombaDeathCompleteCallbacks)
            {
                _d();
            }    
        }
    }
}