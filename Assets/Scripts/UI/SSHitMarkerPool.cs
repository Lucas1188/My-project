using UnityEngine;

public class SSHitMarkerPool : Singleton<SSHitMarkerPool>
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
    public SSHitMarkers SpawnHitMarker(SSHitMarkers.SSHitMarkersParams sSHitMarkersParams)
    {
        if (gameObject == null) Debug.Log("No GO");
        if (poolingManager == null) return null;
        var go = poolingManager.Spawn(gameObject.transform.position, Vector3.zero,
            sSHitMarkersParams
        );
        return go.GetComponent<SSHitMarkers>();
    }
    public void DespawnHealthBar(SSHitMarkers hitMarker)
    {
        var ipoolable = hitMarker.GetComponent<IPoolable>();
        if (ipoolable != null)
        {
            Debug.Log($"SSHitmarker pooling Despawn {ipoolable.pool_id}");
            poolingManager.Despawn(ipoolable.pool_id);
        }
        else
        {
            Debug.Log($"SSHitmarker pooling failed to despawn since healthbar is null");
        }
    }
}
