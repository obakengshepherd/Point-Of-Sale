USE RetailPOS;
GO

-- =========================
-- USERS
-- =========================
CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

-- =========================
-- PRODUCTS
-- =========================
CREATE TABLE Products (
    ProductId INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

-- =========================
-- TRANSACTIONS
-- =========================
CREATE TABLE Transactions (
    TransactionId INT IDENTITY PRIMARY KEY,
    TotalAmount DECIMAL(10,2) NOT NULL,
    PaymentType NVARCHAR(20) NOT NULL,
    UserId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_Transactions_Users
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- =========================
-- TRANSACTION ITEMS
-- =========================
CREATE TABLE TransactionItems (
    TransactionItemId INT IDENTITY PRIMARY KEY,
    TransactionId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_TransactionItems_Transactions
        FOREIGN KEY (TransactionId) REFERENCES Transactions(TransactionId),

    CONSTRAINT FK_TransactionItems_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
