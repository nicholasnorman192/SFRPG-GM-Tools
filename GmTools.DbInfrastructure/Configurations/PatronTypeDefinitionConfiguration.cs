using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Seeding.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class PatronTypeDefinitionConfiguration : IEntityTypeConfiguration<PatronTypeDefinition>
{
	public void Configure(EntityTypeBuilder<PatronTypeDefinition> builder)
	{
		builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
		builder.Property(x => x.Description).IsRequired().HasMaxLength(2000);

		builder.OwnsMany(p => p.Adjustments,
			b => b.MapTraitModifiers("PatronTypeTraitAdjustments", "PatronTypeDefinitionID"));
	}
}
