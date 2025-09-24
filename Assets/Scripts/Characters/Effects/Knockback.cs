using UnityEngine;

public class KnockBackEffect2D:IEffect
{
    public delegate void DisableMovementDelegate(float timeToDisable);
    public delegate void EnableMovementDelegate();
    
    public KnockBackEffect2D(float force, float time, DisableMovementDelegate disableMovement, EnableMovementDelegate enableMovement, Rigidbody2D rigidbody2D)
    {
        amount = force;
        effectTime = time;
        remainingTime = time;
        this.disableMovement = disableMovement;
        this.enableMovement = enableMovement;
        rb2D = rigidbody2D;
    }
    private float amount;
    private float effectTime;
    private float remainingTime;
    private DisableMovementDelegate disableMovement;
    private EnableMovementDelegate enableMovement;
    private Rigidbody2D rb2D;
    private bool enabled = false;
    public void actionInUpdate()
    {
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0)
        {
            Stop();
        }
    }

    public bool IsInEffect()
    {
        return enabled;
    }

    public void Start(Vector3[] values)
    {
        enabled = true;
        if (enableMovement != null && disableMovement != null)
        {
            disableMovement(effectTime);
        }
        if (rb2D != null && values.Length > 0)
        {
            rb2D.AddForce(values[0]*amount,ForceMode2D.Impulse);
        }
    }

    public void Stop()
    {
        enabled = false;
        if (enableMovement != null && disableMovement != null)
        {
            enableMovement();
        }
        remainingTime = effectTime;
    }
}