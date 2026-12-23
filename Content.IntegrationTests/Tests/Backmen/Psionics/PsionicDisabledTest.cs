using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Backmen.Psionics;
using Content.Shared.Backmen.Abilities.Psionics;
using Content.Shared.Backmen.CCVar;
using Content.Shared.Backmen.Psionics.Components;
using Content.Shared.EntityTable;
using Robust.Shared.Configuration;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests.Backmen.Psionics;

[TestFixture]
public sealed class PsionicDisabledTest : GameTest
{
    public override PoolSettings PoolSettings => new()
    {
        Connected = false,
        Dirty = true,
    };

    [Test]
    public async Task PsiEventTable_ExcludesDisabledEvents()
    {
        var protoMan = Server.ProtoMan;
        var entityTable = Server.EntMan.System<EntityTableSystem>();

        await Server.WaitAssertion(() =>
        {
            Assert.That(protoMan.TryIndex<EntityTablePrototype>("PsiBackmenEventsTable", out var table), Is.True);

            var spawns = entityTable.GetSpawns(table).Select(x => x.ToString()).ToList();

            Assert.That(spawns, Is.EquivalentTo(new[]
            {
                "GlimmerRandomSentience",
                "GlimmerBreaker",
            }), "Only the two explicitly kept glimmer events should remain in the psi scheduler.");
        });
    }

    [Test]
    public async Task PsionicRolls_AreDisabledByDefault()
    {
        var cfg = Server.ResolveDependency<IConfigurationManager>();
        var entMan = Server.ResolveDependency<IEntityManager>();
        var psionics = entMan.System<PsionicsSystem>();

        Assert.That(cfg.GetCVar(CCVars.PsionicRollsEnabled), Is.False,
            "Random psionic ability rolls must be disabled by default.");

        await Server.WaitAssertion(() =>
        {
            var human = entMan.SpawnEntity("MobHuman", MapCoordinates.Nullspace);
            var potential = entMan.GetComponent<PotentialPsionicComponent>(human);
            potential.Chance = 1f;

            psionics.RollPsionics((human, potential), applyGlimmer: false);

            Assert.That(entMan.HasComponent<PsionicComponent>(human), Is.False,
                "A disabled roll must not grant psionics even at a guaranteed chance.");
        });
    }
}
