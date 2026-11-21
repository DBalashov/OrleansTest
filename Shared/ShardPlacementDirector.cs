using Orleans.Runtime.Placement;

namespace Shared;

[GenerateSerializer]
public sealed class ShardPlacementStrategy : PlacementStrategy;

public sealed class ShardPlacementDirector : IPlacementDirector
{
    public Task<SiloAddress> OnAddActivation(PlacementStrategy strategy, PlacementTarget target, IPlacementContext context)
    {
        var silos = context.GetCompatibleSilos(target).OrderBy(s => s).ToArray();
        var hash  = (uint) target.GrainIdentity.GetUniformHashCode();
        return Task.FromResult(silos[hash % (uint) silos.Length]);
    }
}