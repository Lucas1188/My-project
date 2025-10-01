using UnityEngine;
public interface IScreenSpacePropeties
{
    public void SetAlpha(float value);
    public void SetColor(Color color);
    public void OverrideTransform(Vector3 newPosition);
}