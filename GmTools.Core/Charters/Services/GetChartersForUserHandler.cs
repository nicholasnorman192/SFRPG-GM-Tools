using Ardalis.GuardClauses;
using AutoMapper;
using GmTools.Application.Common.Security;
using GmTools.Core.Charters.Common;
using GmTools.Core.Charters.Models;
using GmTools.Data.Entities;
using GmTools.Repository.Charters.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Core.Charters.Services;

[Authorize]
public record GetChartersForUserRequest(string UserId) : IRequest<List<UserCharterDto>>;

public class GetChartersForUserHandler(IMapper mapper, IGetCharterQueries getCharterQueries) : IRequestHandler<GetChartersForUserRequest, List<UserCharterDto>>
{
	private readonly IMapper mapper = mapper;
	private readonly IGetCharterQueries getCharterQueries = getCharterQueries;

	public async Task<List<UserCharterDto>> Handle(GetChartersForUserRequest request, CancellationToken cancellationToken)
	{
		Guard.Against.NullOrEmpty(request.UserId, nameof(request.UserId));

		var charterEntities = await getCharterQueries.GetChartersForUser(request.UserId).ToListAsync(cancellationToken);

		var charters = charterEntities.Select(GetCharterDto).ToList();

		return charters;
	}

	private UserCharterDto GetCharterDto(Charter charter)
	{
		CharterCalculator charterCalculator = new(charter);

		var traitScores = charterCalculator.GetTraitScores();

		var dto = mapper.Map<UserCharterDto>(charter);
		dto.TraitScores = traitScores;
		dto.Size = charter.Hexes.Count;
		
		return dto;
	}
}
