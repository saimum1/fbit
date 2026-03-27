DROP TABLE IF EXISTS userinfo;

CREATE TABLE userinfo (
    Id INT IDENTITY(1,1) PRIMARY KEY,          
    Guid UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),  -- NEW GUID COLUMN

    UserCode NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FullName NVARCHAR(200) NULL,

    RoleId int NULL,     
    ProjectListId UNIQUEIDENTIFIER NULL,     

    PhotoUrl NVARCHAR(500) NULL,
    PermissionGroupId INT NULL,

    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);




DROP TABLE IF EXISTS UserRoles;

CREATE TABLE UserRoles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Guid UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),  -- GUID ROLE ID

    RoleName NVARCHAR(100) NOT NULL,
    ShortName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(200) NOT NULL,
    PermissionGroupId Int Null,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);




select * from userinfo


DROP TABLE IF EXISTS Projects;

CREATE TABLE Projects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(200) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);


DROP TABLE IF EXISTS Menus;

CREATE TABLE Menus (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId INT NOT NULL,        -- just a reference, no FK
    Name NVARCHAR(100) NOT NULL,
    Route NVARCHAR(200) NULL,
    PermissionKey NVARCHAR(100) NOT NULL UNIQUE,  -- unique key to match role permissions
    Icon NVARCHAR(50) NULL,
    ParentKey NVARCHAR(100) NULL,  -- for nested menus (optional)
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);



DROP TABLE IF EXISTS RoleMenuFunctionPermissions;

CREATE TABLE RoleMenuFunctionPermissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,            -- reference only
    PermissionKey NVARCHAR(100) NOT NULL, -- same as Menu.PermissionKey
    CanView BIT NOT NULL DEFAULT 0,
    CanCreate BIT NOT NULL DEFAULT 0,
    CanUpdate BIT NOT NULL DEFAULT 0,
    CanDelete BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);




CREATE TABLE PermissionGroups (
    Id INT IDENTITY PRIMARY KEY,
    GroupName NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE PermissionGroupProjects (
    Id INT IDENTITY PRIMARY KEY,
    PermissionGroupId INT FOREIGN KEY REFERENCES PermissionGroups(Id),
    ProjectId INT
);

CREATE TABLE PermissionGroupMenus (
    Id INT IDENTITY PRIMARY KEY,
    PermissionGroupProjectId INT FOREIGN KEY REFERENCES PermissionGroupProjects(Id),
    MenuId INT,
    IsSelected BIT,
    PermissionKeys NVARCHAR(MAX)
);

