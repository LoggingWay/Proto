using MessagePack;

namespace LoggingWay.Contracts;

// Actor fields are entity ids resolved through EncounterUpload.Actors, 0 means none or unknown
[Union(0, typeof(StatsChanged))]
[Union(1, typeof(GaugeChanged))]
[Union(2, typeof(CastStarted))]
[Union(3, typeof(CastInterrupted))]
[Union(4, typeof(ActionUsed))]
[Union(5, typeof(Damage))]
[Union(6, typeof(Heal))]
[Union(7, typeof(Tick))]
[Union(8, typeof(StatusApplied))]
[Union(9, typeof(StatusRemoved))]
[Union(10, typeof(Death))]
[Union(11, typeof(Revived))]
[Union(12, typeof(TargetableChanged))]
[Union(13, typeof(ResourcesChanged))]
public abstract class CombatEvent
{
    // Milliseconds since EncounterInfo.StartedAtMs, from a monotonic clock
    [Key(0)] public uint T { get; set; }
}

// Local player only
[MessagePackObject]
public sealed class StatsChanged : CombatEvent
{
    [Key(1)] public Stats Stats { get; set; } = new();
}

// Local player only. Sent when anything but the countdown timers changes, the timers are included as they were then
[MessagePackObject]
public sealed class GaugeChanged : CombatEvent
{
    [Key(1)] public JobGauge Gauge { get; set; } = null!;
}

public enum ActionKind : byte
{
    None = 0,
    Action = 1,
    // ActionId is then an Item row
    Item = 2,
    EventItem = 3,
    EventAction = 4,
    GeneralAction = 5,
    BuddyAction = 6,
    MainCommand = 7,
    Companion = 8,
    CraftAction = 9,
    PetAction = 11,
    Mount = 13,
    PvpAction = 14,
    FieldMarker = 15,
}

[MessagePackObject]
public sealed class CastStarted : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint ActionId { get; set; }
    [Key(3)] public ActionKind Kind { get; set; }
    [Key(4)] public uint Target { get; set; }
    [Key(5)] public uint CastTimeMs { get; set; }
}

[MessagePackObject]
public sealed class CastInterrupted : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint ActionId { get; set; }
}

// One per resolved action, including actions with no damage or heal (buffs, mitigation, potions).
// The Damage and Heal events it produced share its Seq
[MessagePackObject]
public sealed class ActionUsed : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint ActionId { get; set; }
    [Key(3)] public ActionKind Kind { get; set; }
    // Server global sequence of the action
    [Key(4)] public uint Seq { get; set; }
    // First target, or the animation target when nothing was hit
    [Key(5)] public uint Target { get; set; }
    [Key(6)] public byte TargetCount { get; set; }
}

[Flags]
public enum HitFlags : byte
{
    None = 0,
    Critical = 1,
    DirectHit = 2,
    Parried = 4,
    Blocked = 8,
    Miss = 16,
    // First target of the action, AoE falloff only applies to the others
    MainTarget = 32,
}

public enum DamageType : byte
{
    Unknown = 0,
    Slashing = 1,
    Piercing = 2,
    Blunt = 3,
    Shot = 4,
    Magic = 5,
    Breath = 6,
    Physical = 7,
    LimitBreak = 8,
}

// A status on an actor when a hit landed
[MessagePackObject]
public readonly record struct StatusRef(
    [property: Key(0)] uint StatusId,
    [property: Key(1)] uint Source,
    // Stacks for most statuses
    [property: Key(2)] ushort Param);

[MessagePackObject]
public sealed class Damage : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint Target { get; set; }
    [Key(3)] public uint ActionId { get; set; }
    [Key(4)] public uint Seq { get; set; }
    [Key(5)] public uint Amount { get; set; }
    [Key(6)] public HitFlags Flags { get; set; }
    [Key(7)] public DamageType DamageType { get; set; }
    // Only on the local player's own hits, the buffs and debuffs in effect when the hit landed
    [Key(8)] public StatusRef[]? SourceStatuses { get; set; }
    [Key(9)] public StatusRef[]? TargetStatuses { get; set; }
}

[MessagePackObject]
public sealed class Heal : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint Target { get; set; }
    [Key(3)] public uint ActionId { get; set; }
    [Key(4)] public uint Seq { get; set; }
    [Key(5)] public uint Amount { get; set; }
    // Only Critical is meaningful
    [Key(6)] public HitFlags Flags { get; set; }
}

public enum TickKind : byte
{
    DamageOverTime = 0,
    HealOverTime = 1,
}

[MessagePackObject]
public sealed class Tick : CombatEvent
{
    // Whoever applied the effect, as reported by the game
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint Target { get; set; }
    // 0 when the game merged several effects into one tick
    [Key(3)] public uint StatusId { get; set; }
    [Key(4)] public uint Amount { get; set; }
    [Key(5)] public TickKind Kind { get; set; }
}

// Also sent when a status is refreshed or its stacks change
[MessagePackObject]
public sealed class StatusApplied : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint Target { get; set; }
    [Key(3)] public uint StatusId { get; set; }
    // 0 for statuses without a timer
    [Key(4)] public uint DurationMs { get; set; }
    [Key(5)] public ushort Param { get; set; }
}

[MessagePackObject]
public sealed class StatusRemoved : CombatEvent
{
    [Key(1)] public uint Source { get; set; }
    [Key(2)] public uint Target { get; set; }
    [Key(3)] public uint StatusId { get; set; }
}

[MessagePackObject]
public sealed class Death : CombatEvent
{
    [Key(1)] public uint Target { get; set; }
    // Who dealt the killing blow
    [Key(2)] public uint Source { get; set; }
}

// Local player only
[MessagePackObject]
public sealed class Revived : CombatEvent
{
    [Key(1)] public uint Target { get; set; }
}

// Enemies only, marks phases and downtime. Their state when first seen is not sent, only changes
[MessagePackObject]
public sealed class TargetableChanged : CombatEvent
{
    [Key(1)] public uint Actor { get; set; }
    [Key(2)] public bool Targetable { get; set; }
}

// Local player and enemies, throttled
[MessagePackObject]
public sealed class ResourcesChanged : CombatEvent
{
    [Key(1)] public uint Actor { get; set; }
    [Key(2)] public uint Hp { get; set; }
    [Key(3)] public uint Mp { get; set; }
    [Key(4)] public byte ShieldPercent { get; set; }
}
