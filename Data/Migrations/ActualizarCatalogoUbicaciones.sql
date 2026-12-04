/*
  Actualización aditiva para AquaPriorDb.
  Puede ejecutarse en SSMS o dejar que la aplicación aplique la migración EF
  202612010001_AddDepartmentCityCatalog al iniciar. No elimina ni reemplaza datos.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.__EFMigrationsHistory
    (
        MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,
        ProductVersion nvarchar(32) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Departments
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Departments_IsActive DEFAULT (1)
    );
END;

IF OBJECT_ID(N'dbo.Cities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cities
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cities PRIMARY KEY,
        DepartmentId int NOT NULL,
        Name nvarchar(120) NOT NULL,
        Latitude decimal(9,6) NOT NULL,
        Longitude decimal(9,6) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Cities_IsActive DEFAULT (1),
        CONSTRAINT FK_Cities_Departments_DepartmentId
            FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(Id)
    );
END;

IF COL_LENGTH(N'dbo.Reports', N'CityId') IS NULL
    ALTER TABLE dbo.Reports ADD CityId int NULL;

IF COL_LENGTH(N'dbo.Incidents', N'CityId') IS NULL
    ALTER TABLE dbo.Incidents ADD CityId int NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Departments') AND name = N'IX_Departments_Name')
    CREATE UNIQUE INDEX IX_Departments_Name ON dbo.Departments(Name);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Cities') AND name = N'IX_Cities_DepartmentId_Name')
    CREATE UNIQUE INDEX IX_Cities_DepartmentId_Name ON dbo.Cities(DepartmentId, Name);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Reports') AND name = N'IX_Reports_CityId')
    CREATE INDEX IX_Reports_CityId ON dbo.Reports(CityId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Incidents') AND name = N'IX_Incidents_CityId')
    CREATE INDEX IX_Incidents_CityId ON dbo.Incidents(CityId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reports_Cities_CityId')
    ALTER TABLE dbo.Reports ADD CONSTRAINT FK_Reports_Cities_CityId
        FOREIGN KEY (CityId) REFERENCES dbo.Cities(Id) ON DELETE SET NULL;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Incidents_Cities_CityId')
    ALTER TABLE dbo.Incidents ADD CONSTRAINT FK_Incidents_Cities_CityId
        FOREIGN KEY (CityId) REFERENCES dbo.Cities(Id) ON DELETE SET NULL;

IF NOT EXISTS (SELECT 1 FROM dbo.Departments WHERE Name = N'La Libertad')
    INSERT INTO dbo.Departments (Name, IsActive) VALUES (N'La Libertad', 1);

DECLARE @LaLibertadId int = (SELECT TOP (1) Id FROM dbo.Departments WHERE Name = N'La Libertad');

INSERT INTO dbo.Cities (DepartmentId, Name, Latitude, Longitude, IsActive)
SELECT @LaLibertadId, source.Name, source.Latitude, source.Longitude, 1
FROM (VALUES
    (N'Trujillo', CAST(-8.111600 AS decimal(9,6)), CAST(-79.028700 AS decimal(9,6))),
    (N'El Porvenir', CAST(-8.083300 AS decimal(9,6)), CAST(-79.000000 AS decimal(9,6))),
    (N'Florencia de Mora', CAST(-8.083000 AS decimal(9,6)), CAST(-79.023000 AS decimal(9,6))),
    (N'Huanchaco', CAST(-8.082000 AS decimal(9,6)), CAST(-79.121000 AS decimal(9,6))),
    (N'La Esperanza', CAST(-8.076400 AS decimal(9,6)), CAST(-79.043700 AS decimal(9,6))),
    (N'Laredo', CAST(-8.089000 AS decimal(9,6)), CAST(-78.960000 AS decimal(9,6))),
    (N'Moche', CAST(-8.171000 AS decimal(9,6)), CAST(-79.009000 AS decimal(9,6))),
    (N'Poroto', CAST(-7.962000 AS decimal(9,6)), CAST(-78.765000 AS decimal(9,6))),
    (N'Salaverry', CAST(-8.223000 AS decimal(9,6)), CAST(-78.977000 AS decimal(9,6))),
    (N'Simbal', CAST(-7.976000 AS decimal(9,6)), CAST(-78.812000 AS decimal(9,6))),
    (N'Víctor Larco Herrera', CAST(-8.136000 AS decimal(9,6)), CAST(-79.045000 AS decimal(9,6)))
) AS source(Name, Latitude, Longitude)
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Cities city
    WHERE city.DepartmentId = @LaLibertadId AND city.Name = source.Name
);

IF NOT EXISTS
(
    SELECT 1 FROM dbo.__EFMigrationsHistory
    WHERE MigrationId = N'202612010001_AddDepartmentCityCatalog'
)
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'202612010001_AddDepartmentCityCatalog', N'8.0.22');

COMMIT TRANSACTION;
