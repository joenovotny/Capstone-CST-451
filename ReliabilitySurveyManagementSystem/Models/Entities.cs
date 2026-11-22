using System.ComponentModel.DataAnnotations;

namespace ReliabilitySurveyManagementSystem.Models;

public class User
{
    public int UserId { get; set; }
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [EmailAddress, StringLength(100)] public string? Email { get; set; }
    [Required, StringLength(30)] public string Role { get; set; } = "Viewer";
    public bool IsActive { get; set; } = true;
    public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
}

public class Customer
{
    public int CustomerId { get; set; }
    [Required, StringLength(100)] public string CustomerName { get; set; } = "";
    [StringLength(100)] public string? Industry { get; set; }
    [StringLength(100)] public string? ContactName { get; set; }
    [EmailAddress, StringLength(100)] public string? ContactEmail { get; set; }
    [Phone, StringLength(25)] public string? ContactPhone { get; set; }
    public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
}

public class Facility
{
    public int FacilityId { get; set; }
    [Required] public int CustomerId { get; set; }
    [Required, StringLength(100)] public string FacilityName { get; set; } = "";
    [StringLength(150)] public string? Address { get; set; }
    [StringLength(75)] public string? City { get; set; }
    [StringLength(30)] public string? State { get; set; }
    [StringLength(15)] public string? ZipCode { get; set; }
    [StringLength(100)] public string? ContactName { get; set; }
    [Phone, StringLength(25)] public string? ContactPhone { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
}

public class Asset
{
    public int AssetId { get; set; }
    [Required] public int FacilityId { get; set; }
    [Required, StringLength(100)] public string AssetName { get; set; } = "";
    [StringLength(75)] public string? AssetType { get; set; }
    [StringLength(100)] public string? Manufacturer { get; set; }
    [StringLength(75)] public string? ModelNumber { get; set; }
    [StringLength(75)] public string? SerialNumber { get; set; }
    [StringLength(30)] public string? AssetCondition { get; set; }
    public Facility? Facility { get; set; }
    public ICollection<Finding> Findings { get; set; } = new List<Finding>();
}

public class Survey
{
    public int SurveyId { get; set; }
    [Required] public int FacilityId { get; set; }
    [Required] public int UserId { get; set; }
    [Required, StringLength(150)] public string SurveyTitle { get; set; } = "";
    [Required, DataType(DataType.Date)] public DateTime SurveyDate { get; set; } = DateTime.Today;
    public string? Notes { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Draft";
    public Facility? Facility { get; set; }
    public User? User { get; set; }
    public ICollection<Finding> Findings { get; set; } = new List<Finding>();
}

public class Finding
{
    public int FindingId { get; set; }
    [Required] public int SurveyId { get; set; }
    [Required] public int AssetId { get; set; }
    [Required] public string FindingDescription { get; set; } = "";
    [Required, StringLength(20)] public string Severity { get; set; } = "Low";
    [StringLength(255)] public string? PhotoPath { get; set; }
    public Survey? Survey { get; set; }
    public Asset? Asset { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}

public class Recommendation
{
    public int RecommendationId { get; set; }
    [Required] public int FindingId { get; set; }
    [Required] public string RecommendationDescription { get; set; } = "";
    [Required, StringLength(20)] public string Priority { get; set; } = "Medium";
    [Required, StringLength(30)] public string Status { get; set; } = "Open";
    [Required, DataType(DataType.Date)] public DateTime CreatedDate { get; set; } = DateTime.Today;
    public Finding? Finding { get; set; }
}

// Small audit table to track user actions on the system. This is useful for security and accountability.
public class AuditLog
{
    public int AuditLogId { get; set; }
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, StringLength(50)] public string Action { get; set; } = "";
    [Required, StringLength(50)] public string EntityName { get; set; } = "";
    public int EntityId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
