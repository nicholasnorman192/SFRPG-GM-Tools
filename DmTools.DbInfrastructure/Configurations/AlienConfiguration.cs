using DmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmTools.DbInfrastructure.Configurations;

public class AlienConfiguration : IEntityTypeConfiguration<Alien>
{
	public void Configure(EntityTypeBuilder<Alien> builder)
	{
		builder.Property(t => t.Name)
			.HasMaxLength(200)
			.IsRequired();

		builder.Property(t => t.Type)
			.HasMaxLength(50)
			.IsRequired();

		builder.Property(t => t.Environment)
			.HasMaxLength(50)
			.IsRequired();

		builder.Property(a => a.CrValue)
			.HasComputedColumnSql("CAST(\"CrNumerator\" AS REAL) / \"CrDenominator\"", stored: true);

		builder.ToTable(t => t.HasCheckConstraint(
			"CK_Alien_Cr",
			"(\"CrNumerator\" IS NULL) = (\"CrDenominator\" IS NULL) AND (\"CrDenominator\" IS NULL OR \"CrDenominator\" > 0)"));
	}
}
