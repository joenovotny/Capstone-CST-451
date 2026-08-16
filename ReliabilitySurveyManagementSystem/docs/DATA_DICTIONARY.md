# Data Dictionary

The schema implements the seven Milestone 3 business tables plus a small audit table. `PK` means primary key; `FK` means foreign key. All IDs are auto-incrementing integers unless identified as an FK.

| Table | Column | Type / length | Required | Key or default | Purpose |
|---|---|---|---|---|---|
| Users | UserId | INT | Yes | PK | User identifier |
| Users | Username | VARCHAR(50) | Yes | Unique | Login name |
| Users | PasswordHash | VARCHAR(255) | Yes | | Hashed password, never plain text |
| Users | FullName | VARCHAR(100) | Yes | | Display name |
| Users | Email | VARCHAR(100) | No | | Contact email |
| Users | Role | VARCHAR(30) | Yes | | Administrator, Specialist, or Viewer |
| Users | IsActive | BOOLEAN | Yes | TRUE | Login availability |
| Customers | CustomerId | INT | Yes | PK | Customer identifier |
| Customers | CustomerName | VARCHAR(100) | Yes | | Organization name |
| Customers | Industry | VARCHAR(100) | No | | Industry description |
| Customers | ContactName | VARCHAR(100) | No | | Primary contact |
| Customers | ContactEmail | VARCHAR(100) | No | | Contact email |
| Customers | ContactPhone | VARCHAR(25) | No | | Contact telephone |
| Facilities | FacilityId | INT | Yes | PK | Facility identifier |
| Facilities | CustomerId | INT | Yes | FK Customers | Owning customer |
| Facilities | FacilityName | VARCHAR(100) | Yes | | Facility name |
| Facilities | Address / City / State / ZipCode | VARCHAR | No | | Facility location |
| Facilities | ContactName / ContactPhone | VARCHAR | No | | Facility contact |
| Assets | AssetId | INT | Yes | PK | Asset identifier |
| Assets | FacilityId | INT | Yes | FK Facilities | Asset location |
| Assets | AssetName | VARCHAR(100) | Yes | | Equipment name |
| Assets | AssetType | VARCHAR(75) | No | | Equipment category |
| Assets | Manufacturer | VARCHAR(100) | No | | Manufacturer |
| Assets | ModelNumber / SerialNumber | VARCHAR(75) | No | | Equipment identifiers |
| Assets | AssetCondition | VARCHAR(30) | No | | Good, Fair, Poor, or Critical |
| Surveys | SurveyId | INT | Yes | PK | Survey identifier |
| Surveys | FacilityId | INT | Yes | FK Facilities | Surveyed facility |
| Surveys | UserId | INT | Yes | FK Users | Responsible specialist |
| Surveys | SurveyTitle | VARCHAR(150) | Yes | | Survey name |
| Surveys | SurveyDate | DATE | Yes | | Survey date |
| Surveys | Notes | TEXT | No | | General notes |
| Surveys | Status | VARCHAR(30) | Yes | Draft | Draft, In Progress, or Complete |
| Findings | FindingId | INT | Yes | PK | Finding identifier |
| Findings | SurveyId | INT | Yes | FK Surveys | Parent survey |
| Findings | AssetId | INT | Yes | FK Assets | Inspected asset |
| Findings | FindingDescription | TEXT | Yes | | Observed condition |
| Findings | Severity | VARCHAR(20) | Yes | | Low, Medium, High, or Critical |
| Findings | PhotoPath | VARCHAR(255) | No | | Optional image location |
| Recommendations | RecommendationId | INT | Yes | PK | Recommendation identifier |
| Recommendations | FindingId | INT | Yes | FK Findings | Source finding |
| Recommendations | RecommendationDescription | TEXT | Yes | | Proposed corrective action |
| Recommendations | Priority | VARCHAR(20) | Yes | | Low through Critical |
| Recommendations | Status | VARCHAR(30) | Yes | Open | Open, In Progress, or Complete |
| Recommendations | CreatedDate | DATE | Yes | | Date created |
| AuditLogs | AuditLogId | INT | Yes | PK | Audit record identifier |
| AuditLogs | Username / Action / EntityName | VARCHAR(50) | Yes | | Who performed which action |
| AuditLogs | EntityId | INT | Yes | | Affected record identifier |
| AuditLogs | OccurredAt | DATETIME | Yes | UTC now | Action timestamp |
