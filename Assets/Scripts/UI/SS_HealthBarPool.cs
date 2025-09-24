using UnityEngine;

public class SS_HealthBarPool : Singleton<SS_HealthBarPool>
{
    private PoolingManager poolingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        poolingManager = this.gameObject.GetComponent<PoolingManager>();
        if (poolingManager == null) this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    public SSFloatingHealthBar SpawnHealthBar(GameObject gameObject, Vector3 Offset, HealthAttribute healthAndAttributes)
    {
        if (gameObject == null) Debug.Log("No GO");
        if (poolingManager == null) Debug.Log("Where is Pooling manager?");
        var go = poolingManager.Spawn(gameObject.transform.position + Offset, Vector3.zero).GetComponent<SSFloatingHealthBar>();
        go.Health = healthAndAttributes;
        go.GoTransform = gameObject.transform;
        go.Offset = Offset;
        return go;
    }
    public void DespawnHealthBar(SSFloatingHealthBar healthBar)
    {
        var ipoolable = healthBar.GetComponent<IPoolable>();
        if (ipoolable != null)
        {
            poolingManager.Despawn(ipoolable.pool_id);
        }
    }
}
