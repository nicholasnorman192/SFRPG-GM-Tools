using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Seeding.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class InitialFocusDefinitionConfiguration : IEntityTypeConfiguration<InitialFocusDefinition>
{
	public void Configure(EntityTypeBuilder<InitialFocusDefinition> builder)
	{
		builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
		builder.Property(x => x.Description).IsRequired().HasMaxLength(2000);

		builder.OwnsMany(f => f.Adjustments,
			b => b.MapTraitModifiers("InitialFocusTraitAdjustments", "InitialFocusDefinitionID"));
	}
}
