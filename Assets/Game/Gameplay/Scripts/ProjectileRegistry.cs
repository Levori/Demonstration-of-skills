using System.Collections.Generic;

public interface IProjectileRegistrar
{
    void RegisterLanded(Projectile projectile);
}

public interface IProjectileCollection
{
    IEnumerable<Projectile> GetCollectibleProjectiles();
    bool TryCollect(Projectile projectile);
}

public sealed class ProjectileRegistry : IProjectileRegistrar, IProjectileCollection
{
    private readonly HashSet<Projectile> _landedProjectiles = new();

    public void RegisterLanded(Projectile projectile)
    {
        _landedProjectiles.Add(projectile);
    }

    public IEnumerable<Projectile> GetCollectibleProjectiles()
    {
        foreach (var projectile in _landedProjectiles)
            yield return projectile;
    }

    public bool TryCollect(Projectile projectile)
    {
        return _landedProjectiles.Remove(projectile);
    }
}
