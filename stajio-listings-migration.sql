-- Stajio ilan ve başvuru tabloları
-- Mevcut users tablosunu silmez veya değiştirmez.
USE stajio;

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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
