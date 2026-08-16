# Code Overview

The application uses the Model-View-Controller pattern selected in Milestone 3.

1. A Razor view displays a form or table and sends an HTTP request.
2. A controller validates the request and coordinates the action.
3. Entity Framework Core reads or updates the MySQL database through `ApplicationDbContext`.
4. The controller returns a view or redirects to the completed list page.

## Data model

The main relationship path is `Customer -> Facility -> Asset` and `Facility -> Survey -> Finding -> Recommendation`. Each survey also references the user who performed it, and each finding references the asset that was inspected. Delete behavior is deliberately restricted for parent master records to prevent accidental loss of related work. Findings and recommendations use cascade deletion within their survey workflow.

## Authentication and authorization

Cookie authentication is used. Passwords are stored with the ASP.NET Core `PasswordHasher`, not as plain text. Any authenticated user can use the survey workflow. Only the Administrator role can maintain users or invoke delete actions. POST actions use anti-forgery validation.

## Validation and errors

Data annotation attributes define required fields, maximum lengths, email format, phone format, and date controls. Controllers redisplay invalid forms with messages. The production pipeline uses the standard ASP.NET Core error handler. EF Core parameterizes database queries.

## Deliberate simplifications

This academic version keeps related logic in concise controllers rather than adding repositories and many service layers. The database is created using `EnsureCreated`. Reports are database summaries rendered as printable HTML. These choices keep the code understandable while preserving the approved architecture.
