using GmTools.Data.Entities;
using GmTools.Data.Enums;

namespace GmTools.Core.Charters.Common;

public class CharterCreationValidator(Charter charter)
{
	private readonly Charter charter = charter ?? throw new ArgumentNullException(nameof(charter));

	private const int FinalizeTraitCount = 2;

	public IReadOnlyList<string> GetErrors()
	{
		ArgumentNullException.ThrowIfNull(charter);

		var errors = new List<string>();

		if (charter.PatronType is null)
		{
			errors.Add("The patron type is not loaded.");
		}
		else
		{
			ValidatePatronFreeChoices(charter, errors);
		}

		ValidateFinalizeChoices(errors);
		ValidateFirstSettlement(errors);

		return errors;
	}

	private static void ValidatePatronFreeChoices(Charter charter, List<string> errors)
	{
		var free = charter.TraitChoices
			.Where(c => c.Step == TraitChoiceStep.PatronFree)
			.ToList();

		int expected = charter.PatronType.FreeTraitIncreases;

		if (free.Count != expected)
		{
			errors.Add($"The {charter.PatronType.Name} patron grants {expected} free trait increase(s) but {free.Count} were chosen.");
		}

		AddDuplicateErrors(free, TraitChoiceStep.PatronFree, errors);

		errors.AddRange(free
			.Where(choice =>
				charter.PatronType.Adjustments.Any(a => a.Trait == choice.Trait && a.Amount > 0))
			.Select(choice => $"The free patron increase cannot repeat the patron's own +1 {choice.Trait}."));
	}

	private void ValidateFinalizeChoices(List<string> errors)
	{
		var finalize = charter.TraitChoices.Where(c => c.Step == TraitChoiceStep.FinalizeTraits).ToList();

		if (finalize.Count != FinalizeTraitCount)
		{
			errors.Add($"Step 4 requires +1 to exactly {FinalizeTraitCount} different traits but {finalize.Count} were chosen.");
		}

		AddDuplicateErrors(finalize, TraitChoiceStep.FinalizeTraits, errors);
	}

	private void ValidateFirstSettlement(List<string> errors)
	{
		int firstCount = charter.Settlements.Count(s => s.IsFirstSettlement);
		if (firstCount != 1)
		{
			errors.Add($"Exactly one settlement must be the first settlement, but {firstCount} are marked.");
		}
	}

	private static void AddDuplicateErrors(List<CharterTraitChoice> choices, TraitChoiceStep step, List<string> errors)
	{
		foreach (var group in choices.GroupBy(c => c.Trait).Where(g => g.Count() > 1))
		{
			errors.Add($"{group.Key} was increased more than once in step {step}.");
		}
	}
}
