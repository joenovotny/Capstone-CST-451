using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Services;

public class AuditService(ApplicationDbContext db)
{
    public void Record(string action, string entityName, int entityId, string username = "system")
    {
        db.AuditLogs.Add(new AuditLog { Action = action, EntityName = entityName, EntityId = entityId, Username = username });
    }
}
