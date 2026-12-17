using AutoMapper;
using GmTools.Data.Entities;
using GmTools.Data.Enums;

namespace GmTools.Core.Charters.Models;

public class UserCharterDto
{
	public long Id { get; set; }

	public string Name { get; set; } = null!;
	public string? Notes { get; set; } = null;
	public string Concept { get; set; } = null!;
	public int Unrest { get; set; }
	public int MaxItemLevel { get; set; }
	public int Size { get; set; }

	public int ResourceUnits { get; set; }

	public Dictionary<CharterTrait, int> TraitScores { get; set; } = [];

	private class Mapping : Profile
	{
		public Mapping()
		{
			CreateMap<Charter, UserCharterDto>();
		}
	}
}
