using AutoMapper;
using GmTools.Data.Entities;

namespace GmTools.Core.Aliens.Models;

public class AlienDto
{
	public string? Link { get; set; }
	public string? Name { get; set; }
	public string? Type { get; set; }
	public string? Environment { get; set; }

	public int? CrNumerator { get; set; }
	public int? CrDenominator { get; set; }

	public double? CrValue { get; set; }

	public string? CrDisplay => CrNumerator is null
		? null
		: CrDenominator == 1
			? CrNumerator.ToString()
			: $"{CrNumerator}/{CrDenominator}";

	private class Mapping : Profile
	{
		public Mapping()
		{
			CreateMap<Alien, AlienDto>();
		}
	}
}
