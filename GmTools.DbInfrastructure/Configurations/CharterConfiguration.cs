using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GmTools.DbInfrastructure.Configurations;

public sealed class CharterConfiguration : IEntityTypeConfiguration<Charter>
{
	public void Configure(EntityTypeBuilder<Charter> builder)
	{
		builder.Property(x => x.Name)
			.IsRequired()
			.HasMaxLength(200);

		builder.Property(x => x.Concept).HasMaxLength(10000);
		builder.Property(x => x.Notes).HasMaxLength(20000);

		builder.HasOne(x => x.PatronType)
			.WithMany()
			.HasForeignKey(x => x.PatronTypeID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(x => x.Owner)
			.WithMany()
			.HasForeignKey(x => x.OwnerID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(x => x.InitialFocus)
			.WithMany()
			.HasForeignKey(x => x.InitialFocusID)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasMany(x => x.TraitChoices)
			.WithOne(x => x.Charter)
			.HasForeignKey(x => x.CharterID)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(x => x.Hexes)
			.WithOne(x => x.Charter)
			.HasForeignKey(x => x.CharterID)
			.OnDelete(DeleteBehavior.ClientCascade);

		builder.HasMany(x => x.Settlements)
			.WithOne(x => x.Charter)
			.HasForeignKey(x => x.CharterID)
			.OnDelete(DeleteBehavior.ClientCascade);

		builder.HasMany(x => x.Projects)
			.WithOne(x => x.Charter)
			.HasForeignKey(x => x.CharterID)
			.OnDelete(DeleteBehavior.ClientCascade);
	}
}
