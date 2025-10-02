using UnityEngine;

public interface IPoolable
{
    public PoolingManager poolingManager { get; set; }
    public int pool_id { get; set; }
    public bool start_enabled { get; set; }
    public void OnRelease();
    public void OnAllocate(object initialParams); //Todo: add a delegate here for instances to invoke the return to pool easily
    public void MoveToPoint(Vector3 world_coord, Vector3 initial_velocity);
    public void ResetToReady();
    public string GetInstanceType();
}