# Reliability Survey Management System Test Strategy and Test Plan

## 1. Purpose

The purpose of testing is to demonstrate that the capstone application satisfies the approved core requirements: authenticated users can maintain reliability data, complete the survey workflow, and view useful summaries without corrupting related database records.

## 2. Scope

Testing covers login/logout, role restrictions, customers, facilities, assets, surveys, findings, recommendations, users, dashboard counts, reports, input validation, MySQL relationships, and basic browser usability. Load testing, penetration testing, cloud failover, public APIs, automated email, and managed photo upload are outside this academic release.

## 3. Test approach

- **Unit tests:** Verify model validation and important default values with xUnit.
- **Integration tests:** Verify EF Core can create, read, update, and delete records in a dedicated MySQL test database while preserving foreign keys.
- **System tests:** Exercise complete workflows through the browser.
- **Usability tests:** Confirm navigation, labels, tables, forms, and validation messages are understandable on desktop and tablet widths.
- **Regression tests:** Re-run the high-priority cases after corrections.

## 4. Environment and test data

Use the specified Mac development computer, .NET 9 SDK, MySQL 8 or later, the application's Development configuration, and current Safari or Chrome. Create one administrator, one specialist, two customers, two facilities, three assets, two surveys, findings at each severity, and open/completed recommendations. Never use real customer or employee information.

## 5. Entry and exit criteria

Testing begins when the application restores, builds, starts, and connects to the test database. Testing is complete when all Critical and High cases pass, no open defect prevents the survey workflow, database relationships remain valid, and at least 90% of all listed cases pass. Medium or Low cosmetic defects may be documented for later correction.

## 6. Test cases

| ID | Priority | Test | Steps | Expected result |
|---|---|---|---|---|
| TC-01 | Critical | Valid login | Enter active specialist credentials | Dashboard opens and authenticated navigation appears |
| TC-02 | High | Invalid login | Enter an incorrect password | Login remains displayed with a general error; password is not echoed |
| TC-03 | High | Logout | Select Log out | Session ends and login page opens |
| TC-04 | Critical | Administrator authorization | Log in as specialist and request Users page | Access-denied page appears |
| TC-05 | High | Create customer | Submit all required customer data | Customer is stored and listed |
| TC-06 | High | Required validation | Submit customer without a name | Record is not stored and validation appears |
| TC-07 | High | Facility relationship | Create a facility for an existing customer | Facility lists the selected customer |
| TC-08 | High | Asset relationship | Create an asset for an existing facility | Asset lists the selected facility |
| TC-09 | Critical | Create survey | Select facility, title, date, and status; save | Survey is stored under current user and appears in lists/dashboard |
| TC-10 | Critical | Add finding | Add asset, description, and severity to survey | Finding is stored with correct survey and asset |
| TC-11 | Critical | Add recommendation | Add recommendation to finding | Recommendation is stored with default/open status and correct finding |
| TC-12 | High | Edit workflow | Change survey status to Complete | Updated status persists after page reload |
| TC-13 | High | Parent protection | Attempt to delete a facility that has assets/surveys | Database refuses orphan-producing deletion; application records error for correction |
| TC-14 | High | Reports | Create data at different severities/statuses; open Reports | Totals and survey rows match stored data |
| TC-15 | Medium | Print report | Select Print Report | Browser print preview contains report without navigation controls where supported |
| TC-16 | High | User creation | As admin, add an active Specialist with password | User can log in and is assigned Specialist role |
| TC-17 | High | Inactive user | Deactivate a user and attempt login | Login is rejected |
| TC-18 | Medium | Responsive UI | Test at desktop and tablet widths | Navigation and forms remain usable without overlapping content |
| TC-19 | High | SQL injection resistance | Enter SQL-like text in searchable/text fields | Text is treated as data; no unintended query executes |
| TC-20 | High | Anti-forgery protection | Submit a POST without a valid token | Request is rejected |

## 7. Defect handling

Record each defect with test-case ID, date, tester, environment, reproduction steps, expected result, actual result, severity, and status. Critical defects block testing. High defects are corrected before submission. Medium and Low defects are corrected when time permits or entered as future work.

## 8. Responsibilities and schedule

The student developer prepares the environment, executes tests, records results, corrects defects, and performs regression testing. Run unit tests after each coding session; run integration and system tests after each completed module; run the full plan before the milestone demonstration and final submission.

## 9. Test result record

| Test ID | Date | Tester | Result (Pass/Fail) | Defect ID / Notes |
|---|---|---|---|---|
| | | | | |
