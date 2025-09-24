using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[CreateAssetMenu(fileName = "Data", menuName = "Scriptable Objects/HealthAndAttributes", order = 1)]
public class HealthAttribute : ScriptableObject
{
    public float max;
    public float value;
    public string type;
    public float startTime;
    public float endTime;
    public static HealthAttribute GetBasicHealth(List<HealthAttribute> healthAndAttributes)
    {
        return healthAndAttributes.First((a) => a.type == HealthKey);
    }
    public static readonly string HealthKey = "health";
    public static HealthAttribute operator +(HealthAttribute a, HealthAttribute b)
    {
        if (a.type != b.type) return a;
        a.value += b.value;
        a.endTime = Mathf.Max(a.endTime,b.endTime);
        return a;        
    }
}
public interface IHealthAttributes
{
    public HealthAttribute[] ReportHealthAttributes();
    public void TakeHealth(HealthAttribute[] healthAndAttributes);
}