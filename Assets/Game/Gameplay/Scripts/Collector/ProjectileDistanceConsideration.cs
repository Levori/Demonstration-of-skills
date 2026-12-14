using UnityEngine;
using UtilityAI;

[CreateAssetMenu(menuName = "UtilityAI/Considerations/ProjectileDistance")]
public class ProjectileDistanceConsideration : Consideration
{
    public override float Evaluate(Context context)
    {
        return context.GetComponent<ProjectileCollector>().TargetUtility;
    }
}
