using MessagePack;

namespace LoggingWay.Contracts;

// Union tags are ClassJob row ids. Timers are in milliseconds, enum-like fields carry the raw value of the Dalamud enum named next to them
[Union(19, typeof(PaladinGauge))]
[Union(20, typeof(MonkGauge))]
[Union(21, typeof(WarriorGauge))]
[Union(22, typeof(DragoonGauge))]
[Union(23, typeof(BardGauge))]
[Union(24, typeof(WhiteMageGauge))]
[Union(25, typeof(BlackMageGauge))]
[Union(27, typeof(SummonerGauge))]
[Union(28, typeof(ScholarGauge))]
[Union(30, typeof(NinjaGauge))]
[Union(31, typeof(MachinistGauge))]
[Union(32, typeof(DarkKnightGauge))]
[Union(33, typeof(AstrologianGauge))]
[Union(34, typeof(SamuraiGauge))]
[Union(35, typeof(RedMageGauge))]
[Union(37, typeof(GunbreakerGauge))]
[Union(38, typeof(DancerGauge))]
[Union(39, typeof(ReaperGauge))]
[Union(40, typeof(SageGauge))]
[Union(41, typeof(ViperGauge))]
[Union(42, typeof(PictomancerGauge))]
public abstract class JobGauge;

[MessagePackObject]
public sealed class PaladinGauge : JobGauge
{
    [Key(0)] public byte OathGauge { get; set; }
}

[MessagePackObject]
public sealed class MonkGauge : JobGauge
{
    [Key(0)] public byte Chakra { get; set; }
    // BeastChakra, always 3 entries
    [Key(1)] public byte[] BeastChakra { get; set; } = [];
    // Nadi flags
    [Key(2)] public byte Nadi { get; set; }
    [Key(3)] public byte OpoOpoFury { get; set; }
    [Key(4)] public byte RaptorFury { get; set; }
    [Key(5)] public byte CoeurlFury { get; set; }
    [Key(6)] public int BlitzTimeRemaining { get; set; }
}

[MessagePackObject]
public sealed class WarriorGauge : JobGauge
{
    [Key(0)] public byte BeastGauge { get; set; }
}

[MessagePackObject]
public sealed class DragoonGauge : JobGauge
{
    [Key(0)] public int LifeOfTheDragonTimer { get; set; }
    [Key(1)] public bool IsLifeOfTheDragonActive { get; set; }
    [Key(2)] public byte EyeCount { get; set; }
    [Key(3)] public byte FirstmindsFocusCount { get; set; }
}

[MessagePackObject]
public sealed class BardGauge : JobGauge
{
    [Key(0)] public int SongTimer { get; set; }
    [Key(1)] public byte Repertoire { get; set; }
    [Key(2)] public byte SoulVoice { get; set; }
    // Song
    [Key(3)] public byte Song { get; set; }
    [Key(4)] public byte LastSong { get; set; }
    // Song, always 3 entries
    [Key(5)] public byte[] Coda { get; set; } = [];
}

[MessagePackObject]
public sealed class WhiteMageGauge : JobGauge
{
    [Key(0)] public int LilyTimer { get; set; }
    [Key(1)] public byte Lily { get; set; }
    [Key(2)] public byte BloodLily { get; set; }
}

[MessagePackObject]
public sealed class BlackMageGauge : JobGauge
{
    [Key(0)] public int EnochianTimer { get; set; }
    [Key(1)] public byte PolyglotStacks { get; set; }
    [Key(2)] public byte UmbralHearts { get; set; }
    [Key(3)] public byte UmbralIceStacks { get; set; }
    [Key(4)] public byte AstralFireStacks { get; set; }
    [Key(5)] public byte AstralSoulStacks { get; set; }
    [Key(6)] public bool IsEnochianActive { get; set; }
    [Key(7)] public bool IsParadoxActive { get; set; }
}

[MessagePackObject]
public sealed class SummonerGauge : JobGauge
{
    [Key(0)] public int SummonTimerRemaining { get; set; }
    [Key(1)] public int AttunementTimerRemaining { get; set; }
    // SummonPet
    [Key(2)] public byte ReturnSummon { get; set; }
    // PetGlam
    [Key(3)] public byte ReturnSummonGlam { get; set; }
    [Key(4)] public byte AttunementCount { get; set; }
    // SummonAttunement
    [Key(5)] public byte AttunementType { get; set; }
    // AetherFlags
    [Key(6)] public byte AetherFlags { get; set; }
    [Key(7)] public byte AetherflowStacks { get; set; }
}

[MessagePackObject]
public sealed class ScholarGauge : JobGauge
{
    [Key(0)] public byte Aetherflow { get; set; }
    [Key(1)] public byte FairyGauge { get; set; }
    [Key(2)] public int SeraphTimer { get; set; }
    // DismissedFairy
    [Key(3)] public byte DismissedFairy { get; set; }
}

[MessagePackObject]
public sealed class NinjaGauge : JobGauge
{
    [Key(0)] public byte Ninki { get; set; }
    [Key(1)] public byte Kazematoi { get; set; }
}

[MessagePackObject]
public sealed class MachinistGauge : JobGauge
{
    [Key(0)] public int OverheatTimeRemaining { get; set; }
    [Key(1)] public int SummonTimeRemaining { get; set; }
    [Key(2)] public byte Heat { get; set; }
    [Key(3)] public byte Battery { get; set; }
    [Key(4)] public byte LastSummonBatteryPower { get; set; }
    [Key(5)] public bool IsOverheated { get; set; }
    [Key(6)] public bool IsRobotActive { get; set; }
}

[MessagePackObject]
public sealed class DarkKnightGauge : JobGauge
{
    [Key(0)] public byte Blood { get; set; }
    [Key(1)] public int DarksideTimeRemaining { get; set; }
    [Key(2)] public int ShadowTimeRemaining { get; set; }
    [Key(3)] public bool HasDarkArts { get; set; }
    // DeliriumStep
    [Key(4)] public byte DeliriumComboStep { get; set; }
}

[MessagePackObject]
public sealed class AstrologianGauge : JobGauge
{
    // CardType
    [Key(0)] public byte[] DrawnCards { get; set; } = [];
    [Key(1)] public byte DrawnCrownCard { get; set; }
    // DrawType
    [Key(2)] public byte ActiveDraw { get; set; }
}

[MessagePackObject]
public sealed class SamuraiGauge : JobGauge
{
    // Kaeshi
    [Key(0)] public byte Kaeshi { get; set; }
    [Key(1)] public byte Kenki { get; set; }
    [Key(2)] public byte MeditationStacks { get; set; }
    // Sen flags
    [Key(3)] public byte Sen { get; set; }
}

[MessagePackObject]
public sealed class RedMageGauge : JobGauge
{
    [Key(0)] public byte WhiteMana { get; set; }
    [Key(1)] public byte BlackMana { get; set; }
    [Key(2)] public byte ManaStacks { get; set; }
}

[MessagePackObject]
public sealed class GunbreakerGauge : JobGauge
{
    [Key(0)] public byte Ammo { get; set; }
    [Key(1)] public int MaxTimerDuration { get; set; }
    [Key(2)] public byte AmmoComboStep { get; set; }
}

[MessagePackObject]
public sealed class DancerGauge : JobGauge
{
    [Key(0)] public byte Feathers { get; set; }
    [Key(1)] public byte Esprit { get; set; }
    [Key(2)] public byte CompletedSteps { get; set; }
    // Action ids, always 4 entries
    [Key(3)] public uint[] Steps { get; set; } = [];
    [Key(4)] public uint NextStep { get; set; }
    [Key(5)] public bool IsDancing { get; set; }
}

[MessagePackObject]
public sealed class ReaperGauge : JobGauge
{
    [Key(0)] public byte Soul { get; set; }
    [Key(1)] public byte Shroud { get; set; }
    [Key(2)] public int EnshroudedTimeRemaining { get; set; }
    [Key(3)] public byte LemureShroud { get; set; }
    [Key(4)] public byte VoidShroud { get; set; }
}

[MessagePackObject]
public sealed class SageGauge : JobGauge
{
    [Key(0)] public int AddersgallTimer { get; set; }
    [Key(1)] public byte Addersgall { get; set; }
    [Key(2)] public byte Addersting { get; set; }
    [Key(3)] public bool Eukrasia { get; set; }
}

[MessagePackObject]
public sealed class ViperGauge : JobGauge
{
    [Key(0)] public byte RattlingCoilStacks { get; set; }
    [Key(1)] public byte SerpentOffering { get; set; }
    [Key(2)] public byte AnguineTribute { get; set; }
    // DreadCombo
    [Key(3)] public byte DreadCombo { get; set; }
    // SerpentCombo
    [Key(4)] public byte SerpentCombo { get; set; }
}

[MessagePackObject]
public sealed class PictomancerGauge : JobGauge
{
    [Key(0)] public byte PaletteGauge { get; set; }
    [Key(1)] public byte Paint { get; set; }
    [Key(2)] public bool CreatureMotifDrawn { get; set; }
    [Key(3)] public bool WeaponMotifDrawn { get; set; }
    [Key(4)] public bool LandscapeMotifDrawn { get; set; }
    [Key(5)] public bool MooglePortraitReady { get; set; }
    [Key(6)] public bool MadeenPortraitReady { get; set; }
    // CreatureFlags
    [Key(7)] public byte CreatureFlags { get; set; }
    // CanvasFlags
    [Key(8)] public byte CanvasFlags { get; set; }
}
