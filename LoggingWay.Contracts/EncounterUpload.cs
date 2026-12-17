using MessagePack;

namespace LoggingWay.Contracts;

// Body of POST encounters. Integer keys and union tags are the wire format: never renumber them, only add new ones,
// and bump CurrentFormatVersion when the meaning of an existing field changes
[MessagePackObject]
public sealed class EncounterUpload
{
    public const int CurrentFormatVersion = 1;
    public const string ContentType = "application/x-msgpack";

    // The body comes from users, so the server must not trust it
    public static readonly MessagePackSerializerOptions SerializerOptions =
        MessagePackSerializerOptions.Standard.WithSecurity(MessagePackSecurity.UntrustedData);

    [Key(0)] public int FormatVersion { get; set; } = CurrentFormatVersion;
    [Key(1)] public EncounterInfo Info { get; set; } = new();
    [Key(2)] public LocalPlayer Player { get; set; } = new();
    // Every actor referenced by an event, keyed by entity id
    [Key(3)] public Actor[] Actors { get; set; } = [];
    // In the order the plugin recorded them, do not re-sort
    [Key(4)] public CombatEvent[] Events { get; set; } = [];
}

public enum EncounterOutcome : byte
{
    Clear = 0,
    Wipe = 1,
}

[MessagePackObject]
public sealed class EncounterInfo
{
    [Key(0)] public string PluginVersion { get; set; } = string.Empty;
    [Key(1)] public string GameVersion { get; set; } = string.Empty;
    [Key(2)] public string ClientLanguage { get; set; } = string.Empty;
    // Wall clock at the start, unix ms. Event times are offsets from this
    [Key(3)] public long StartedAtMs { get; set; }
    [Key(4)] public uint DurationMs { get; set; }
    [Key(5)] public uint TerritoryType { get; set; }
    // 0 when the plugin could not tell, the territory then resolves it
    [Key(6)] public uint CfcId { get; set; }
    [Key(7)] public EncounterOutcome Outcome { get; set; }
}

// The uploader. Only their data is uploaded, other players are reduced to job and level in the actor table
[MessagePackObject]
public sealed class LocalPlayer
{
    [Key(0)] public uint EntityId { get; set; }
    [Key(1)] public ulong ContentId { get; set; }
    [Key(2)] public string Name { get; set; } = string.Empty;
    // World sheet row id
    [Key(3)] public ushort HomeWorld { get; set; }
    [Key(4)] public byte ClassJob { get; set; }
    [Key(5)] public byte Level { get; set; }
    // At the start, later changes come as StatsChanged events
    [Key(6)] public Stats Stats { get; set; } = new();
}

// A record so the plugin can compare snapshots and only send changes
[MessagePackObject]
public sealed record Stats
{
    // Attack power, or attack magic potency for casters
    [Key(0)] public uint AttackPower { get; set; }
    [Key(1)] public uint CriticalHit { get; set; }
    [Key(2)] public uint DirectHit { get; set; }
    [Key(3)] public uint Determination { get; set; }
    [Key(4)] public uint SkillSpeed { get; set; }
    [Key(5)] public uint SpellSpeed { get; set; }
    [Key(6)] public uint Tenacity { get; set; }
    [Key(7)] public uint Piety { get; set; }
    // Physical or magical depending on the job, already including the HQ bonus
    [Key(8)] public uint WeaponDamage { get; set; }
}

[Flags]
public enum ActorFlags : byte
{
    None = 0,
    LocalPlayer = 1,
    Party = 2,
    // Owned by the local player (pets, summons), its damage counts as theirs
    Pet = 4,
    Enemy = 8,
}

[MessagePackObject]
public sealed class Actor
{
    [Key(0)] public uint EntityId { get; set; }
    // Dalamud ObjectKind
    [Key(1)] public byte Kind { get; set; }
    // BNpcBase row for battle npcs
    [Key(2)] public uint BaseId { get; set; }
    // BNpcName row for battle npcs. Players have no name here, only the local player is named (in LocalPlayer)
    [Key(3)] public uint NameId { get; set; }
    [Key(4)] public uint OwnerId { get; set; }
    [Key(5)] public byte ClassJob { get; set; }
    [Key(6)] public byte Level { get; set; }
    [Key(7)] public uint MaxHp { get; set; }
    [Key(8)] public ActorFlags Flags { get; set; }
}
