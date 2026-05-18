using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Azunt.ApplicationManagement;

/// <summary>
/// Represents one row in dbo.Applications.
/// </summary>
[Table("Applications")]
public class Application
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("ID")]
    public long Id { get; set; }

    public bool? Active { get; set; }

    public string? AppFormat { get; set; }

    [Column("AppID")]
    public string? AppId { get; set; }

    public string? AppStatus { get; set; }

    public string? AppType { get; set; }

    [Column("CandidateID")]
    public string? CandidateId { get; set; }

    [Column("CandidatePortalURL")]
    public string? CandidatePortalUrl { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }

    [StringLength(70)]
    public string? CreatedBy { get; set; }

    public DateTimeOffset? DateCompleted { get; set; }

    public DateTimeOffset? DateIssued { get; set; }

    [Column("DocumentPortalURL")]
    public string? DocumentPortalUrl { get; set; }

    public DateTimeOffset? DueDate { get; set; }

    [Column("EmployeeID")]
    public long? EmployeeId { get; set; }

    public string? FileName { get; set; }

    public string? FormData { get; set; }

    [Column("FormID")]
    public string? FormId { get; set; }

    public string? Instructions { get; set; }

    [Column("InvestigationID")]
    public long? InvestigationId { get; set; }

    public string? IssuedBy { get; set; }

    public string? LicenseType { get; set; }

    public string? Status { get; set; }

    [Column("VendorID")]
    public long? VendorId { get; set; }

    [Column("ContactID")]
    public long? ContactId { get; set; }

    public string? PortalName { get; set; }

    public string? Language { get; set; }
}
