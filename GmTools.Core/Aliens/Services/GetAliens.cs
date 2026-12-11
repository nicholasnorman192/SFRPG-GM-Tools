using Ardalis.GuardClauses;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using GmTools.Core.Aliens.Models;
using GmTools.Repository.Aliens.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Core.Aliens.Services;

public record GetAliensService(string? Name, string? Cr, string? Type, string? Environment, int Offset, int Limit) : IRequest<List<AlienDto>>;

public class GetAliensServiceHandler(IMapper mapper, IGetAliensQueries getAliensQueries) : IRequestHandler<GetAliensService, List<AlienDto>>
{
	private readonly IMapper mapper = mapper;
	private readonly IGetAliensQueries getAliensQueries = getAliensQueries;

	public Task<List<AlienDto>> Handle(GetAliensService request, CancellationToken cancellationToken)
	{
		Guard.Against.NegativeOrZero(request.Limit, nameof(request.Limit));
		Guard.Against.Negative(request.Offset, nameof(request.Offset));

		List<int>? crs = ParseCrs(request.Cr);

		var aliens = getAliensQueries.GetAliens(request.Name, crs?.ToArray(), request.Type, request.Environment, request.Offset, request.Limit);

		return aliens.ProjectTo<AlienDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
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
