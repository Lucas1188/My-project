using System.Collections;
using UnityEngine;
#nullable enable
public class HandgunAudioSource : MonoBehaviour,IPoolable
{
    private AudioSource audioSource;
    private PoolingManager? _poolingManager;
    private int _poolid = -1;
    public PoolingManager poolingManager { get => _poolingManager!; set => _poolingManager = value; }
    public int pool_id { get => _poolid; set => _poolid = value; }
    public bool start_enabled { get => false; set => _=value; }
    public void Play()
    {
        audioSource.Play();
        StartCoroutine(DespawnWhenDone(audioSource, this));
    }
    private IEnumerator DespawnWhenDone(AudioSource ac, IPoolable po)
    {
        yield return new WaitWhile(() => ac.isPlaying);
        po.poolingManager.Despawn(po.pool_id);
    }
    public string GetInstanceType()
    {
        return nameof(HandgunAudioSource);
    }

    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity)
    {
        this.gameObject.transform.position = world_coord;
    }

    public void OnAllocate(object? initialParams)
    {
        //Debug.Log("Gunfire");
        gameObject.SetActive(true);
    }

    public void OnRelease()
    {
        //Debug.Log("GUnWater");
        gameObject.SetActive(false);
    }

    public void ResetToReady()
    {
        
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
