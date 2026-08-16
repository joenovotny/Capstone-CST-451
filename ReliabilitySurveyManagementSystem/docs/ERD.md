# Entity Relationship Diagram

```mermaid
erDiagram
    USERS ||--o{ SURVEYS : performs
    CUSTOMERS ||--o{ FACILITIES : owns
    FACILITIES ||--o{ ASSETS : contains
    FACILITIES ||--o{ SURVEYS : receives
    SURVEYS ||--o{ FINDINGS : documents
    ASSETS ||--o{ FINDINGS : concerns
    FINDINGS ||--o{ RECOMMENDATIONS : produces
```

The cardinality matches the approved Milestone 3 design: each child belongs to one parent, while each parent may have multiple children.
