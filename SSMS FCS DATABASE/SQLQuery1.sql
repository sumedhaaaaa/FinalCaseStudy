CREATE DATABASE FlightDB;
GO

USE FlightDB;
GO

CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Password NVARCHAR(200) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Passenger')),
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Flights
(
    FlightId INT PRIMARY KEY IDENTITY(1,1),
    FlightNumber NVARCHAR(20) NOT NULL UNIQUE,
    Source NVARCHAR(100) NOT NULL,
    Destination NVARCHAR(100) NOT NULL,
    DepartureTime DATETIME NOT NULL,
    ArrivalTime DATETIME NOT NULL,
    TotalSeats INT NOT NULL CHECK (TotalSeats > 0),
    AvailableSeats INT NOT NULL CHECK (AvailableSeats >= 0),
    Fare DECIMAL(10,2) NOT NULL CHECK (Fare > 0),
    CreatedDate DATETIME DEFAULT GETDATE()
);


CREATE TABLE Bookings
(
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    FlightId INT NOT NULL,
    NoOfSeats INT NOT NULL CHECK (NoOfSeats > 0),
    TotalAmount DECIMAL(10,2) NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Booked','Cancelled')),

    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (FlightId) REFERENCES Flights(FlightId)
);

ALTER TABLE Bookings
ADD TripType NVARCHAR(20) NULL,
    TravelClass NVARCHAR(30) NULL,
    SpecialFare NVARCHAR(30) NULL,
    DepartureDate DATE NULL,
    ReturnDate DATE NULL;

INSERT INTO Users (Name, Email, Password, Role)
VALUES ('Admin', 'admin@gmail.com', 'admin123', 'Admin');

--------------------------------------------------------------------------------------USER PROCEDURES
-----------------------------------------Register Passenger
CREATE PROCEDURE sp_RegisterPassenger
    @Name NVARCHAR(100),
    @Email NVARCHAR(150),
    @Password NVARCHAR(200)
AS
BEGIN
    INSERT INTO Users (Name, Email, Password, Role)
    VALUES (@Name, @Email, @Password, 'Passenger');
END

---------------------------------------------------------------Login User
CREATE PROCEDURE sp_LoginUser
    @Email NVARCHAR(150),
    @Password NVARCHAR(200)
AS
BEGIN
    SELECT * FROM Users
    WHERE Email = @Email AND Password = @Password;
END


--------------------------------------------------------FLIGHT PROCEDURES (ADMIN)
CREATE PROCEDURE sp_AddFlight
    @FlightNumber NVARCHAR(20),
    @Source NVARCHAR(100),
    @Destination NVARCHAR(100),
    @DepartureTime DATETIME,
    @ArrivalTime DATETIME,
    @TotalSeats INT,
    @Fare DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Flights
    (FlightNumber, Source, Destination, DepartureTime, ArrivalTime,
     TotalSeats, AvailableSeats, Fare)
    VALUES
    (@FlightNumber, @Source, @Destination, @DepartureTime, @ArrivalTime,
     @TotalSeats, @TotalSeats, @Fare);
END
-----------------------------------------------------------------------------------Update Flight
CREATE PROCEDURE sp_UpdateFlight
    @FlightId INT,
    @FlightNumber NVARCHAR(20),
    @Source NVARCHAR(100),
    @Destination NVARCHAR(100),
    @DepartureTime DATETIME,
    @ArrivalTime DATETIME,
    @TotalSeats INT,
    @Fare DECIMAL(10,2)
AS
BEGIN
    UPDATE Flights
    SET FlightNumber = @FlightNumber,
        Source = @Source,
        Destination = @Destination,
        DepartureTime = @DepartureTime,
        ArrivalTime = @ArrivalTime,
        TotalSeats = @TotalSeats,
        Fare = @Fare
    WHERE FlightId = @FlightId;
END
-----------------------------------------------------------------Delete Flight

CREATE PROCEDURE sp_DeleteFlight
    @FlightId INT
AS
BEGIN
    DELETE FROM Flights WHERE FlightId = @FlightId;
END

----------------------------------------------------------------Get All Flights
CREATE PROCEDURE sp_GetAllFlights
AS
BEGIN
    SELECT * FROM Flights;
END
-----------------------------------------------------------------Search Flights (Passenger)
CREATE PROCEDURE sp_SearchFlights
    @Source NVARCHAR(100),
    @Destination NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Flights
    WHERE Source = @Source
    AND Destination = @Destination
    AND AvailableSeats > 0;
END


--------------------------------------------------------------------------------------------BOOKING PROCEDURES

----------------------------------------------Book Ticket

CREATE PROCEDURE sp_BookTicket
    @UserId INT,
    @FlightId INT,
    @NoOfSeats INT
AS
BEGIN
    DECLARE @AvailableSeats INT;
    DECLARE @Fare DECIMAL(10,2);

    SELECT @AvailableSeats = AvailableSeats,
           @Fare = Fare
    FROM Flights
    WHERE FlightId = @FlightId;

    IF (@AvailableSeats >= @NoOfSeats)
    BEGIN
        UPDATE Flights
        SET AvailableSeats = AvailableSeats - @NoOfSeats
        WHERE FlightId = @FlightId;

        INSERT INTO Bookings
        (UserId, FlightId, NoOfSeats, TotalAmount, Status)
        VALUES
        (@UserId, @FlightId, @NoOfSeats, @NoOfSeats * @Fare, 'Booked');
    END
END



ALTER PROCEDURE sp_BookTicket
    @UserId INT,
    @FlightId INT,
    @NoOfSeats INT,
    @TripType NVARCHAR(20),
    @TravelClass NVARCHAR(30),
    @SpecialFare NVARCHAR(30),
    @DepartureDate DATE,
    @ReturnDate DATE = NULL
AS
BEGIN
    DECLARE @AvailableSeats INT;
    DECLARE @BaseFare DECIMAL(10,2);
    DECLARE @FinalFare DECIMAL(10,2);

    SELECT @AvailableSeats = AvailableSeats,
           @BaseFare = Fare
    FROM Flights
    WHERE FlightId = @FlightId;

    IF (@AvailableSeats >= @NoOfSeats)
    BEGIN

        -- 🔹 Travel Class Multiplier
        IF (@TravelClass = 'Premium Economy')
            SET @BaseFare = @BaseFare * 1.5;
        ELSE IF (@TravelClass = 'Business')
            SET @BaseFare = @BaseFare * 2;
        ELSE IF (@TravelClass = 'First Class')
            SET @BaseFare = @BaseFare * 3;

        -- 🔹 Special Fare Discount
        IF (@SpecialFare = 'Student')
            SET @BaseFare = @BaseFare * 0.9;  -- 10% discount
        ELSE IF (@SpecialFare = 'Armed Forces')
            SET @BaseFare = @BaseFare * 0.85; -- 15% discount

        -- 🔹 Round Trip Double Price
        IF (@TripType = 'RoundTrip')
            SET @BaseFare = @BaseFare * 2;

        SET @FinalFare = @NoOfSeats * @BaseFare;

        -- Reduce seats
        UPDATE Flights
        SET AvailableSeats = AvailableSeats - @NoOfSeats
        WHERE FlightId = @FlightId;

        -- Insert booking
        INSERT INTO Bookings
        (UserId, FlightId, NoOfSeats, TotalAmount, Status,
         TripType, TravelClass, SpecialFare, DepartureDate, ReturnDate)
        VALUES
        (@UserId, @FlightId, @NoOfSeats, @FinalFare, 'Booked',
         @TripType, @TravelClass, @SpecialFare, @DepartureDate, @ReturnDate);
    END
END

------------------------------------------------------------------------------------Cancel Ticket

CREATE PROCEDURE sp_CancelTicket
    @BookingId INT
AS
BEGIN
    DECLARE @FlightId INT;
    DECLARE @Seats INT;

    SELECT @FlightId = FlightId,
           @Seats = NoOfSeats
    FROM Bookings
    WHERE BookingId = @BookingId
    AND Status = 'Booked';

    UPDATE Flights
    SET AvailableSeats = AvailableSeats + @Seats
    WHERE FlightId = @FlightId;

    UPDATE Bookings
    SET Status = 'Cancelled'
    WHERE BookingId = @BookingId;
END
-------------------------------------------------------------------Get Bookings by Flight (Admin)

CREATE PROCEDURE sp_GetBookingsByFlight
    @FlightId INT
AS
BEGIN
    SELECT b.*, u.Name, u.Email
    FROM Bookings b
    INNER JOIN Users u ON b.UserId = u.UserId
    WHERE b.FlightId = @FlightId;
END
------------------------------------------------------------------Get Passenger Bookings

CREATE PROCEDURE sp_GetBookingsByUser
    @UserId INT
AS
BEGIN
    SELECT b.*, f.FlightNumber, f.Source, f.Destination
    FROM Bookings b
    INNER JOIN Flights f ON b.FlightId = f.FlightId
    WHERE b.UserId = @UserId;
END

ALTER TABLE Bookings
ADD SeatNumbers NVARCHAR(200);


---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------







select * from Flights