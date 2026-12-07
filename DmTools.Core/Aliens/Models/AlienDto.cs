using AutoMapper;
using DmTools.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DmTools.Core.Aliens.Models;

public class AlienDto
{
	public string? Link { get; set; }
	public string? Name { get; set; }
	public string? Type { get; set; }
	public string? Environment { get; set; }

	public int? CrNumerator { get; set; }
	public int? CrDenominator { get; set; }

	public double? CrValue { get; private set; }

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
