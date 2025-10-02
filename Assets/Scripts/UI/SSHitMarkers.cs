using UnityEngine;
using UnityEngine.UI;
#nullable enable
public class SSHitMarkers : MonoBehaviour, IScreenSpacePropeties, IPoolable
{
    private PoolingManager? _poolingManager;
    private int _poolid = -1;
    public PoolingManager poolingManager { get => _poolingManager!; set => _poolingManager = value; }
    public int pool_id { get => _poolid; set => _poolid = value; }
    public bool start_enabled { get => false; set => _ = value; }
    private Vector3 currentSpeed;
    private Image[] imageLayers;
    void Start()
    {
        imageLayers = GetComponentsInChildren<Image>();
    }
    public string GetInstanceType()
    {
        return nameof(SSHitMarkers);
    }

    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity)
    {
        this.gameObject.transform.position = world_coord;
        currentSpeed = initial_velocity;
    }

    public void OnAllocate(object? initialParams)
    {
        this.gameObject.SetActive(true);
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
    }

    public void SetAlpha(float value)
    {
        if (imageLayers == null) return;
        foreach (var i in imageLayers)
        {
            var c = i.color;
            c.a = value;
            i.color = c;
        }
    }

    public void SetColor(Color color)
    {
        throw new System.NotImplementedException();
    }
    public void SetParams()
    {
        
    }
    public void Update()
    {

    }
}