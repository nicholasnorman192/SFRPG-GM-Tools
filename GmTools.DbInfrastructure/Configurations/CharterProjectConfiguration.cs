using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public class CharterProjectConfiguration : IEntityTypeConfiguration<CharterProject>
{
	public void Configure(EntityTypeBuilder<CharterProject> builder)
	{
		builder.ToTable("CharterProjects", t =>
		{
			t.HasCheckConstraint("CK_CharterProjects_SingleLocation", $"{nameof(CharterProject.HexID)} IS NULL OR {nameof(CharterProject.SettlementID)} IS NULL");

			t.HasCheckConstraint(
				"CK_CharterProjects_TargetHasNoLocation",
				$"{nameof(CharterProject.TargetCharterProjectID)} IS NULL OR ({nameof(CharterProject.HexID)} IS NULL AND {nameof(CharterProject.SettlementID)} IS NULL)");
		});

		builder.Property(x => x.PartnerName).HasMaxLength(150);
		builder.Property(x => x.Notes).HasMaxLength(2000);

		builder.HasAlternateKey(x => new { x.CharterID, x.ID });

		builder.HasOne(x => x.ProjectDefinition)
			.WithMany()
			.HasForeignKey(x => x.ProjectDefinitionID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(x => x.Hex)
			.WithMany(x => x.Projects)
			.HasForeignKey(x => new { x.CharterID, x.HexID })
			.HasPrincipalKey(x => new { x.CharterID, x.ID })
			.OnDelete(DeleteBehavior.ClientCascade);

		builder.HasOne(x => x.Settlement)
			.WithMany(x => x.Projects)
			.HasForeignKey(x => new { x.CharterID, x.SettlementID })
			.HasPrincipalKey(x => new { x.CharterID, x.ID })
			.OnDelete(DeleteBehavior.ClientCascade);

		builder.HasOne(x => x.TargetCharterProject)
			.WithMany()
			.HasForeignKey(x => new { x.CharterID, x.TargetCharterProjectID })
			.HasPrincipalKey(x => new { x.CharterID, x.ID })
			.OnDelete(DeleteBehavior.ClientCascade);

		builder.HasIndex(x => new { x.SettlementID, x.ProjectDefinitionID })
			.IsUnique()
			.HasFilter("SettlementID IS NOT NULL");
	}
}
