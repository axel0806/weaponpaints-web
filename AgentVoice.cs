using System.Text.Json;
using CounterStrikeSharp.API.Core;

namespace WeaponPaints;

public partial class WeaponPaints
{
	private readonly record struct AgentVoice(ushort CharacterDefIndex, string VoicePrefix, bool HasFemaleVoice)
	{
		internal static AgentVoice Read(CCSPlayerPawn pawn) => new(pawn.CharacterDefIndex, pawn.StrVOPrefix, pawn.HasFemaleVoice);

		internal void Apply(CCSPlayerPawn pawn)
		{
			pawn.CharacterDefIndex = CharacterDefIndex;
			pawn.HasFemaleVoice = HasFemaleVoice;
			if (pawn.StrVOPrefix != VoicePrefix)
				pawn.StrVOPrefix = VoicePrefix;
		}
	}

	private readonly record struct AgentVoiceOverride(IntPtr Pawn, int Team, AgentVoice Original, AgentVoice Applied);

	private static readonly Dictionary<string, AgentVoice> AgentVoices = LoadAgentVoices();
	private static readonly Dictionary<int, AgentVoiceOverride> AppliedAgentVoices = new();

	private static Dictionary<string, AgentVoice> LoadAgentVoices()
	{
		// Model, item definition and voice prefix match items_game.txt in GameTracking-CS2 at bc3f7a3.
		using var data = typeof(WeaponPaints).Assembly.GetManifestResourceStream("WeaponPaints.AgentVoices.json")
			?? throw new InvalidOperationException("Missing agent voice profiles.");
		return JsonSerializer.Deserialize<Dictionary<string, AgentVoice>>(data)
			?? throw new InvalidOperationException("Invalid agent voice profiles.");
	}

	private static void ApplyAgentVoice(int slot, int team, CCSPlayerPawn pawn, AgentVoice original, AgentVoice voice)
	{
		if (AppliedAgentVoices.TryGetValue(slot, out var previous) && previous.Pawn == pawn.Handle && previous.Team == team)
		{
			// A respawn can reset individual native fields while the pawn and model persist.
			original = new AgentVoice(
				original.CharacterDefIndex == previous.Applied.CharacterDefIndex ? previous.Original.CharacterDefIndex : original.CharacterDefIndex,
				original.VoicePrefix == previous.Applied.VoicePrefix ? previous.Original.VoicePrefix : original.VoicePrefix,
				original.HasFemaleVoice == previous.Applied.HasFemaleVoice ? previous.Original.HasFemaleVoice : original.HasFemaleVoice);
		}

		voice.Apply(pawn);
		AppliedAgentVoices[slot] = new AgentVoiceOverride(pawn.Handle, team, original, voice);
	}

	private static void RestoreAgentVoice(int slot, int team, CCSPlayerPawn pawn)
	{
		if (!AppliedAgentVoices.Remove(slot, out var previous) || previous.Pawn != pawn.Handle || previous.Team != team)
			return;

		var current = AgentVoice.Read(pawn);
		new AgentVoice(
			current.CharacterDefIndex == previous.Applied.CharacterDefIndex ? previous.Original.CharacterDefIndex : current.CharacterDefIndex,
			current.VoicePrefix == previous.Applied.VoicePrefix ? previous.Original.VoicePrefix : current.VoicePrefix,
			current.HasFemaleVoice == previous.Applied.HasFemaleVoice ? previous.Original.HasFemaleVoice : current.HasFemaleVoice).Apply(pawn);
	}
}
