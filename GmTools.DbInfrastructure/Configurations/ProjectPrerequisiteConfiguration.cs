using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class ProjectPrerequisiteConfiguration : IEntityTypeConfiguration<ProjectPrerequisite>
{
	public void Configure(EntityTypeBuilder<ProjectPrerequisite> builder)
	{
		builder.HasOne(x => x.ProjectDefinition)
			.WithMany(x => x.Prerequisites)
			.HasForeignKey(x => x.ProjectDefinitionID)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(x => x.RequiredProjectDefinition)
			.WithMany()
			.HasForeignKey(x => x.RequiredProjectDefinitionID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => new { x.ProjectDefinitionID, x.RequiredProjectDefinitionID }).IsUnique();
	}
}
