-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1:3306
-- Létrehozás ideje: 2026. Nov 30. 08:43
-- Kiszolgáló verziója: 8.4.7
-- PHP verzió: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `muhelynaplo`
--
CREATE DATABASE IF NOT EXISTS `muhelynaplo` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hu_0900_ai_ci;
USE `muhelynaplo`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `autok`
--

DROP TABLE IF EXISTS `autok`;
CREATE TABLE IF NOT EXISTS `autok` (
  `id` int NOT NULL AUTO_INCREMENT,
  `felhasznalo_id` int NOT NULL,
  `rendszam` varchar(10) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `marka` varchar(50) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `tipus` varchar(50) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `rendszam` (`rendszam`),
  KEY `fk_autok_felhasznalok` (`felhasznalo_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hu_0900_ai_ci;

--
-- A tábla adatainak kiíratása `autok`
--

INSERT INTO `autok` (`id`, `felhasznalo_id`, `rendszam`, `marka`, `tipus`) VALUES
(1, 1, 'ABC-123', 'ford', 'focus');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `felhasznalok`
--

DROP TABLE IF EXISTS `felhasznalok`;
CREATE TABLE IF NOT EXISTS `felhasznalok` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nev` varchar(100) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `email` varchar(100) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `telefonszam` varchar(20) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `jelszo_hash` varchar(255) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `szerepkor` enum('ugyfel','szerelo') COLLATE utf8mb4_hu_0900_ai_ci NOT NULL DEFAULT 'ugyfel',
  PRIMARY KEY (`id`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hu_0900_ai_ci;

--
-- A tábla adatainak kiíratása `felhasznalok`
--

INSERT INTO `felhasznalok` (`id`, `nev`, `email`, `telefonszam`, `jelszo_hash`, `szerepkor`) VALUES
(1, 'Kovács Béla', 'bela@email.hu', '06301234567', '$2a$11$kK48Ikuyo/LI1PfmNKFEteNw/UYjVRxyVGvKh5WJzrXVume18z/oS', 'ugyfel'),
(3, 'Szabó Sándor', 'sanyi@muhely.hu', '06301112233', '$2a$11$d3RlOJLJIOuopaU7200neeDjfh8M3DV2RPnPyWkAGpF3Y/o4EzcZm', 'szerelo'),
(4, 'Kiss Péter ', 'peter@muhely.hu', '06305556677', '$2a$11$.wOJVqpimFbtJlkVx9.IwuD0rC8mYSeBd1OctoVQ2AXXHOnx/Yj3e', 'szerelo');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `munkalapok`
--

DROP TABLE IF EXISTS `munkalapok`;
CREATE TABLE IF NOT EXISTS `munkalapok` (
  `id` int NOT NULL AUTO_INCREMENT,
  `auto_id` int NOT NULL,
  `hiba_leiras` varchar(500) COLLATE utf8mb4_hu_0900_ai_ci NOT NULL,
  `elvegzett_munka` text COLLATE utf8mb4_hu_0900_ai_ci,
  `osszeg` int DEFAULT NULL,
  `statusz` enum('felveve','folyamatban','kesz') COLLATE utf8mb4_hu_0900_ai_ci NOT NULL DEFAULT 'felveve',
  `letrehozva` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `fk_munkalapok_autok` (`auto_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hu_0900_ai_ci;

--
-- A tábla adatainak kiíratása `munkalapok`
--

INSERT INTO `munkalapok` (`id`, `auto_id`, `hiba_leiras`, `elvegzett_munka`, `osszeg`, `statusz`, `letrehozva`) VALUES
(1, 1, 'Kopog a futómű', 'megcsináltuk', 32000, 'kesz', '2026-11-30 09:00:44');

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `autok`
--
ALTER TABLE `autok`
  ADD CONSTRAINT `fk_autok_felhasznalok` FOREIGN KEY (`felhasznalo_id`) REFERENCES `felhasznalok` (`id`);

--
-- Megkötések a táblához `munkalapok`
--
ALTER TABLE `munkalapok`
  ADD CONSTRAINT `fk_munkalapok_autok` FOREIGN KEY (`auto_id`) REFERENCES `autok` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
