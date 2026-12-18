namespace LoggingWay.Contracts;

// JSON response bodies, snake_case on the wire

public sealed class CharacterInfo
{
    public string Name { get; set; } = string.Empty;
    public string Homeworld { get; set; } = string.Empty;
    public string Datacenter { get; set; } = string.Empty;
    public string PersistentKey { get; set; } = string.Empty;
}

public sealed class EncounterSummary
{
    public long EncounterId { get; set; }
    public uint CfcId { get; set; }
    // Unix seconds
    public long UploadedAt { get; set; }
    public EncounterOutcome Outcome { get; set; }
}

public sealed class EncounterPlayerBreakdown
{
    public string Name { get; set; } = string.Empty;
    public uint JobId { get; set; }
    public long TotalDamage { get; set; }
    public long TotalHealing { get; set; }
    public long TotalHits { get; set; }
    public long TotalCrits { get; set; }
    public long TotalDirectHits { get; set; }
    public float Duration { get; set; }
    public float Dps { get; set; }
    public float Hps { get; set; }
    public float CritRate { get; set; }
    public float DhRate { get; set; }
    public float Pscore { get; set; }
    // 0 means unranked (wipe, or the parse could not be scored)
    public long Rank { get; set; }
    public long TotalRanked { get; set; }
    public long GlobalRank { get; set; }
    public long GlobalTotalRank { get; set; }
}

public sealed class LeaderBoardEntry
{
    public CharacterInfo? Character { get; set; }
    public long Rank { get; set; }
    public float Pscore { get; set; }
    public uint JobId { get; set; }
}

public sealed class GetMyCharactersReply
{
    public List<CharacterInfo> Characters { get; set; } = [];
}

public sealed class GetMyEncountersReply
{
    public List<EncounterSummary> Encounters { get; set; } = [];
}

public sealed class GetEncountersStatsReply
{
    public EncounterPlayerBreakdown PlayerStats { get; set; } = new();
}

public sealed class GetLeaderBoardReply
{
    public List<LeaderBoardEntry> Entries { get; set; } = [];
    public long TotalRanked { get; set; }
}

// Best ranked parse of one of the user's characters on a duty with a job
public sealed class MyRanking
{
    public CharacterInfo? Character { get; set; }
    public uint CfcId { get; set; }
    public uint JobId { get; set; }
    // Encounter holding the best parse, for encounters/{id}/stats
    public long EncounterId { get; set; }
    public float Pscore { get; set; }
    // Rank is among the same job, global rank among every job on the duty
    public long Rank { get; set; }
    public long TotalRanked { get; set; }
    public long GlobalRank { get; set; }
    public long GlobalTotalRank { get; set; }
}

public sealed class GetMyRankingsReply
{
    public List<MyRanking> Rankings { get; set; } = [];
}

public sealed class NewEncounterReply
{
    public string JobId { get; set; } = string.Empty;
    // Unix seconds
    public long QueuedAt { get; set; }
}

public sealed class PollJobResultReply
{
    public bool Ready { get; set; }
    public long EncounterId { get; set; }
    public long Rank { get; set; }
    public long TotalRanked { get; set; }
    public float Pscore { get; set; }
    public string Error { get; set; } = string.Empty;
}
