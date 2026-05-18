using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Azunt.ApplicationManagement.Models.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.ToTable("Applications", "dbo");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();

        builder.Property(e => e.AppId).HasColumnName("AppID");
        builder.Property(e => e.CandidateId).HasColumnName("CandidateID");
        builder.Property(e => e.CandidatePortalUrl).HasColumnName("CandidatePortalURL");
        builder.Property(e => e.DocumentPortalUrl).HasColumnName("DocumentPortalURL");
        builder.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
        builder.Property(e => e.FormId).HasColumnName("FormID");
        builder.Property(e => e.InvestigationId).HasColumnName("InvestigationID");
        builder.Property(e => e.VendorId).HasColumnName("VendorID");
        builder.Property(e => e.ContactId).HasColumnName("ContactID");

        builder.Property(e => e.Active).HasDefaultValue(true);
        builder.Property(e => e.CreatedBy).HasMaxLength(70);
        builder.Property(e => e.Language).HasMaxLength(255).HasDefaultValue("en-US");
        builder.Property(e => e.PortalName).HasDefaultValue("Hawaso");

        builder.HasIndex(e => e.EmployeeId).HasDatabaseName("IX_Applications_EmployeeID");
        builder.HasIndex(e => e.InvestigationId).HasDatabaseName("IX_Applications_InvestigationID");
        builder.HasIndex(e => e.VendorId).HasDatabaseName("IX_Applications_VendorID");
        builder.HasIndex(e => e.ContactId).HasDatabaseName("IX_Applications_ContactID");
    }
}
