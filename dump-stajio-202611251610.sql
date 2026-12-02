-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: stajio
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `applications`
--

DROP TABLE IF EXISTS `applications`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `applications` (
  `ApplicationID` int NOT NULL,
  `IntershipID` int NOT NULL,
  `StudentID` int NOT NULL,
  `ApplicationDate` datetime NOT NULL,
  `Status` varchar(30) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  PRIMARY KEY (`ApplicationID`),
  UNIQUE KEY `uq_student_instership` (`StudentID`,`IntershipID`),
  KEY `applications_interships_FK` (`IntershipID`),
  CONSTRAINT `applications_interships_FK` FOREIGN KEY (`IntershipID`) REFERENCES `interships` (`IntershipID`),
  CONSTRAINT `applications_students_FK` FOREIGN KEY (`StudentID`) REFERENCES `students` (`StudentID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `applications`
--

LOCK TABLES `applications` WRITE;
/*!40000 ALTER TABLE `applications` DISABLE KEYS */;
/*!40000 ALTER TABLE `applications` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `companies`
--

DROP TABLE IF EXISTS `companies`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `companies` (
  `CompanyID` int NOT NULL,
  `UserID` int NOT NULL,
  `Industry` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci NOT NULL,
  `Website` varchar(255) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `ContactPerson` varchar(45) COLLATE utf8mb4_turkish_ci NOT NULL,
  `ContactNumber` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci NOT NULL,
  `ContactMail` varchar(45) CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci NOT NULL,
  `Location` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci NOT NULL,
  `Name` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `TaxNumber` varchar(30) COLLATE utf8mb4_turkish_ci NOT NULL,
  PRIMARY KEY (`CompanyID`),
  KEY `fk_companies_users` (`UserID`),
  CONSTRAINT `fk_companies_users` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `companies`
--

LOCK TABLES `companies` WRITE;
/*!40000 ALTER TABLE `companies` DISABLE KEYS */;
/*!40000 ALTER TABLE `companies` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `interships`
--

DROP TABLE IF EXISTS `interships`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `interships` (
  `IntershipID` int NOT NULL,
  `CompanyID` int NOT NULL,
  `Title` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Description` text COLLATE utf8mb4_turkish_ci NOT NULL,
  `Department` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `City` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Quota` int DEFAULT NULL,
  `Requirements` text COLLATE utf8mb4_turkish_ci,
  `CreatedAt` datetime NOT NULL,
  `ApplicationDeadline` date NOT NULL,
  PRIMARY KEY (`IntershipID`),
  KEY `interships_companies_FK` (`CompanyID`),
  CONSTRAINT `interships_companies_FK` FOREIGN KEY (`CompanyID`) REFERENCES `companies` (`CompanyID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `interships`
--

LOCK TABLES `interships` WRITE;
/*!40000 ALTER TABLE `interships` DISABLE KEYS */;
/*!40000 ALTER TABLE `interships` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `students`
--

DROP TABLE IF EXISTS `students`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `students` (
  `StudentID` int NOT NULL,
  `UserID` int NOT NULL,
  `School` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Department` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `ClassLevel` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `PhoneNumber` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL,
  `DateofBirth` datetime NOT NULL,
  `Gender` varchar(20) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `Address` varchar(200) COLLATE utf8mb4_turkish_ci NOT NULL,
  `CVPath` varchar(100) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `Name` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `Surname` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  PRIMARY KEY (`StudentID`),
  KEY `fk_students_users` (`UserID`),
  CONSTRAINT `fk_students_users` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `students`
--

LOCK TABLES `students` WRITE;
/*!40000 ALTER TABLE `students` DISABLE KEYS */;
/*!40000 ALTER TABLE `students` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `UserID` int NOT NULL AUTO_INCREMENT,
  `Email` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `PasswordHash` varchar(255) COLLATE utf8mb4_turkish_ci NOT NULL,
  `UserType` enum('Student','Company') COLLATE utf8mb4_turkish_ci NOT NULL,
  `CreatedAt` datetime DEFAULT NULL,
  `Username` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  PRIMARY KEY (`UserID`),
  UNIQUE KEY `uq_users_email` (`Email`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'denemeogrenci@example.com','$2a$11$GbfKwCcSjiG8pxuu2nfuteLrjzBInu3FYQ/2AHE5FR5/K5dOt6wHq','Student',NULL,'denemeogrenci');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'stajio'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-25 16:10:11



