CREATE DATABASE LostandFound;
USE LostandFound;

CREATE TABLE LostItems (
    ItemID INT AUTO_INCREMENT PRIMARY KEY,
    ItemCode VARCHAR(50) UNIQUE NOT NULL,
    ItemName VARCHAR(100) NOT NULL,
    Description VARCHAR(255),
    LocationFound VARCHAR(100),
    DateReported DATE,
    Status VARCHAR(20),
    QRCodeData TEXT
);
