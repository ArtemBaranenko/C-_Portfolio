-- MySQL dump 10.13  Distrib 8.0.43, for macos15.4 (arm64)
--
-- Host: localhost    Database: AB_ictprg431
-- ------------------------------------------------------
-- Server version	8.0.43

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
-- Table structure for table `clients`
--

DROP TABLE IF EXISTS `clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clients` (
  `client_id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `client_name` varchar(64) NOT NULL DEFAULT (_utf8mb4'ERROR'),
  `branch_id` int DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`client_id`)
) ENGINE=InnoDB AUTO_INCREMENT=407 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clients`
--

LOCK TABLES `clients` WRITE;
/*!40000 ALTER TABLE `clients` DISABLE KEYS */;
INSERT INTO `clients` VALUES (400,'Dunmore Hoghschool',2,'2025-09-09 07:08:36',NULL),(401,'Lackawana Country',2,'2025-09-09 07:08:36',NULL),(402,'FedEx',3,'2025-09-09 07:08:36',NULL),(403,'John Daly Law, LLC',3,'2025-09-09 07:08:36',NULL),(404,'Scranton Whitepages',2,'2025-09-09 07:08:36',NULL),(405,'Times Newspaper',3,'2025-09-09 07:08:36',NULL),(406,'FedEx',2,'2025-09-09 07:08:36',NULL);
/*!40000 ALTER TABLE `clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `working_with`
--

DROP TABLE IF EXISTS `working_with`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `working_with` (
  `employee_id` bigint unsigned NOT NULL,
  `client_id` bigint unsigned NOT NULL,
  `total_sales` bigint unsigned DEFAULT (0),
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`employee_id`,`client_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `working_with`
--

LOCK TABLES `working_with` WRITE;
/*!40000 ALTER TABLE `working_with` DISABLE KEYS */;
INSERT INTO `working_with` VALUES (102,401,267000,'2025-09-09 07:19:34',NULL),(102,406,15000,'2025-09-09 07:19:34',NULL),(105,400,55000,'2025-09-09 07:19:34',NULL),(105,404,33000,'2025-09-09 07:19:34',NULL),(105,406,130000,'2025-09-09 07:19:34',NULL),(107,403,5000,'2025-09-09 07:19:34',NULL),(107,405,26000,'2025-09-09 07:19:34',NULL),(108,402,22500,'2025-09-09 07:19:34',NULL),(108,403,12000,'2025-09-09 07:19:34',NULL);
/*!40000 ALTER TABLE `working_with` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `branch_supplier`
--

DROP TABLE IF EXISTS `branch_supplier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `branch_supplier` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `branch_id` bigint unsigned NOT NULL DEFAULT (_utf8mb4'ERROR'),
  `supplier_name` varchar(255) NOT NULL DEFAULT (_utf8mb4'ERROR'),
  `product_supplied` varchar(255) NOT NULL DEFAULT (_utf8mb4'ERROR'),
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  `manager_name` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `branch_supplier`
--

LOCK TABLES `branch_supplier` WRITE;
/*!40000 ALTER TABLE `branch_supplier` DISABLE KEYS */;
INSERT INTO `branch_supplier` VALUES (1,2,'Hammer Mill','Paper','2025-09-09 07:21:18','2025-09-11 10:24:12','Michael'),(2,2,'Uni-Ball','Writing Instruments','2025-09-09 07:21:18','2025-09-11 10:24:12','Michael'),(3,3,'Patriot Paper','Paper','2025-09-09 07:21:18','2025-09-11 10:24:12','Josh'),(4,2,'J. T. Forms & Labels','Custom Forms','2025-09-09 07:21:18','2025-09-11 10:24:12','Michael'),(5,3,'Uni-Ball','Writing Instruments','2025-09-09 07:21:18','2025-09-11 10:24:12','Josh'),(6,3,'Hammer Mill','Paper','2025-09-09 07:21:18','2025-09-11 10:24:12','Josh'),(7,3,'Stamford Labels','Custom Forms','2025-09-09 07:21:18','2025-09-11 10:24:12','Josh');
/*!40000 ALTER TABLE `branch_supplier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `employees`
--

DROP TABLE IF EXISTS `employees`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employees` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `given_name` varchar(255) DEFAULT NULL,
  `family_name` varchar(255) NOT NULL,
  `date_of_birth` date NOT NULL,
  `gender_identity` char(1) DEFAULT NULL,
  `gross_salary` bigint DEFAULT (0),
  `supervisor_id` bigint unsigned DEFAULT NULL,
  `branch_id` bigint unsigned NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=113 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `employees`
--

LOCK TABLES `employees` WRITE;
/*!40000 ALTER TABLE `employees` DISABLE KEYS */;
INSERT INTO `employees` VALUES (102,'Michael','Scott','1964-03-15','O',75000,100,2,'2025-09-09 07:01:52',NULL),(103,'Angela','Martin','1971-06-25','F',63000,102,2,'2025-09-09 07:01:52',NULL),(104,'Kelly','Kapoor','1980-02-05','O',55000,102,2,'2025-09-09 07:01:52',NULL),(105,'Stanley','Hudson','1958-02-19','M',69000,102,2,'2025-09-09 07:01:52',NULL),(106,'Josh','Porter','1969-09-05','M',78000,100,3,'2025-09-09 07:01:52',NULL),(107,'Andy','Bernard','2025-12-07','M',0,106,2,'2025-09-09 07:01:52','2025-12-07 00:55:55'),(108,'Jen','Halpert','2025-12-07','F',777777,106,3,'2025-09-09 07:01:52','2025-12-07 11:59:00');
/*!40000 ALTER TABLE `employees` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `branches`
--

DROP TABLE IF EXISTS `branches`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `branches` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `branch_name` varchar(255) NOT NULL DEFAULT (_utf8mb4'ERROR'),
  `manager_id` bigint unsigned DEFAULT (0),
  `manager_starts_at` date NOT NULL DEFAULT (_utf8mb4'1970-01-01'),
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `branches`
--

LOCK TABLES `branches` WRITE;
/*!40000 ALTER TABLE `branches` DISABLE KEYS */;
INSERT INTO `branches` VALUES (1,'Corporate',100,'2006-02-09','2025-09-09 07:05:29',NULL),(2,'Scranton',102,'1992-04-06','2025-09-09 07:05:29',NULL),(3,'Stamford',106,'1998-02-13','2025-09-09 07:05:29',NULL);
/*!40000 ALTER TABLE `branches` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-02-09 22:17:52
