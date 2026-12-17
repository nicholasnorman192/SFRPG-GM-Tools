using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class CharterHexConfiguration : IEntityTypeConfiguration<CharterHex>
{
	public void Configure(EntityTypeBuilder<CharterHex> builder)
	{
		builder.ToTable("CharterHexes");

		builder.HasAlternateKey(x => new { x.CharterID, x.ID });
	}
}
