using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class ProjectTerrainRestrictionConfiguration : IEntityTypeConfiguration<ProjectTerrainRestriction>
{
	public void Configure(EntityTypeBuilder<ProjectTerrainRestriction> builder)
	{
		builder.HasKey(r => new { r.ProjectDefinitionID, r.TerrainID });

		builder.HasOne(r => r.ProjectDefinition)
			.WithMany(d => d.AllowedTerrains)
			.HasForeignKey(r => r.ProjectDefinitionID)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
