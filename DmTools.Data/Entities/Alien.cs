using DmTools.Data.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace DmTools.Data.Entities;

public class Alien : BaseEntity
{
	public string? Link { get; set; }
	public string? Name { get; set; }
	public string? Type { get; set; }
	public string? Environment { get; set; }

	// Exact CR. Both null = no CR listed. Whole numbers use denominator 1.
	public int? CrNumerator { get; set; }
	public int? CrDenominator { get; set; }

	// Database-computed, read-only. For ORDER BY and range queries.
	public double? CrValue { get; private set; }

	[NotMapped]
	public string? CrDisplay => CrNumerator is null
		? null
		: CrDenominator == 1
			? CrNumerator.ToString()
			: $"{CrNumerator}/{CrDenominator}";
}
