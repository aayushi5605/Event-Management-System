
IF OBJECT_ID('dbo.Payments', 'U') IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID('dbo.ExtraActivities', 'U') IS NOT NULL DROP TABLE dbo.ExtraActivities;
IF OBJECT_ID('dbo.ParkingAllocations', 'U') IS NOT NULL DROP TABLE dbo.ParkingAllocations;
IF OBJECT_ID('dbo.FoodOrders', 'U') IS NOT NULL DROP TABLE dbo.FoodOrders;
IF OBJECT_ID('dbo.Bookings', 'U') IS NOT NULL DROP TABLE dbo.Bookings;
IF OBJECT_ID('dbo.ParkingSlots', 'U') IS NOT NULL DROP TABLE dbo.ParkingSlots;
IF OBJECT_ID('dbo.Events', 'U') IS NOT NULL DROP TABLE dbo.Events;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

-- ============================================================
-- USERS TABLE
-- ============================================================
CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(100)   NOT NULL,
    Email           NVARCHAR(150)   NOT NULL UNIQUE,
    Phone           NVARCHAR(20)    NOT NULL,
    PasswordHash    NVARCHAR(256)   NOT NULL,
    Role            NVARCHAR(20)    NOT NULL DEFAULT 'User',   -- 'Admin' or 'User'
    RegisteredDate  DATETIME        NOT NULL DEFAULT GETDATE(),
    IsActive        BIT             NOT NULL DEFAULT 1
);

-- ============================================================
-- EVENTS TABLE
-- ============================================================
CREATE TABLE Events (
    EventId         INT IDENTITY(1,1) PRIMARY KEY,
    EventName       NVARCHAR(150)   NOT NULL,
    Description     NVARCHAR(MAX),
    EventDate       DATETIME        NOT NULL,
    Venue           NVARCHAR(200)   NOT NULL,
    Category        NVARCHAR(50)    NOT NULL,   -- 'Music','Tech','Sport','Art'
    TotalCapacity   INT             NOT NULL CHECK (TotalCapacity > 0),
    AvailableSeats  INT             NOT NULL,
    TicketPrice     DECIMAL(10,2)   NOT NULL CHECK (TicketPrice >= 0),
    IsActive        BIT             NOT NULL DEFAULT 1
);

-- Non-clustered index on EventName for fast text search
CREATE NONCLUSTERED INDEX IX_Events_Name ON Events (EventName);

-- Non-clustered index on EventDate for date range queries
CREATE NONCLUSTERED INDEX IX_Events_Date ON Events (EventDate);

-- Non-clustered index on Category for category filtering
CREATE NONCLUSTERED INDEX IX_Events_Category ON Events (Category);

-- ============================================================
-- PARKING SLOTS TABLE (Pre-defined slots for each event)
-- ============================================================
CREATE TABLE ParkingSlots (
    SlotId          INT IDENTITY(1,1) PRIMARY KEY,
    EventId         INT             NOT NULL FOREIGN KEY REFERENCES Events(EventId),
    SlotCode        NVARCHAR(10)    NOT NULL,    -- e.g., 'A1', 'VIP-3'
    Zone            NVARCHAR(20)    NOT NULL,    -- 'VIP', 'Standard', 'Disabled'
    Priority        INT             NOT NULL,    -- 1=Disabled, 2=VIP, 3=Standard
    IsOccupied      BIT             NOT NULL DEFAULT 0
);

-- ============================================================
-- BOOKINGS TABLE
-- ============================================================
CREATE TABLE Bookings (
    BookingId       INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT             NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    EventId         INT             NOT NULL FOREIGN KEY REFERENCES Events(EventId),
    TicketQty       INT             NOT NULL CHECK (TicketQty > 0),
    TotalAmount     DECIMAL(10,2)   NOT NULL,
    Status          NVARCHAR(20)    NOT NULL DEFAULT 'Confirmed', -- 'Confirmed','Cancelled','Pending'
    BookingDate     DATETIME        NOT NULL DEFAULT GETDATE()
);

-- Index for fast user booking history lookup
CREATE NONCLUSTERED INDEX IX_Bookings_UserId ON Bookings (UserId);

-- Index for event-level booking queries
CREATE NONCLUSTERED INDEX IX_Bookings_EventId ON Bookings (EventId);

-- ============================================================
-- FOOD ORDERS TABLE
-- ============================================================
CREATE TABLE FoodOrders (
    FoodOrderId     INT IDENTITY(1,1) PRIMARY KEY,
    BookingId       INT             NOT NULL FOREIGN KEY REFERENCES Bookings(BookingId),
    ItemName        NVARCHAR(100)   NOT NULL,
    Quantity        INT             NOT NULL CHECK (Quantity > 0),
    UnitPrice       DECIMAL(10,2)   NOT NULL,
    TotalPrice      AS (Quantity * UnitPrice) PERSISTED  -- computed column
);

-- ============================================================
-- PARKING ALLOCATIONS TABLE (links booking to a slot)
-- ============================================================
CREATE TABLE ParkingAllocations (
    AllocationId    INT IDENTITY(1,1) PRIMARY KEY,
    BookingId       INT             NOT NULL UNIQUE FOREIGN KEY REFERENCES Bookings(BookingId),
    SlotId          INT             NOT NULL FOREIGN KEY REFERENCES ParkingSlots(SlotId),
    AllocatedAt     DATETIME        NOT NULL DEFAULT GETDATE()
);

-- ============================================================
-- EXTRA ACTIVITIES TABLE
-- ============================================================
CREATE TABLE ExtraActivities (
    ActivityId      INT IDENTITY(1,1) PRIMARY KEY,
    BookingId       INT             NOT NULL FOREIGN KEY REFERENCES Bookings(BookingId),
    ActivityType    INT             NOT NULL,  -- 1=PhotoBooth,2=Merch,3=VIP,4=Workshop
    ActivityName    NVARCHAR(50)    NOT NULL,
    Price           DECIMAL(10,2)   NOT NULL
);

-- ============================================================
-- PAYMENTS TABLE
-- ============================================================
CREATE TABLE Payments (
    PaymentId       INT IDENTITY(1,1) PRIMARY KEY,
    BookingId       INT             NOT NULL UNIQUE FOREIGN KEY REFERENCES Bookings(BookingId),
    TicketAmount    DECIMAL(10,2)   NOT NULL DEFAULT 0,
    FoodAmount      DECIMAL(10,2)   NOT NULL DEFAULT 0,
    ParkingAmount   DECIMAL(10,2)   NOT NULL DEFAULT 0,
    ActivityAmount  DECIMAL(10,2)   NOT NULL DEFAULT 0,
    GrandTotal      AS (TicketAmount + FoodAmount + ParkingAmount + ActivityAmount) PERSISTED,
    PaymentMethod   NVARCHAR(20)    NOT NULL,  -- 'Card','Cash','Online'
    PaymentStatus   NVARCHAR(20)    NOT NULL DEFAULT 'Paid',
    PaymentDate     DATETIME        NOT NULL DEFAULT GETDATE()
);

-- ============================================================
-- SEED DATA
-- ============================================================
INSERT INTO Users (FullName, Email, Phone, PasswordHash, Role)
VALUES
    ('Admin User', 'admin@eventms.com', '07700000000',
     '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Admin'),
    ('Jane Smith', 'jane@email.com', '07711111111',
     '5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8', 'User');

INSERT INTO Events (EventName, Description, EventDate, Venue, Category, TotalCapacity, AvailableSeats, TicketPrice)
VALUES
    ('Summer Music Fest', 'Outdoor music festival', '2026-07-15 18:00', 'Hyde Park, London', 'Music', 500, 500, 45.00),
    ('Tech Innovate 2026', 'Annual technology conference', '2026-09-10 09:00', 'ExCeL London', 'Tech', 200, 200, 120.00),
    ('Art & Culture Fair', 'Local art exhibition', '2026-08-20 10:00', 'Tate Modern', 'Art', 150, 150, 15.00);

INSERT INTO ParkingSlots (EventId, SlotCode, Zone, Priority)
VALUES
    (1, 'D-1', 'Disabled', 1), (1, 'D-2', 'Disabled', 1),
    (1, 'VIP-1', 'VIP', 2),    (1, 'VIP-2', 'VIP', 2),
    (1, 'A1', 'Standard', 3),  (1, 'A2', 'Standard', 3),
    (2, 'D-1', 'Disabled', 1), (2, 'VIP-1', 'VIP', 2),
    (2, 'B1', 'Standard', 3),  (2, 'B2', 'Standard', 3);


