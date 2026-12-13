-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: mydb
-- ------------------------------------------------------
-- Server version	8.4.7

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `categories_id` int NOT NULL AUTO_INCREMENT,
  `categories_name` varchar(45) NOT NULL,
  PRIMARY KEY (`categories_id`)
) ENGINE=InnoDB AUTO_INCREMENT=56 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'Горные велосипеды (MTB)'),(2,'Шоссейные велосипеды'),(3,'Городские велосипеды'),(4,'Детские велосипеды'),(5,'BMX велосипеды'),(6,'Электровелосипеды'),(7,'Гравийные велосипеды'),(8,'Туристические велосипеды'),(9,'Складные велосипеды'),(10,'Горные двухподвесные'),(11,'Горные хардтейлы'),(12,'Шоссейные аэродинамические'),(13,'Шоссейные эндуранс'),(14,'Городские круизеры'),(15,'Городские гибриды'),(16,'Детские трёхколёсные'),(17,'Детские беговелы'),(18,'Электрогорные'),(19,'Электрошоссейные'),(20,'Велокроссовые'),(22,'Горные велосипеды (MTB)'),(23,'Шоссейные велосипеды'),(24,'Городские велосипеды'),(49,'BMX велосипеды'),(50,'Горные хардтейлы');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `countries`
--

DROP TABLE IF EXISTS `countries`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `countries` (
  `country_id` int NOT NULL AUTO_INCREMENT,
  `country_name` varchar(45) NOT NULL,
  PRIMARY KEY (`country_id`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `countries`
--

LOCK TABLES `countries` WRITE;
/*!40000 ALTER TABLE `countries` DISABLE KEYS */;
INSERT INTO `countries` VALUES (1,'США'),(2,'Тайвань'),(3,'Швейцария'),(4,'Германия'),(5,'Италия'),(6,'Канада'),(7,'Испания'),(8,'Россия');
/*!40000 ALTER TABLE `countries` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `manifacturer`
--

DROP TABLE IF EXISTS `manifacturer`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `manifacturer` (
  `manifacturer_id` int NOT NULL AUTO_INCREMENT,
  `manifacturer_name` varchar(45) NOT NULL,
  `country_id` int NOT NULL,
  PRIMARY KEY (`manifacturer_id`),
  KEY `fk_manifacturer_country` (`country_id`),
  CONSTRAINT `fk_manifacturer_country` FOREIGN KEY (`country_id`) REFERENCES `countries` (`country_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=33 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `manifacturer`
--

LOCK TABLES `manifacturer` WRITE;
/*!40000 ALTER TABLE `manifacturer` DISABLE KEYS */;
INSERT INTO `manifacturer` VALUES (1,'Trek',1),(2,'Specialized',1),(3,'Giant',2),(4,'Cannondale1',1),(5,'Scott',3),(6,'Merida',2),(7,'Cube',4),(8,'Canyon',4),(9,'Bianchi',5),(10,'Pinarello',5),(11,'Colnago',5),(12,'Santa Cruz',1),(14,'Kona',1),(15,'Norco',6),(16,'Rocky Mountain',6),(17,'Focus',4),(18,'Ghost',4),(19,'Orbea',7),(20,'BH',7),(21,'Marin',1),(22,'GT',1),(23,'Jamis',1),(24,'Stels',8),(25,'Forward',8),(29,'Canyon333',4),(31,'Ghost',4),(32,'Trek',1);
/*!40000 ALTER TABLE `manifacturer` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `models`
--

DROP TABLE IF EXISTS `models`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `models` (
  `models_id` int NOT NULL AUTO_INCREMENT,
  `models_name` varchar(45) NOT NULL,
  PRIMARY KEY (`models_id`)
) ENGINE=InnoDB AUTO_INCREMENT=71 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `models`
--

LOCK TABLES `models` WRITE;
/*!40000 ALTER TABLE `models` DISABLE KEYS */;
INSERT INTO `models` VALUES (1,'SPEC-ALLEZ'),(2,'GIANT-ESC3'),(3,'STELS-NAV'),(4,'GT-PERF'),(5,'CUBE-REACT'),(6,'CANYON-GRAIL'),(7,'KONA-SUTRA'),(8,'FWD-COMP'),(9,'TREK-VERVE'),(10,'SPEC-ROCK'),(11,'GIANT-PROPEL'),(12,'CANN-SYNAPSE'),(13,'SCOTT-SUBCROSS'),(14,'MER-CROSSWAY'),(15,'STELS-TRI'),(16,'FWD-RUN'),(17,'CUBE-STEREO'),(18,'BIAN-IMPULSO'),(19,'RIDLEY-XNIGHT'),(20,'MER-BIGNINE'),(21,'BIAN-VIA111'),(22,'MARIN-NIC'),(23,'FWD-APACHE24'),(24,'KONA-SHRED'),(25,'BIAN-CSPORT'),(26,'COLNAGO-V3'),(27,'GHOST-SQUARE'),(28,'STELS-MISS'),(29,'FOCUS-JAM2'),(30,'ORB-TERRA'),(31,'JAMIS-AUR'),(32,'GIANT-EXP'),(33,'SC-HT'),(34,'NORCO-FLUID'),(35,'PINA-DOGMA'),(36,'TREK-DOMANE'),(37,'ELECTRA-TOWN'),(38,'CUBE-NATURE'),(39,'PUKY-TRI'),(40,'STRIDER-RUN'),(41,'HAIBIKE-ALL'),(42,'ORB-GAIN'),(43,'GIANT-TCX'),(44,'FOCUS-WHIST'),(45,'SCOTT-ADDICT'),(46,'BIAN-CSPORT'),(47,'MER-MATTSJ'),(48,'SPEC-PSER'),(49,'TREK-VERVE'),(69,'CUBE-STEREO');
/*!40000 ALTER TABLE `models` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order`
--

DROP TABLE IF EXISTS `order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order` (
  `order_id` int NOT NULL AUTO_INCREMENT,
  `order_date` varchar(45) NOT NULL,
  `order_price` decimal(10,2) NOT NULL,
  `users_id` int NOT NULL,
  `status_id` int NOT NULL,
  PRIMARY KEY (`order_id`),
  KEY `fk_order_status` (`status_id`),
  KEY `fk_order_users` (`users_id`),
  CONSTRAINT `fk_order_status` FOREIGN KEY (`status_id`) REFERENCES `status_order` (`status_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_order_users` FOREIGN KEY (`users_id`) REFERENCES `users` (`users_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=70 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order`
--

LOCK TABLES `order` WRITE;
/*!40000 ALTER TABLE `order` DISABLE KEYS */;
INSERT INTO `order` VALUES (2,'2026-01-06',120000.00,7,1),(4,'2026-01-08',15000.00,8,3),(5,'2026-10-09',45000.00,9,2),(6,'2026-10-10',250000.00,9,1),(7,'2026-11-11',180000.00,10,2),(8,'2026-11-12',140000.00,10,1),(9,'2026-10-13',35000.00,7,3),(10,'2026-01-14',320000.00,8,2),(11,'2026-09-15',75000.00,9,1),(12,'2026-08-16',280000.00,10,2),(13,'2026-07-17',190000.00,7,2),(14,'2026-06-18',65000.00,8,1),(15,'2026-06-19',70000.00,9,3),(16,'2026-06-20',8000.00,10,2),(17,'2026-07-21',5000.00,7,1),(18,'2026-07-22',350000.00,8,2),(19,'2026-08-23',400000.00,9,1),(20,'2026-09-24',220000.00,10,2),(21,'2026-10-25',70000.00,7,3),(22,'2026-11-26',110000.00,8,1),(23,'2026-11-27',95000.00,9,2),(24,'2026-11-28',25000.00,10,1),(25,'2026-10-29',55000.00,7,2),(26,'2025-12-30',90000.00,8,1),(27,'2025-12-31',300000.00,9,3),(28,'2025-12-01',60000.00,10,2),(29,'2025-11-02',20000.00,7,1),(30,'2025-11-03',380000.00,8,2),(31,'2026-05-04',170000.00,9,1),(32,'2026-04-05',130000.00,10,2),(33,'2025-11-06',45000.00,7,1),(34,'2025-11-07',450000.00,8,3),(35,'2025-11-08',200000.00,9,2),(36,'2026-07-09',550000.00,10,1),(37,'2025-12-10',250000.00,7,2),(38,'2025-12-11',75000.00,8,1),(39,'2025-12-12',68000.00,9,2),(40,'2025-12-13',12000.00,10,1),(41,'2025-12-14',7000.00,7,3),(42,'2026-05-15',420000.00,8,1),(43,'2026-05-16',350000.00,9,2),(44,'2026-03-17',180000.00,10,1),(45,'2026-02-18',55000.00,7,2),(46,'2026-01-19',270000.00,8,2),(47,'2025-12-20',85000.00,9,2),(48,'2025-11-21',28000.00,10,1),(49,'2025-11-22',65000.00,7,2),(50,'2026-02-23',220000.00,8,1),(61,'2026-11-29',314500.00,1,1),(62,'2026-11-29',94500.00,1,1),(63,'2026-11-29',64500.00,1,1),(64,'2026-11-29',750000.00,1,1),(65,'2026-11-29',314500.00,1,1),(66,'2026-11-29',370000.00,1,1),(67,'2026-11-29',336500.00,1,1),(68,'2026-12-03',518000.00,8,1),(69,'2026-12-03',495008.10,1,1);
/*!40000 ALTER TABLE `order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `item_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `products_id` int NOT NULL,
  `count` int NOT NULL,
  `price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`item_id`),
  KEY `fk_items_order` (`order_id`),
  KEY `fk_items_products` (`products_id`),
  CONSTRAINT `fk_items_order` FOREIGN KEY (`order_id`) REFERENCES `order` (`order_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_items_products` FOREIGN KEY (`products_id`) REFERENCES `products` (`products_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=88 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,2,2,2,120000.00),(3,4,4,1,15000.00),(4,5,5,2,45000.00),(5,6,6,2,250000.00),(6,7,7,1,180000.00),(7,8,8,1,140000.00),(8,9,9,1,35000.00),(9,10,10,1,320000.00),(10,11,11,1,75000.00),(11,12,12,1,280000.00),(12,13,13,1,190000.00),(13,14,14,1,65000.00),(14,15,15,1,70000.00),(15,16,16,2,8000.00),(16,17,17,3,5000.00),(17,18,18,1,350000.00),(18,19,19,1,400000.00),(19,20,20,1,220000.00),(20,21,21,2,70000.00),(21,22,22,2,110000.00),(22,23,23,2,95000.00),(23,24,24,1,25000.00),(24,25,25,1,55000.00),(25,26,26,1,90000.00),(26,27,27,1,300000.00),(27,28,28,1,60000.00),(28,29,29,2,20000.00),(29,30,30,2,380000.00),(30,31,31,1,170000.00),(31,32,32,1,130000.00),(32,33,33,2,45000.00),(33,34,34,1,450000.00),(34,35,35,1,200000.00),(35,36,36,1,550000.00),(36,37,37,3,250000.00),(37,38,38,1,75000.00),(38,39,39,1,68000.00),(39,40,40,3,12000.00),(40,41,41,5,7000.00),(41,42,42,1,420000.00),(42,43,43,1,350000.00),(43,44,44,15,180000.00),(44,45,45,1,55000.00),(45,46,46,1,270000.00),(46,47,47,12,85000.00),(47,48,48,2,28000.00),(48,49,49,1,65000.00),(49,50,50,3,220000.00),(50,64,6,3,750000.00),(64,65,3,1,49500.00),(65,63,3,1,49500.00),(66,62,3,1,49500.00),(67,61,3,1,49500.00),(68,65,4,1,15000.00),(69,63,4,1,15000.00),(70,61,4,1,15000.00),(71,62,5,1,45000.00),(72,65,6,1,250000.00),(73,61,6,1,250000.00),(79,66,6,1,250000.00),(80,66,2,1,120000.00),(81,67,3,2,99000.00),(82,67,7,1,171000.00),(83,67,15,1,66500.00),(84,68,13,2,380000.00),(85,68,16,1,8000.00),(86,68,32,1,130000.00),(87,69,3,1,495008.10);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `products_id` int NOT NULL AUTO_INCREMENT,
  `products_name` varchar(100) NOT NULL,
  `products_price` decimal(10,2) NOT NULL,
  `products_stock_quantity` int NOT NULL,
  `products_max_speed` int DEFAULT NULL,
  `products_manifacturer_id` int NOT NULL,
  `products_categories_id` int NOT NULL,
  `products_supplier_id` int NOT NULL,
  `product_discount` int NOT NULL,
  `products_image` varchar(255) DEFAULT NULL,
  `products_models_id` int DEFAULT NULL,
  PRIMARY KEY (`products_id`),
  KEY `fk_products_models` (`products_models_id`),
  KEY `fk_products_categories` (`products_categories_id`),
  KEY `fk_products_manifacturer` (`products_manifacturer_id`),
  KEY `fk_products_supplier` (`products_supplier_id`),
  CONSTRAINT `fk_products_categories` FOREIGN KEY (`products_categories_id`) REFERENCES `categories` (`categories_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_products_manifacturer` FOREIGN KEY (`products_manifacturer_id`) REFERENCES `manifacturer` (`manifacturer_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_products_models` FOREIGN KEY (`products_models_id`) REFERENCES `models` (`models_id`),
  CONSTRAINT `fk_products_supplier` FOREIGN KEY (`products_supplier_id`) REFERENCES `supplier` (`supplier_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=94 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (2,'Шоссейный велосипед Specialized Allez',120000.00,210,45,1,1,1,0,'Images\\шоссейный аэро1.jpg',1),(3,'Детский велосипед Stels Navigator1',550009.00,333,25,3,3,3,10,NULL,2),(4,'BMX велосипед GT Performer1223',15000.00,554,15,24,4,21,0,NULL,3),(5,'BMX велосипед GT Performer1223',45000.00,1002,20,22,5,22,0,'Images\\BMX велосипед1.jpg',4),(6,'Электровелосипед Cube Reaction Hybrid',250000.00,200,45,7,6,20,0,NULL,5),(7,'Гравийный велосипед Canyon Grail',180000.00,213,40,8,7,23,5,NULL,6),(8,'Туристический велосипед Kona Sutra',140000.00,354,30,14,8,24,0,NULL,7),(9,'Складной велосипед Forward Compact',35000.00,504,20,25,9,25,0,NULL,8),(10,'Горный двухподвес Trek Fuel EX',320000.00,1234,40,1,10,1,0,NULL,9),(11,'Горный хардтейл Specialized Rockhopper',75000.00,567,30,2,11,2,5,NULL,10),(12,'Шоссейный аэродинамический Giant Propel',280000.00,345,50,3,12,3,0,'Images\\шоссейный аэро.jpg',11),(13,'Шоссейный эндуранс Cannondale Synapse',190000.00,234,45,4,13,4,0,NULL,12),(14,'Городской круизер Scott Sub Cross',65000.00,1235,25,5,14,5,0,NULL,13),(15,'Городской гибрид Merida Crossway',70000.00,267,28,6,15,6,5,NULL,14),(16,'Детский трёхколёсный Stels Tricycle',8000.00,308,10,24,16,21,0,'Images\\дет трехколесный.jpg',15),(17,'Детский беговел Forward Run',5000.00,478,12,25,17,21,0,NULL,16),(18,'Электрогорный Cube Stereo Hybrid',350000.00,578,45,7,18,20,0,'Images\\электровелосипед.jpg',17),(19,'Электрошоссейный Bianchi Impulso E',400000.00,1789,50,9,19,20,0,NULL,18),(20,'Велокроссовый Ridley X-Night',220000.00,207,40,5,20,12,0,NULL,19),(21,'Горный велосипед Merida Big Nine',70000.00,205,30,6,1,6,5,NULL,20),(22,'Шоссейный велосипед Bianchi Via Nirone',110000.00,206,45,9,2,9,0,NULL,21),(23,'Городской велосипед Marin Nicasio',95000.00,376,35,21,3,23,0,NULL,22),(24,'Детский велосипед Forward Apache 24',25000.00,304,20,25,4,25,10,NULL,23),(25,'BMX велосипед Kona Shred',55000.00,301,25,14,5,22,0,NULL,24),(26,'Горный велосипед Cannondale Trail',90000.00,589,30,4,1,4,0,NULL,25),(27,'Шоссейный велосипед Colnago V3',300000.00,543,50,11,2,10,0,NULL,26),(28,'Городской велосипед Ghost Square',60000.00,654,25,18,3,13,0,NULL,27),(29,'Детский велосипед Stels Miss 5000',20000.00,1001,18,24,4,21,0,NULL,28),(30,'Электровелосипед Focus Jam2',380000.00,456,45,17,6,20,0,NULL,29),(31,'Гравийный велосипед Orbea Terra',170000.00,567,40,19,7,23,0,NULL,30),(32,'Туристический велосипед Jamis Aurora',130000.00,234,30,23,8,24,0,'Images\\туристический велосипеж.jpg',31),(33,'Складной велосипед Giant Expressway',45000.00,345,22,3,9,25,0,'Images\\складной.jpg',32),(34,'Горный двухподвес Santa Cruz Hightower',450000.00,1432,45,12,10,12,0,NULL,33),(35,'Горный хардтейл Norco Fluid HT',200000.00,267,40,15,11,13,0,NULL,34),(36,'Шоссейный аэродинамический Pinarello Dogma',550000.00,389,55,10,12,10,0,NULL,35),(37,'Шоссейный эндуранс Trek Domane',250000.00,521,48,1,13,1,0,NULL,36),(38,'Городской круизер Electra Townie',75000.00,231,20,4,14,14,0,NULL,37),(39,'Городской гибрид Cube Nature',68000.00,1009,28,7,15,7,0,NULL,38),(40,'Детский трёхколёсный Puky',12000.00,587,10,7,16,21,0,NULL,39),(41,'Детский беговел Strider',7000.00,313,12,5,17,21,0,NULL,40),(42,'Электрогорный Haibike AllMtn',420000.00,241,45,7,18,20,0,NULL,41),(43,'Электрошоссейный Orbea Gain',350000.00,714,50,19,19,20,0,NULL,42),(44,'Велокроссовый Giant TCX',180000.00,523,40,3,20,12,0,NULL,43),(45,'Горный велосипед Focus Whistler',55000.00,178,30,17,1,13,0,NULL,44),(46,'Шоссейный велосипед Scott Addict',270000.00,678,50,5,2,5,0,NULL,45),(47,'Городской велосипед Bianchi C-Sport',85000.00,590,28,9,3,9,0,NULL,46),(48,'Детский велосипед Merida Matts J',28000.00,1002,20,6,4,6,0,NULL,47),(49,'BMX велосипед Specialized P.Series',65000.00,1002,25,2,5,22,0,NULL,48),(50,'Электровелосипед Trek Verve',220000.00,698,32,1,6,20,0,NULL,49),(91,'BMX велосипед GT Performer1',45000.00,356,20,22,5,22,0,NULL,4),(93,'BMX велосипед GT Performer1223',550009.00,256,25,3,3,3,0,NULL,2);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `role`
--

DROP TABLE IF EXISTS `role`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `role` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_name` varchar(45) NOT NULL,
  PRIMARY KEY (`role_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `role`
--

LOCK TABLES `role` WRITE;
/*!40000 ALTER TABLE `role` DISABLE KEYS */;
INSERT INTO `role` VALUES (1,'Администратор'),(2,'Товаровед'),(3,'Продавец');
/*!40000 ALTER TABLE `role` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `status_order`
--

DROP TABLE IF EXISTS `status_order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `status_order` (
  `status_id` int NOT NULL AUTO_INCREMENT,
  `status_name` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`status_id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `status_order`
--

LOCK TABLES `status_order` WRITE;
/*!40000 ALTER TABLE `status_order` DISABLE KEYS */;
INSERT INTO `status_order` VALUES (1,'новый'),(2,'завершён'),(3,'отменен');
/*!40000 ALTER TABLE `status_order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supplier`
--

DROP TABLE IF EXISTS `supplier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supplier` (
  `supplier_id` int NOT NULL AUTO_INCREMENT,
  `supplier_name` varchar(45) NOT NULL,
  `supplier_contact` varchar(50) NOT NULL,
  PRIMARY KEY (`supplier_id`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supplier`
--

LOCK TABLES `supplier` WRITE;
/*!40000 ALTER TABLE `supplier` DISABLE KEYS */;
INSERT INTO `supplier` VALUES (1,'ООО \"ВелоТрейд\"','+7(495)101-11-11'),(2,'ООО \"СпортДистрибуция\"','+7(495)102-22-22'),(3,'ИП Велосипедистов А.А.','+7(916)103-33-33'),(4,'ООО \"БайкМастер1\"','+7(812)104-44-44'),(5,'ЗАО \"Два Колеса\"','+7(495)105-55-55'),(6,'ООО \"Педаль Плюс\"','+7(800)106-66-66'),(7,'ООО \"Велоимпорт\"','+7(495)107-77-77'),(8,'ИП Крутящий П.П.','+7(903)108-88-88'),(9,'ООО \"Трек-Снаб\"','+7(499)109-99-99'),(10,'ООО \"Спеш-Дистрибуция\"','+7(495)110-10-10'),(11,'ООО \"Джайнт Рус\"','+7(812)111-11-22'),(12,'АО \"Шоссе-Опт\"','+7(495)112-12-23'),(13,'ООО \"Маунтинбайк\"','+7(800)113-13-24'),(14,'ИП Гонщиков Г.Г.','+7(925)114-14-25'),(15,'ООО \"ВелоКомпонент222\"','+7(495)115-15-26'),(16,'ООО \"Шины и Камеры\"','+7(499)116-16-27'),(17,'ООО \"Велоэкипировка\"','+7(812)117-17-28'),(18,'ИП Шлемов Ш.Ш.','+7(916)118-18-29'),(19,'ООО \"Свет и Заряд\"','+7(495)119-19-30'),(20,'ООО \"Электробайк\"','+7(800)120-20-31'),(21,'ООО \"Детский Велосипед\"','+7(495)121-21-32'),(22,'ООО \"BMX-Стор\"','+7(499)122-22-33'),(23,'ООО \"Гравий-Трейд\"','+7(812)123-23-34'),(24,'ИП Туристов Т.Т.','+7(903)124-24-35'),(25,'ООО \"Складной Мир\"','+7(495)125-25-36'),(31,'ООО \"Маунтинбайк333\"','+7(800)113-13-24');
/*!40000 ALTER TABLE `supplier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `users_id` int NOT NULL AUTO_INCREMENT,
  `users_fio` varchar(60) NOT NULL,
  `users_phone` varchar(12) NOT NULL,
  `users_login` varchar(25) NOT NULL,
  `users_password` varchar(64) NOT NULL,
  `users_role_id` int NOT NULL,
  PRIMARY KEY (`users_id`),
  KEY `fk_users_role` (`users_role_id`),
  CONSTRAINT `fk_users_role` FOREIGN KEY (`users_role_id`) REFERENCES `role` (`role_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Велосипедов Алексей Петрович','+79001112233','admin1','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',1),(2,'Покрышкина Мария Сергеевна','+79002223344','admin2','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',1),(3,'Цепной Дмитрий Андреевич','+79003334455','admin3','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',1),(4,'Раманова Елена Владимировна','+79004445566','tovar1','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',2),(5,'Педальный Игорь Олегович','+79005556677','tovar2','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',2),(7,'Рулевой Сергей Николаевич','+79007778899','prod1','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',3),(8,'Тормозная Ольга Дмитриевна','+79008889900','prod2','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',3),(9,'Скоростной Павел Викторович','+79009990011','prod3','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',3),(10,'Шоссейная Татьяна Юрьевна','+79000001122','prod4','c63c294a92e253e7f7a3e5417a95e6ae598b68d82d5136d18c8fa9d992474799',3),(20,'Велосипедов Алексей Петрович','+79001112233','qwerty1234','17f80754644d33ac685b0842a402229adbb43fc9312f7bdf36ba24237a1f1ffb',1);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `write_offs`
--

DROP TABLE IF EXISTS `write_offs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `write_offs` (
  `write_off_id` int NOT NULL AUTO_INCREMENT,
  `write_off_date` datetime NOT NULL,
  `user_fio` varchar(150) NOT NULL,
  `products_id` int NOT NULL,
  `product_name` varchar(150) NOT NULL,
  `quantity` int NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `total_sum` decimal(10,2) NOT NULL,
  `reason` varchar(200) NOT NULL,
  PRIMARY KEY (`write_off_id`),
  KEY `fk_write_offs_products` (`products_id`),
  CONSTRAINT `fk_write_offs_products` FOREIGN KEY (`products_id`) REFERENCES `products` (`products_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `write_offs`
--

LOCK TABLES `write_offs` WRITE;
/*!40000 ALTER TABLE `write_offs` DISABLE KEYS */;
INSERT INTO `write_offs` VALUES (1,'2026-12-13 19:39:45','Раманова Елена Владимировна',4,'BMX велосипед GT Performer1223',1,15000.00,15000.00,'Заводской брак'),(2,'2026-12-13 19:39:45','Раманова Елена Владимировна',49,'BMX велосипед Specialized P.Series',3,65000.00,195000.00,'Заводской брак');
/*!40000 ALTER TABLE `write_offs` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-13 19:43:59
