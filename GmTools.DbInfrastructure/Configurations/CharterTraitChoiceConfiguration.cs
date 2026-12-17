using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class CharterTraitChoiceConfiguration : IEntityTypeConfiguration<CharterTraitChoice>
{
	public void Configure(EntityTypeBuilder<CharterTraitChoice> builder)
	{
		builder.HasIndex(x => new { x.CharterID, x.Step, x.Trait }).IsUnique();
	}
}
