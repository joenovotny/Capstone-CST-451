CREATE DATABASE IF NOT EXISTS ReliabilitySurveyDb;
CREATE USER IF NOT EXISTS 'rsms_user'@'localhost' IDENTIFIED BY 'ChangeThisPassword!';
GRANT ALL PRIVILEGES ON ReliabilitySurveyDb.* TO 'rsms_user'@'localhost';
FLUSH PRIVILEGES;

USE ReliabilitySurveyDb;
-- The application creates the tables from the EF Core model on first run.
