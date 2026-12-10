-- Edzőterem - teljes adatbázis export (gymdb)
-- CREATE DATABASE utasítással

CREATE DATABASE IF NOT EXISTS `gymdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `gymdb`;

DROP TABLE IF EXISTS `memberlesson`;
DROP TABLE IF EXISTS `lessons`;
DROP TABLE IF EXISTS `members`;

CREATE TABLE `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45');

CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int NOT NULL,
  `Level` varchar(30) NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('a1b2c3d4-e5f6-7890-abcd-ef1234567890', 'Jóga alapok', 'Kovács Anna', 60, 'Kezdő', '2026-11-01 10:00:00'),
('b2c3d4e5-f6a7-8901-bcde-f12345678901', 'Spinning', 'Nagy Péter', 45, 'Középhaladó', '2026-11-02 11:00:00'),
('c3d4e5f6-a7b8-9012-cdef-123456789012', 'Pilates', 'Szabó Eszter', 50, 'Haladó', '2026-11-03 12:00:00'),
('d4e5f6a7-b8c9-0123-def0-234567890123', 'CrossFit', 'Tóth Gábor', 55, 'Haladó', '2026-11-04 13:00:00'),
('e5f6a7b8-c9d0-1234-ef01-345678901234', 'Aerobic', 'Horváth Judit', 40, 'Kezdő', '2026-11-05 14:00:00'),
('f6a7b8c9-d0e1-2345-f012-456789012345', 'TRX edzés', 'Varga István', 45, 'Középhaladó', '2026-11-06 15:00:00');

CREATE TABLE `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL,
  PRIMARY KEY (`MemberId`,`LessonId`),
  KEY `LessonId` (`LessonId`),
  CONSTRAINT `memberlesson_ibfk_1` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `memberlesson_ibfk_2` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `memberlesson` (`MemberId`, `LessonId`) VALUES
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'a1b2c3d4-e5f6-7890-abcd-ef1234567890'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'b2c3d4e5-f6a7-8901-bcde-f12345678901'),
('42342b60-476d-5ec3-8853-230fe538914e', 'a1b2c3d4-e5f6-7890-abcd-ef1234567890'),
('42342b60-476d-5ec3-8853-230fe538914e', 'c3d4e5f6-a7b8-9012-cdef-123456789012'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'd4e5f6a7-b8c9-0123-def0-234567890123'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'e5f6a7b8-c9d0-1234-ef01-345678901234'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'f6a7b8c9-d0e1-2345-f012-456789012345'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'b2c3d4e5-f6a7-8901-bcde-f12345678901');
