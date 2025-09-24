using UnityEngine;
public interface IEffect
{
    public bool IsInEffect();
    public void actionInUpdate();
    public void Stop();
    public void Start(Vector3[] values);
}