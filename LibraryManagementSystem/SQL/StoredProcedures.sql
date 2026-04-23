-- =============================================
-- STORED PROCEDURES - Library Management System
-- All operations use soft delete
-- =============================================

USE LibraryManagementSystem;
GO

-- =============================================
-- ROLES SPs
-- =============================================

CREATE PROCEDURE sp_Roles_GetAll
AS
BEGIN
    SELECT * FROM Roles WHERE IsDeleted = 0 ORDER BY Name;
END
GO

CREATE PROCEDURE sp_Roles_GetById
    @Id INT
AS
BEGIN
    SELECT * FROM Roles WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Roles_Create
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Roles (Name, Description, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @Description, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Roles_Update
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Roles 
    SET Name = @Name, 
        Description = @Description, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Roles_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Roles 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- DEPARTMENTS SPs
-- =============================================

CREATE PROCEDURE sp_Departments_GetAll
AS
BEGIN
    SELECT * FROM Departments WHERE IsDeleted = 0 ORDER BY Name;
END
GO

CREATE PROCEDURE sp_Departments_GetById
    @Id INT
AS
BEGIN
    SELECT * FROM Departments WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Departments_Create
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Departments (Name, Description, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @Description, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Departments_Update
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Departments 
    SET Name = @Name, 
        Description = @Description, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Departments_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Departments 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- BOOKS SPs
-- =============================================

CREATE PROCEDURE sp_Books_GetAll
AS
BEGIN
    SELECT b.*, d.Name AS DepartmentName 
    FROM Books b 
    LEFT JOIN Departments d ON b.DepartmentId = d.Id 
    WHERE b.IsDeleted = 0 
    ORDER BY b.Title;
END
GO

CREATE PROCEDURE sp_Books_GetById
    @Id INT
AS
BEGIN
    SELECT b.*, d.Name AS DepartmentName 
    FROM Books b 
    LEFT JOIN Departments d ON b.DepartmentId = d.Id 
    WHERE b.Id = @Id AND b.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Books_Create
    @Title NVARCHAR(200),
    @Author NVARCHAR(100) = NULL,
    @ISBN NVARCHAR(100) = NULL,
    @Description NVARCHAR(500) = NULL,
    @DepartmentId INT = NULL,
    @Quantity INT = 1,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Books (Title, Author, ISBN, Description, DepartmentId, Quantity, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Title, @Author, @ISBN, @Description, @DepartmentId, @Quantity, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Books_Update
    @Id INT,
    @Title NVARCHAR(200),
    @Author NVARCHAR(100) = NULL,
    @ISBN NVARCHAR(100) = NULL,
    @Description NVARCHAR(500) = NULL,
    @DepartmentId INT = NULL,
    @Quantity INT = 1,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Books 
    SET Title = @Title, 
        Author = @Author, 
        ISBN = @ISBN, 
        Description = @Description, 
        DepartmentId = @DepartmentId, 
        Quantity = @Quantity,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Books_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Books 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- SUBSCRIPTIONS SPs
-- =============================================

CREATE PROCEDURE sp_Subscriptions_GetAll
AS
BEGIN
    SELECT * FROM Subscriptions WHERE IsDeleted = 0 ORDER BY Name;
END
GO

CREATE PROCEDURE sp_Subscriptions_GetById
    @Id INT
AS
BEGIN
    SELECT * FROM Subscriptions WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Subscriptions_Create
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @Amount DECIMAL(18,2),
    @DurationInDays INT,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Subscriptions (Name, Description, Amount, DurationInDays, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @Description, @Amount, @DurationInDays, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Subscriptions_Update
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @Amount DECIMAL(18,2),
    @DurationInDays INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Subscriptions 
    SET Name = @Name, 
        Description = @Description, 
        Amount = @Amount, 
        DurationInDays = @DurationInDays,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Subscriptions_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Subscriptions 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- PLANS SPs
-- =============================================

CREATE PROCEDURE sp_Plans_GetAll
AS
BEGIN
    SELECT p.*, s.Name AS SubscriptionName 
    FROM Plans p 
    LEFT JOIN Subscriptions s ON p.SubscriptionId = s.Id 
    WHERE p.IsDeleted = 0 
    ORDER BY p.Name;
END
GO

CREATE PROCEDURE sp_Plans_GetById
    @Id INT
AS
BEGIN
    SELECT p.*, s.Name AS SubscriptionName 
    FROM Plans p 
    LEFT JOIN Subscriptions s ON p.SubscriptionId = s.Id 
    WHERE p.Id = @Id AND p.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Plans_Create
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @Price DECIMAL(18,2),
    @DurationInDays INT,
    @SubscriptionId INT,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Plans (Name, Description, Price, DurationInDays, SubscriptionId, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @Description, @Price, @DurationInDays, @SubscriptionId, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Plans_Update
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @Price DECIMAL(18,2),
    @DurationInDays INT,
    @SubscriptionId INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Plans 
    SET Name = @Name, 
        Description = @Description, 
        Price = @Price, 
        DurationInDays = @DurationInDays,
        SubscriptionId = @SubscriptionId,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Plans_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Plans 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- PAYMENT METHODS SPs
-- =============================================

CREATE PROCEDURE sp_PaymentMethods_GetAll
AS
BEGIN
    SELECT pm.*, p.Name AS PlanName 
    FROM PaymentMethods pm 
    LEFT JOIN Plans p ON pm.PlanId = p.Id 
    WHERE pm.IsDeleted = 0 
    ORDER BY pm.Name;
END
GO

CREATE PROCEDURE sp_PaymentMethods_GetById
    @Id INT
AS
BEGIN
    SELECT pm.*, p.Name AS PlanName 
    FROM PaymentMethods pm 
    LEFT JOIN Plans p ON pm.PlanId = p.Id 
    WHERE pm.Id = @Id AND pm.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_PaymentMethods_Create
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @IsDefault BIT = 0,
    @PlanId INT,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO PaymentMethods (Name, Description, IsDefault, PlanId, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @Description, @IsDefault, @PlanId, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_PaymentMethods_Update
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @IsDefault BIT = 0,
    @PlanId INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE PaymentMethods 
    SET Name = @Name, 
        Description = @Description, 
        IsDefault = @IsDefault, 
        PlanId = @PlanId,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_PaymentMethods_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE PaymentMethods 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- MENUS SPs
-- =============================================

CREATE PROCEDURE sp_Menus_GetAll
AS
BEGIN
    SELECT * FROM Menus WHERE IsDeleted = 0 ORDER BY DisplayOrder;
END
GO

CREATE PROCEDURE sp_Menus_GetById
    @Id INT
AS
BEGIN
    SELECT * FROM Menus WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Menus_Create
    @Name NVARCHAR(100),
    @URL NVARCHAR(200) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @ParentMenuId INT = NULL,
    @DisplayOrder INT = 0,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO Menus (Name, URL, Icon, ParentMenuId, DisplayOrder, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@Name, @URL, @Icon, @ParentMenuId, @DisplayOrder, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_Menus_Update
    @Id INT,
    @Name NVARCHAR(100),
    @URL NVARCHAR(200) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @ParentMenuId INT = NULL,
    @DisplayOrder INT = 0,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Menus 
    SET Name = @Name, 
        URL = @URL, 
        Icon = @Icon, 
        ParentMenuId = @ParentMenuId, 
        DisplayOrder = @DisplayOrder,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Menus_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Menus 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- ROLE MENUS SPs
-- =============================================

CREATE PROCEDURE sp_RoleMenus_GetAll
AS
BEGIN
    SELECT rm.*, r.Name AS RoleName, m.Name AS MenuName 
    FROM RoleMenus rm 
    LEFT JOIN Roles r ON rm.RoleId = r.Id 
    LEFT JOIN Menus m ON rm.MenuId = m.Id 
    WHERE rm.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_RoleMenus_GetByRoleId
    @RoleId INT
AS
BEGIN
    SELECT rm.*, m.Name AS MenuName, m.URL, m.Icon, m.ParentMenuId, m.DisplayOrder
    FROM RoleMenus rm 
    LEFT JOIN Menus m ON rm.MenuId = m.Id 
    WHERE rm.RoleId = @RoleId AND rm.IsDeleted = 0 AND m.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_RoleMenus_Create
    @RoleId INT,
    @MenuId INT,
    @CanView BIT = 1,
    @CanAdd BIT = 0,
    @CanEdit BIT = 0,
    @CanDelete BIT = 0,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@RoleId, @MenuId, @CanView, @CanAdd, @CanEdit, @CanDelete, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_RoleMenus_Update
    @Id INT,
    @CanView BIT = 1,
    @CanAdd BIT = 0,
    @CanEdit BIT = 0,
    @CanDelete BIT = 0,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE RoleMenus 
    SET CanView = @CanView, 
        CanAdd = @CanAdd, 
        CanEdit = @CanEdit, 
        CanDelete = @CanDelete,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_RoleMenus_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE RoleMenus 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- SUBSCRIPTION DEPARTMENTS SPs
-- =============================================

CREATE PROCEDURE sp_SubscriptionDepartments_GetAll
AS
BEGIN
    SELECT sd.*, s.Name AS SubscriptionName, d.Name AS DepartmentName 
    FROM SubscriptionDepartments sd 
    LEFT JOIN Subscriptions s ON sd.SubscriptionId = s.Id 
    LEFT JOIN Departments d ON sd.DepartmentId = d.Id 
    WHERE sd.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_SubscriptionDepartments_Create
    @SubscriptionId INT,
    @DepartmentId INT,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO SubscriptionDepartments (SubscriptionId, DepartmentId, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@SubscriptionId, @DepartmentId, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_SubscriptionDepartments_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE SubscriptionDepartments 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- BOOK SUBSCRIPTIONS SPs
-- =============================================

CREATE PROCEDURE sp_BookSubscriptions_GetAll
AS
BEGIN
    SELECT bs.*, b.Title AS BookTitle, u.UserName AS UserName 
    FROM BookSubscriptions bs 
    LEFT JOIN Books b ON bs.BookId = b.Id 
    LEFT JOIN Users u ON bs.UserId = u.Id 
    WHERE bs.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_BookSubscriptions_GetByUserId
    @UserId INT
AS
BEGIN
    SELECT bs.*, b.Title AS BookTitle 
    FROM BookSubscriptions bs 
    LEFT JOIN Books b ON bs.BookId = b.Id 
    WHERE bs.UserId = @UserId AND bs.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_BookSubscriptions_Create
    @BookId INT,
    @UserId INT,
    @SubscriptionStartDate DATETIME,
    @SubscriptionEndDate DATETIME,
    @CreatedBy NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO BookSubscriptions (BookId, UserId, SubscriptionStartDate, SubscriptionEndDate, IsActiveSubscription, CreatedDate, CreatedBy, IsActive, IsDeleted)
    VALUES (@BookId, @UserId, @SubscriptionStartDate, @SubscriptionEndDate, 1, GETDATE(), @CreatedBy, 1, 0);
    SELECT SCOPE_IDENTITY() AS Id;
END
GO

CREATE PROCEDURE sp_BookSubscriptions_Update
    @Id INT,
    @SubscriptionStartDate DATETIME,
    @SubscriptionEndDate DATETIME,
    @IsActiveSubscription BIT = 1,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE BookSubscriptions 
    SET SubscriptionStartDate = @SubscriptionStartDate, 
        SubscriptionEndDate = @SubscriptionEndDate, 
        IsActiveSubscription = @IsActiveSubscription,
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id AND IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_BookSubscriptions_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE BookSubscriptions 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

-- =============================================
-- USERS SPs
-- =============================================

CREATE PROCEDURE sp_Users_GetAll
AS
BEGIN
    SELECT u.*, r.Name AS RoleName 
    FROM Users u 
    LEFT JOIN Roles r ON u.RoleId = r.Id 
    WHERE u.IsDeleted = 0 
    ORDER BY u.UserName;
END
GO

CREATE PROCEDURE sp_Users_GetById
    @Id INT
AS
BEGIN
    SELECT u.*, r.Name AS RoleName 
    FROM Users u 
    LEFT JOIN Roles r ON u.RoleId = r.Id 
    WHERE u.Id = @Id AND u.IsDeleted = 0;
END
GO

CREATE PROCEDURE sp_Users_GetByRoleId
    @RoleId INT
AS
BEGIN
    SELECT * FROM Users WHERE RoleId = @RoleId AND IsDeleted = 0 ORDER BY UserName;
END
GO

CREATE PROCEDURE sp_Users_Delete
    @Id INT,
    @LastModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE Users 
    SET IsDeleted = 1, 
        LastModifiedDate = GETDATE(), 
        LastModifiedBy = @LastModifiedBy
    WHERE Id = @Id;
END
GO

PRINT 'All stored procedures created successfully!';
GO