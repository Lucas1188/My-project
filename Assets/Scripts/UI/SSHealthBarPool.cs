using UnityEngine;

public class SSHealthBarPool : Singleton<SSHealthBarPool>
{
    private PoolingManager poolingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public new void Awake()
    {
        Debug.Log("SSS Pool awake");
        base.Awake();
        poolingManager = this.gameObject.GetComponent<PoolingManager>();
        if (poolingManager == null) this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    public SSFloatingHealthBar SpawnHealthBar(GameObject gameObject, Vector3 Offset, HealthAttribute healthAndAttributes)
    {
        if (gameObject == null) Debug.Log("No GO");
        if (poolingManager == null) return null;
        var go = poolingManager.Spawn(gameObject.transform.position + Offset, Vector3.zero,
            new SSFloatingHealthBar.SSHealthbarParams(healthAndAttributes, gameObject.transform, Offset)
        );
        return go.GetComponent<SSFloatingHealthBar>();
    }
    public void DespawnHealthBar(SSFloatingHealthBar healthBar)
    {
        var ipoolable = healthBar.GetComponent<IPoolable>();
        if (ipoolable != null)
        {
            Debug.Log($"SSHealthbar pooling Despawn {ipoolable.pool_id}");
            poolingManager.Despawn(ipoolable.pool_id);
        }
        else
        {
            Debug.Log($"SSHealthbar pooling failed to despawn since healthbar is null");
        }
    }
}
