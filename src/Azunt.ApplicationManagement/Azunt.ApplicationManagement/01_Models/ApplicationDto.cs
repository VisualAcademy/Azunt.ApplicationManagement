using System;

namespace Azunt.ApplicationManagement;

public class ApplicationDto
{
    public long Id { get; set; }
    public bool? Active { get; set; }
    public string? AppId { get; set; }
    public string? AppStatus { get; set; }
    public string? AppType { get; set; }
    public string? CandidateId { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? DateCompleted { get; set; }
    public DateTimeOffset? DateIssued { get; set; }
    public DateTimeOffset? DueDate { get; set; }
    public long? EmployeeId { get; set; }
    public string? FileName { get; set; }
    public string? FormId { get; set; }
    public long? InvestigationId { get; set; }
    public string? IssuedBy { get; set; }
    public string? LicenseType { get; set; }
    public string? Status { get; set; }
    public long? VendorId { get; set; }
    public long? ContactId { get; set; }
    public string? PortalName { get; set; }
    public string? Language { get; set; }
}
