CREATE TABLE [Bus_Types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [Total_Seats] int NOT NULL,
    [Layout_Map] nvarchar(max) NULL,
    CONSTRAINT [PK__Bus_Type__3214EC07A83453F6] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Provinces] (
    [Id] int NOT NULL IDENTITY,
    [Province_Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK__Province__3214EC07C9073E62] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Role_Name] varchar(50) NOT NULL,
    CONSTRAINT [PK__Roles__3214EC07667C77DF] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Buses] (
    [Id] int NOT NULL IDENTITY,
    [Bus_Type_Id] int NOT NULL,
    [Bus_Number] varchar(20) NOT NULL,
    [Status] nvarchar(20) NULL DEFAULT N'Hoạt động',
    CONSTRAINT [PK__Buses__3214EC074D35AF44] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Buses__Bus_Type___4BAC3F29] FOREIGN KEY ([Bus_Type_Id]) REFERENCES [Bus_Types] ([Id])
);
GO


CREATE TABLE [Stations] (
    [Id] int NOT NULL IDENTITY,
    [Province_Id] int NOT NULL,
    [Station_Name] nvarchar(150) NOT NULL,
    [Address] nvarchar(255) NULL,
    CONSTRAINT [PK__Stations__3214EC070D427E5E] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Stations__Provin__440B1D61] FOREIGN KEY ([Province_Id]) REFERENCES [Provinces] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Role_Id] int NOT NULL,
    [Full_Name] nvarchar(100) NOT NULL,
    [Phone] varchar(15) NOT NULL,
    [Email] varchar(100) NULL,
    [Password_Hash] varchar(255) NOT NULL,
    [Is_Active] bit NULL DEFAULT CAST(1 AS bit),
    [Created_At] datetime NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Users__3214EC07D6C77FD0] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Users__Role_Id__3E52440B] FOREIGN KEY ([Role_Id]) REFERENCES [Roles] ([Id])
);
GO


CREATE TABLE [Routes] (
    [Id] int NOT NULL IDENTITY,
    [Departure_Station_Id] int NOT NULL,
    [Arrival_Station_Id] int NOT NULL,
    [Distance_Km] decimal(6,2) NOT NULL,
    [Duration_Estimated] time NOT NULL,
    [Base_Price] decimal(12,2) NOT NULL,
    CONSTRAINT [PK__Routes__3214EC07EA76E591] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Routes__Arrival___4F7CD00D] FOREIGN KEY ([Arrival_Station_Id]) REFERENCES [Stations] ([Id]),
    CONSTRAINT [FK__Routes__Departur__4E88ABD4] FOREIGN KEY ([Departure_Station_Id]) REFERENCES [Stations] ([Id])
);
GO


CREATE TABLE [Bookings] (
    [Id] int NOT NULL IDENTITY,
    [User_Id] int NULL,
    [Guest_Name] nvarchar(100) NULL,
    [Guest_Phone] varchar(15) NULL,
    [Guest_Email] varchar(100) NULL,
    [Total_Amount] decimal(12,2) NOT NULL,
    [Discount_Amount] decimal(12,2) NULL DEFAULT 0.0,
    [Final_Amount] decimal(12,2) NOT NULL,
    [Booking_Status] nvarchar(20) NULL DEFAULT N'Giữ chỗ',
    [Pickup_Location] nvarchar(255) NULL,
    [Dropoff_Location] nvarchar(255) NULL,
    [Created_At] datetime NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Bookings__3214EC07AF8EA1AC] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Bookings__User_I__5FB337D6] FOREIGN KEY ([User_Id]) REFERENCES [Users] ([Id])
);
GO


CREATE TABLE [Trips] (
    [Id] int NOT NULL IDENTITY,
    [Route_Id] int NOT NULL,
    [Bus_Id] int NOT NULL,
    [Driver_Id] int NULL,
    [Departure_Date] date NOT NULL,
    [Departure_Time] time NOT NULL,
    [Actual_Price] decimal(12,2) NOT NULL,
    [Trip_Status] nvarchar(20) NULL DEFAULT N'Chưa chạy',
    CONSTRAINT [PK__Trips__3214EC071881A377] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Trips__Bus_Id__5629CD9C] FOREIGN KEY ([Bus_Id]) REFERENCES [Buses] ([Id]),
    CONSTRAINT [FK__Trips__Driver_Id__571DF1D5] FOREIGN KEY ([Driver_Id]) REFERENCES [Users] ([Id]),
    CONSTRAINT [FK__Trips__Route_Id__5535A963] FOREIGN KEY ([Route_Id]) REFERENCES [Routes] ([Id])
);
GO


CREATE TABLE [Payments] (
    [Id] int NOT NULL IDENTITY,
    [Booking_Id] int NOT NULL,
    [Payment_Method] nvarchar(20) NOT NULL,
    [Transaction_Code] varchar(100) NULL,
    [Amount_Paid] decimal(12,2) NOT NULL,
    [Payment_Time] datetime NULL DEFAULT ((getdate())),
    [Payment_Status] nvarchar(20) NULL DEFAULT N'Đang xử lý',
    CONSTRAINT [PK__Payments__3214EC0756C4BB63] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Payments__Bookin__6C190EBB] FOREIGN KEY ([Booking_Id]) REFERENCES [Bookings] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Booking_Items] (
    [Id] int NOT NULL IDENTITY,
    [Booking_Id] int NOT NULL,
    [Trip_Id] int NOT NULL,
    [Seat_Code] varchar(10) NOT NULL,
    [Ticket_Price] decimal(12,2) NOT NULL,
    CONSTRAINT [PK__Booking___3214EC075FD6C913] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Booking_I__Booki__6383C8BA] FOREIGN KEY ([Booking_Id]) REFERENCES [Bookings] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK__Booking_I__Trip___6477ECF3] FOREIGN KEY ([Trip_Id]) REFERENCES [Trips] ([Id])
);
GO


CREATE INDEX [IX_Booking_Items_Booking_Id] ON [Booking_Items] ([Booking_Id]);
GO


CREATE UNIQUE INDEX [uq_trip_seat] ON [Booking_Items] ([Trip_Id], [Seat_Code]);
GO


CREATE INDEX [IX_Bookings_User_Id] ON [Bookings] ([User_Id]);
GO


CREATE INDEX [IX_Buses_Bus_Type_Id] ON [Buses] ([Bus_Type_Id]);
GO


CREATE UNIQUE INDEX [UQ__Buses__8AC4D41BC00A92EA] ON [Buses] ([Bus_Number]);
GO


CREATE INDEX [IX_Payments_Booking_Id] ON [Payments] ([Booking_Id]);
GO


CREATE UNIQUE INDEX [UQ__Payments__1B76151D437C9F38] ON [Payments] ([Transaction_Code]) WHERE [Transaction_Code] IS NOT NULL;
GO


CREATE UNIQUE INDEX [UQ__Province__6E2194269331F228] ON [Provinces] ([Province_Name]);
GO


CREATE UNIQUE INDEX [UQ__Roles__035DB74969FD9CF4] ON [Roles] ([Role_Name]);
GO


CREATE INDEX [IX_Routes_Arrival_Station_Id] ON [Routes] ([Arrival_Station_Id]);
GO


CREATE INDEX [IX_Routes_Departure_Station_Id] ON [Routes] ([Departure_Station_Id]);
GO


CREATE INDEX [IX_Stations_Province_Id] ON [Stations] ([Province_Id]);
GO


CREATE INDEX [IX_Trips_Driver_Id] ON [Trips] ([Driver_Id]);
GO


CREATE INDEX [IX_Trips_Route_Id] ON [Trips] ([Route_Id]);
GO


CREATE UNIQUE INDEX [uq_bus_schedule] ON [Trips] ([Bus_Id], [Departure_Date], [Departure_Time]);
GO


CREATE INDEX [IX_Users_Role_Id] ON [Users] ([Role_Id]);
GO


CREATE UNIQUE INDEX [UQ__Users__5C7E359E00A7325B] ON [Users] ([Phone]);
GO


CREATE UNIQUE INDEX [UQ__Users__A9D105341E435908] ON [Users] ([Email]) WHERE [Email] IS NOT NULL;
GO


