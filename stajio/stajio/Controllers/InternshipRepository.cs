using System.Data;
using MySql.Data.MySqlClient;
using stajio.Data;

namespace stajio.Controllers
{
    public sealed class InternshipRepository
    {
        public void EnsureSchema()
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            const string listingsSql = @"
CREATE TABLE IF NOT EXISTS internship_listings (
    ListingID INT NOT NULL AUTO_INCREMENT,
    CompanyUserID INT NOT NULL,
    Title VARCHAR(150) NOT NULL,
    Description TEXT NOT NULL,
    Department VARCHAR(100) NOT NULL,
    City VARCHAR(100) NOT NULL,
    Requirements TEXT NULL,
    Quota INT NOT NULL,
    ApplicationDeadline DATE NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (ListingID),
    KEY ix_internship_company (CompanyUserID),
    CONSTRAINT fk_internship_company_user FOREIGN KEY (CompanyUserID)
        REFERENCES users (UserID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci";
            using (var command = new MySqlCommand(listingsSql, connection))
                command.ExecuteNonQuery();

            const string applicationsSql = @"
CREATE TABLE IF NOT EXISTS applications (
    ApplicationID INT NOT NULL AUTO_INCREMENT,
    ListingID INT NOT NULL,
    StudentUserID INT NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL,
    School VARCHAR(150) NOT NULL,
    Department VARCHAR(150) NOT NULL,
    ClassLevel VARCHAR(50) NOT NULL,
    CoverNote TEXT NOT NULL,
    ApplicationStatus ENUM('Pending','Reviewed','Accepted','Rejected') NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (ApplicationID),
    UNIQUE KEY uq_application_listing_student (ListingID, StudentUserID),
    KEY ix_application_student (StudentUserID),
    CONSTRAINT fk_application_listing FOREIGN KEY (ListingID)
        REFERENCES internship_listings (ListingID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_application_student_user FOREIGN KEY (StudentUserID)
        REFERENCES users (UserID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci";
            using (var command = new MySqlCommand(applicationsSql, connection))
                command.ExecuteNonQuery();

            const string notificationsSql = @"
CREATE TABLE IF NOT EXISTS student_notifications (
    NotificationID INT NOT NULL AUTO_INCREMENT,
    StudentUserID INT NOT NULL,
    ApplicationID INT NOT NULL,
    NotificationType ENUM('Accepted','Rejected') NOT NULL,
    Message VARCHAR(500) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsRead TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (NotificationID),
    KEY ix_student_notifications_student (StudentUserID, CreatedAt),
    CONSTRAINT fk_notification_student FOREIGN KEY (StudentUserID)
        REFERENCES users (UserID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_notification_application FOREIGN KEY (ApplicationID)
        REFERENCES applications (ApplicationID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci";
            using (var command = new MySqlCommand(notificationsSql, connection))
                command.ExecuteNonQuery();
        }

        public void CreateListing(int companyUserId, string title, string description, string department,
            string city, string requirements, int quota, DateTime deadline)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
INSERT INTO internship_listings
    (CompanyUserID, Title, Description, Department, City, Requirements, Quota, ApplicationDeadline)
VALUES
    (@companyUserId, @title, @description, @department, @city, @requirements, @quota, @deadline)", connection);
            command.Parameters.AddWithValue("@companyUserId", companyUserId);
            command.Parameters.AddWithValue("@title", title.Trim());
            command.Parameters.AddWithValue("@description", description.Trim());
            command.Parameters.AddWithValue("@department", department.Trim());
            command.Parameters.AddWithValue("@city", city.Trim());
            command.Parameters.AddWithValue("@requirements", string.IsNullOrWhiteSpace(requirements) ? DBNull.Value : requirements.Trim());
            command.Parameters.AddWithValue("@quota", quota);
            command.Parameters.AddWithValue("@deadline", deadline.Date);
            command.ExecuteNonQuery();
        }

        public DataTable GetCompanyListings(int companyUserId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT l.ListingID, l.Title, l.Department, l.City, l.Quota, l.ApplicationDeadline,
       COUNT(a.ApplicationID) AS ApplicantCount
FROM internship_listings l
LEFT JOIN applications a ON a.ListingID = l.ListingID
WHERE l.CompanyUserID = @companyUserId
GROUP BY l.ListingID, l.Title, l.Department, l.City, l.Quota, l.ApplicationDeadline
ORDER BY MAX(l.CreatedAt) DESC", connection);
            command.Parameters.AddWithValue("@companyUserId", companyUserId);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public DataTable GetAllListingsForAdmin()
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT l.ListingID, l.Title, company.Username AS CompanyName, l.Department, l.City,
       l.Quota, l.ApplicationDeadline, l.CreatedAt,
       CASE WHEN l.IsActive = 1 THEN 'Yayında' ELSE 'Yayından kaldırıldı' END AS ListingStatus,
       COUNT(a.ApplicationID) AS ApplicantCount
FROM internship_listings l
JOIN users company ON company.UserID = l.CompanyUserID
LEFT JOIN applications a ON a.ListingID = l.ListingID
GROUP BY l.ListingID, l.Title, company.Username, l.Department, l.City,
         l.Quota, l.ApplicationDeadline, l.CreatedAt, l.IsActive
ORDER BY l.IsActive DESC, l.CreatedAt DESC", connection);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public bool DeactivateListing(int listingId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(
                "UPDATE internship_listings SET IsActive = 0 WHERE ListingID = @listingId AND IsActive = 1", connection);
            command.Parameters.AddWithValue("@listingId", listingId);
            return command.ExecuteNonQuery() == 1;
        }

        public int DeactivateAllActiveListings()
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand("UPDATE internship_listings SET IsActive = 0 WHERE IsActive = 1", connection);
            return command.ExecuteNonQuery();
        }

        public DataTable GetCompanyApplications(int companyUserId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT a.ApplicationID, a.ApplicationStatus AS RawStatus, l.Title AS ListingTitle,
       student.Username AS StudentName, student.Email AS StudentEmail,
       a.PhoneNumber, a.School, a.Department, a.ClassLevel, a.CoverNote,
       CASE a.ApplicationStatus
           WHEN 'Pending' THEN 'Beklemede'
           WHEN 'Reviewed' THEN 'İnceleniyor'
           WHEN 'Accepted' THEN 'Kabul edildi'
           WHEN 'Rejected' THEN 'Reddedildi'
       END AS StatusText,
       a.CreatedAt
FROM applications a
JOIN internship_listings l ON l.ListingID = a.ListingID
JOIN users student ON student.UserID = a.StudentUserID
WHERE l.CompanyUserID = @companyUserId
ORDER BY a.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@companyUserId", companyUserId);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }
        public DataTable GetOpenListings(int studentUserId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT l.ListingID, company.Username AS CompanyName, l.Title, l.Department, l.City,
       l.Quota, l.ApplicationDeadline, l.Description, l.Requirements,
       EXISTS(SELECT 1 FROM applications mine
              WHERE mine.ListingID = l.ListingID AND mine.StudentUserID = @studentUserId) AS HasApplied
FROM internship_listings l
JOIN users company ON company.UserID = l.CompanyUserID
WHERE l.IsActive = 1 AND l.ApplicationDeadline >= CURRENT_DATE()
ORDER BY l.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@studentUserId", studentUserId);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public DataTable GetStudentApplications(int studentUserId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT a.ApplicationID, l.Title, company.Username AS CompanyName, l.Department,
       CASE a.ApplicationStatus
           WHEN 'Pending' THEN 'Beklemede'
           WHEN 'Reviewed' THEN 'İnceleniyor'
           WHEN 'Accepted' THEN 'Kabul edildi'
           WHEN 'Rejected' THEN 'Reddedildi'
       END AS StatusText,
       a.CreatedAt
FROM applications a
JOIN internship_listings l ON l.ListingID = a.ListingID
JOIN users company ON company.UserID = l.CompanyUserID
WHERE a.StudentUserID = @studentUserId
ORDER BY a.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@studentUserId", studentUserId);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public DataTable GetStudentNotifications(int studentUserId)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
SELECT NotificationID, Message, CreatedAt, IsRead
FROM student_notifications
WHERE StudentUserID = @studentUserId
ORDER BY CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@studentUserId", studentUserId);
            var table = new DataTable();
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public bool DecideApplication(int applicationId, int companyUserId, bool accept)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var update = new MySqlCommand(@"
UPDATE applications a
JOIN internship_listings l ON l.ListingID = a.ListingID
SET a.ApplicationStatus = @status
WHERE a.ApplicationID = @applicationId
  AND l.CompanyUserID = @companyUserId
  AND a.ApplicationStatus IN ('Pending', 'Reviewed')", connection, transaction);
                update.Parameters.AddWithValue("@status", accept ? "Accepted" : "Rejected");
                update.Parameters.AddWithValue("@applicationId", applicationId);
                update.Parameters.AddWithValue("@companyUserId", companyUserId);
                if (update.ExecuteNonQuery() != 1)
                {
                    transaction.Rollback();
                    return false;
                }

                int studentUserId;
                string listingTitle;
                using (var select = new MySqlCommand(@"
SELECT a.StudentUserID, l.Title
FROM applications a
JOIN internship_listings l ON l.ListingID = a.ListingID
WHERE a.ApplicationID = @applicationId AND l.CompanyUserID = @companyUserId", connection, transaction))
                {
                    select.Parameters.AddWithValue("@applicationId", applicationId);
                    select.Parameters.AddWithValue("@companyUserId", companyUserId);
                    using var reader = select.ExecuteReader();
                    if (!reader.Read())
                    {
                        transaction.Rollback();
                        return false;
                    }
                    studentUserId = reader.GetInt32("StudentUserID");
                    listingTitle = reader.GetString("Title");
                }

                string decisionText = accept ? "kabul edildi" : "reddedildi";
                using (var insert = new MySqlCommand(@"
INSERT INTO student_notifications (StudentUserID, ApplicationID, NotificationType, Message)
VALUES (@studentUserId, @applicationId, @type, @message)", connection, transaction))
                {
                    insert.Parameters.AddWithValue("@studentUserId", studentUserId);
                    insert.Parameters.AddWithValue("@applicationId", applicationId);
                    insert.Parameters.AddWithValue("@type", accept ? "Accepted" : "Rejected");
                    insert.Parameters.AddWithValue("@message", $"{listingTitle} ilanına yaptığın başvuru {decisionText}.");
                    insert.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool SubmitApplication(int listingId, int studentUserId, string phone, string school,
            string department, string classLevel, string coverNote)
        {
            EnsureSchema();
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(@"
INSERT INTO applications
    (ListingID, StudentUserID, PhoneNumber, School, Department, ClassLevel, CoverNote)
SELECT @listingId, @studentUserId, @phone, @school, @department, @classLevel, @coverNote
WHERE EXISTS (
    SELECT 1 FROM internship_listings
    WHERE ListingID = @listingId AND IsActive = 1 AND ApplicationDeadline >= CURRENT_DATE()
      AND (SELECT COUNT(*) FROM applications a WHERE a.ListingID = @listingId) <
          (SELECT Quota FROM internship_listings WHERE ListingID = @listingId)
)", connection);
            command.Parameters.AddWithValue("@listingId", listingId);
            command.Parameters.AddWithValue("@studentUserId", studentUserId);
            command.Parameters.AddWithValue("@phone", phone.Trim());
            command.Parameters.AddWithValue("@school", school.Trim());
            command.Parameters.AddWithValue("@department", department.Trim());
            command.Parameters.AddWithValue("@classLevel", classLevel.Trim());
            command.Parameters.AddWithValue("@coverNote", coverNote.Trim());
            return command.ExecuteNonQuery() == 1;
        }
    }
}





