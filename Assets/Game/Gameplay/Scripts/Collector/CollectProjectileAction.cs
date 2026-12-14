using UnityEngine;
using UtilityAI;

[CreateAssetMenu(menuName = "UtilityAI/Actions/CollectProjectile")]
public class CollectProjectileAction : AIAction
{
    public override void Execute(Context context)
    {
        context.GetComponent<ProjectileCollector>().MoveToProjectile();
    }
}
