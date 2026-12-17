using GmTools.Data.Entities;
using GmTools.Data.Enums;
using GmTools.Repository.Charters.Queries;

namespace GmTools.Core.Charters.Common;

public class CharterCalculator
{
	private readonly Charter charter;

	public CharterCalculator(Charter charter)
	{
		ArgumentNullException.ThrowIfNull(charter);

		this.charter = charter;
	}

	//TODO - Cache results and keep track of if the charter's projects, patron type, or initial focus change
	public Dictionary<CharterTrait, int> GetTraitScores()
	{
		ValidateScoringGraph();

		var scores = Enum.GetValues<CharterTrait>().ToDictionary(t => t, _ => 0);

		var modifiers = charter.PatronType.Adjustments
			.Concat(charter.InitialFocus.Adjustments)
			.Concat(charter.Projects.SelectMany(x => x.ProjectDefinition.TraitBenefits));

		foreach (var modifier in modifiers)
		{
			scores[modifier.Trait] += modifier.Amount;
		}

		foreach (var choice in charter.TraitChoices)
		{
			scores[choice.Trait] += 1;
		}

		return scores;
	}

	public int GetTraitScore(CharterTrait trait) => GetTraitScores()[trait];

	private void ValidateScoringGraph()
	{
		if (charter.PatronType is null)
		{
			throw NotLoaded(nameof(Charter.PatronType));
		}

		if (charter.InitialFocus is null)
		{
			throw NotLoaded(nameof(Charter.InitialFocus));
		}

		if (charter.Projects.Any(p => p.ProjectDefinition is null))
		{
			throw NotLoaded($"{nameof(charter.Projects)}.{nameof(ProjectDefinition)}");
		}
	}

	private static InvalidOperationException NotLoaded(string navigation) =>
		new($"Charter.{navigation} is not loaded. Load the charter with {nameof(CharterQueryExtensions.IncludeScoringGraph)}.");
}
