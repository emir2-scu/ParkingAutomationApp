CREATE DATABASE ParkingAutomationDB;
GO

USE ParkingAutomationDB;
GO

CREATE TABLE Users(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50),
    Password NVARCHAR(50)
);
GO

CREATE TABLE Vehicles(
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    Plate NVARCHAR(20),
    Brand NVARCHAR(50),
    Color NVARCHAR(30),
    VehicleType NVARCHAR(30)
);
GO

CREATE TABLE ParkingSpots(
    SpotID INT PRIMARY KEY IDENTITY(1,1),
    SpotNumber NVARCHAR(20),
    Status NVARCHAR(20)
);
GO

CREATE TABLE ParkingTransactions(
    TransactionID INT PRIMARY KEY IDENTITY(1,1),
    VehicleID INT,
    SpotID INT,
    EntryTime DATETIME,
    ExitTime DATETIME NULL,
    Fee DECIMAL(10,2),
    IsPaid BIT,

    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID),
    FOREIGN KEY (SpotID) REFERENCES ParkingSpots(SpotID)
);
GO

CREATE TABLE Subscribers(
    SubscriberID INT PRIMARY KEY IDENTITY(1,1),
    VehicleID INT,
    StartDate DATE,
    EndDate DATE,

    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID)
);
GO

CREATE TABLE Payments(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    TransactionID INT,
    PaymentAmount DECIMAL(10,2),
    PaymentDate DATETIME,
    PaymentType NVARCHAR(30),

    FOREIGN KEY (TransactionID) REFERENCES ParkingTransactions(TransactionID)
);
GO

INSERT INTO Users (Username, Password)
VALUES ('admin', '1234');
GO