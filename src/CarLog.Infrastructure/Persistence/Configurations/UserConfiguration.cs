using CarLog.Domain.Enums;
using CarLog.Domain.Locations;
using CarLog.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="User"/> to users.Users (database/entities/users/User.md).
/// </summary>
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table and check constraints
        builder.ToTable("Users", "users", table =>
        {
            table.HasCheckConstraint("CK_Users_FullName_Length", "LEN(TRIM([FullName])) >= 2");
            table.HasCheckConstraint("CK_Users_Email_Format", "[Email] LIKE '%_@_%._%' AND [Email] NOT LIKE '% %'");
            table.HasCheckConstraint("CK_Users_PasswordHash_NotEmpty", "LEN([PasswordHash]) > 0");
            table.HasCheckConstraint("CK_Users_PhoneNumber_Format",
                "[PhoneNumber] IS NULL OR ([PhoneNumber] LIKE '+[1-9]%' AND [PhoneNumber] NOT LIKE '+%[^0-9]%' AND LEN([PhoneNumber]) BETWEEN 8 AND 16)");
            table.HasCheckConstraint("CK_Users_Gender", "[Gender] IS NULL OR [Gender] IN ('Male','Female')");
            table.HasCheckConstraint("CK_Users_Region_RequiresCountry", "[RegionId] IS NULL OR [CountryId] IS NOT NULL");
            table.HasCheckConstraint("CK_Users_City_RequiresRegion", "[CityId] IS NULL OR [RegionId] IS NOT NULL");
        });

        // Columns
        builder.Property(user => user.FullName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(256).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(256).IsUnicode(false).IsRequired();
        builder.Property(user => user.PhoneNumber).HasMaxLength(20).IsUnicode(false);
        builder.Property(user => user.Gender).IsStoredAsName();
        builder.Ignore(user => user.IsEmailConfirmed);

        // Optional location links, never cascading
        builder.HasOne<Country>().WithMany().HasForeignKey(user => user.CountryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Region>().WithMany().HasForeignKey(user => user.RegionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<City>().WithMany().HasForeignKey(user => user.CityId).OnDelete(DeleteBehavior.Restrict);

        // Sign-in by email and no duplicate active email
        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter)
            .HasDatabaseName("UX_Users_Email");
    }
}
