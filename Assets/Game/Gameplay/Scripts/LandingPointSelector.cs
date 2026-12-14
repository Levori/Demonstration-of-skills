using UnityEngine;

public sealed class LandingPointSelector
{
    public Vector3 Select(Vector3 center, float radius)
    {
        var target = center + Random.insideUnitSphere * radius;
        target.y = center.y;
        return target;
    }
}
