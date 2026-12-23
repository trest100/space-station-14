using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Backmen.Disease;
using Content.Shared.Backmen.CCVar;
using Content.Shared.Backmen.Disease;
using Robust.Shared.Configuration;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Backmen.Disease;

[TestFixture]
public sealed class DiseaseDisabledTest : GameTest
{
    public override PoolSettings PoolSettings => new()
    {
        Connected = false,
        Dirty = true,
    };

    [Test]
    public async Task TryAddDisease_IsRejectedWhenDiseasesAreDisabledByDefault()
    {
        var protoManager = Server.ResolveDependency<IPrototypeManager>();
        var entMan = Server.ResolveDependency<IEntityManager>();
        var cfg = Server.ResolveDependency<IConfigurationManager>();
        var diseaseSystem = entMan.System<DiseaseSystem>();
        var disease = protoManager.EnumeratePrototypes<DiseasePrototype>().First();

        Assert.That(cfg.GetCVar(CCVars.GameDiseaseEnabled), Is.False);

        EntityUid host = default;
        await Server.WaitAssertion(() =>
        {
            host = entMan.SpawnEntity("MobHuman", MapCoordinates.Nullspace);
            diseaseSystem.TryAddDisease(host, disease.ID);
        });

        await Server.WaitIdleAsync();
        await Server.WaitAssertion(() =>
            {
                var carrier = entMan.GetComponent<DiseaseCarrierComponent>(host);
                Assert.That(carrier.Diseases, Is.Empty,
                    "A disabled disease system must reject game attempts to add a disease.");
                Assert.That(entMan.HasComponent<DiseasedComponent>(host), Is.False);
            });
    }
}
