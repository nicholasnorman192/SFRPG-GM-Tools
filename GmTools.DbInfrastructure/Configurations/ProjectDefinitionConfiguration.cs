using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Seeding.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class ProjectDefinitionConfiguration : IEntityTypeConfiguration<ProjectDefinition>
{
	public void Configure(EntityTypeBuilder<ProjectDefinition> builder)
	{
		builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
		builder.Property(p => p.Description).IsRequired().HasMaxLength(2000);
		builder.Property(p => p.SpecialBenefit).HasMaxLength(2000);
		builder.Property(p => p.SpecialRules).HasMaxLength(2000);
		builder.Property(p => p.Source).IsRequired().HasMaxLength(200);

		builder.HasOne(p => p.TargetProjectDefinition)
			.WithMany()
			.HasForeignKey(p => p.TargetProjectDefinitionID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.OwnsMany(p => p.TraitRequirements,
			b => b.MapTraitRequirements("ProjectTraitRequirements", "ProjectDefinitionID"));
		builder.OwnsMany(p => p.TraitBenefits,
			b => b.MapTraitModifiers("ProjectTraitBenefits", "ProjectDefinitionID"));
	}
}
