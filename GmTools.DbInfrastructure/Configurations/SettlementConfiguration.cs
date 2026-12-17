using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class SettlementConfiguration : IEntityTypeConfiguration<Settlement>
{
	public void Configure(EntityTypeBuilder<Settlement> builder)
	{
		builder.Property(s => s.Name).IsRequired().HasMaxLength(200);

		builder.HasAlternateKey(s => new { s.CharterID, s.ID });

		builder.HasOne(s => s.Hex)
			.WithOne(h => h.Settlement)
			.HasForeignKey<Settlement>(s => new { s.CharterID, s.HexID })
			.HasPrincipalKey<CharterHex>(h => new { h.CharterID, h.ID })
			.OnDelete(DeleteBehavior.ClientCascade);
	}
}
