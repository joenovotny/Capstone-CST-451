using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Services;

public class AuditService(ApplicationDbContext db)
{
    public void Record(string action, string entityName, int entityId, string username = "system")
    {
        // The controller saves this entry with its other database changes.
        db.AuditLogs.Add(new AuditLog { Action = action, EntityName = entityName, EntityId = entityId, Username = username });
    }
}
