using AutoMapper;
using AutoMapper.QueryableExtensions;
using DmTools.Core.Aliens.Interfaces;
using DmTools.Core.Aliens.Models;
using DmTools.Repository.Aliens.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DmTools.Core.Aliens.Services;

public class GetAliensServices : IGetAliensServices
{
	private readonly IMapper mapper;
	private readonly IGetAliensQueries getAliensQueries;

	public GetAliensServices(IMapper mapper, IGetAliensQueries getAliensQueries)
	{
		this.getAliensQueries = getAliensQueries;
		this.mapper = mapper;
	}

	public Task<List<AlienDto>> GetAliensAsync(string? name, string? cr, string? type, string? environment, int offset, int limit)
	{
		List<int>? crs = ParseCrs(cr);

		var aliens = getAliensQueries.GetAliens(name, crs?.ToArray(), type, environment, offset, limit);

		return aliens.ProjectTo<AlienDto>(mapper.ConfigurationProvider).ToListAsync();
	}

	private static List<int>? ParseCrs(string? cr)
	{
		List<int>? crs = null;

		if (!string.IsNullOrWhiteSpace(cr))
		{
			var crSplits = cr.Split(",");

			if (crSplits.Length > 0)
			{
				crs = [];

				foreach (var crSplit in crSplits.Where(x => x.Length > 0))
				{
					if (int.TryParse(crSplit, out int crVal))
					{
						crs.Add(crVal);
					}
				}
			}
		}

		return crs;
	}
}
