-- This script creates all the tables for your Finance & Loan Management System.

-- 1. Clients Table
CREATE TABLE Clients (
    ClientID INT PRIMARY KEY IDENTITY(1,1),
    ClientName VARCHAR(100) NOT NULL,
    Contact VARCHAR(15),
    Address VARCHAR(255),
    PhotoPath VARCHAR(MAX),
    IDProofPath VARCHAR(MAX),
    IsActive BIT DEFAULT 1
);

-- 2. LoanTypes Table
CREATE TABLE LoanTypes (
    LoanTypeID INT PRIMARY KEY IDENTITY(1,1),
    TypeName VARCHAR(100) NOT NULL UNIQUE,
    InterestRate DECIMAL(5, 2) NOT NULL,
    Description VARCHAR(255)
);

-- 3. Loans Table
CREATE TABLE Loans (
    LoanID INT PRIMARY KEY IDENTITY(1,1),
    ClientID INT NOT NULL,
    LoanTypeID INT NOT NULL,
    PrincipalAmount DECIMAL(18, 2) NOT NULL,
    InterestRate DECIMAL(5, 2) NOT NULL,
    TermInMonths INT NOT NULL,
    MonthlyInstallment DECIMAL(18, 2) NOT NULL,
    DisbursementDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL,
    FOREIGN KEY (ClientID) REFERENCES Clients(ClientID),
    FOREIGN KEY (LoanTypeID) REFERENCES LoanTypes(LoanTypeID)
);

-- 4. Payments Table
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    LoanID INT NOT NULL,
    PaymentDate DATE NOT NULL,
    AmountPaid DECIMAL(18, 2) NOT NULL,
    FOREIGN KEY (LoanID) REFERENCES Loans(LoanID)
);

-- Insert some sample data for testing
INSERT INTO Clients (ClientName, Contact, Address) VALUES
('Ramesh Patel', '9876543210', '150 Ring Road, Rajkot'),
('Priya Singh', '9123456780', 'Kalawad Road, Rajkot');

INSERT INTO LoanTypes (TypeName, InterestRate, Description) VALUES
('Personal Loan', 12.50, 'General purpose personal loan.'),
('Vehicle Loan', 9.75, 'Loan for purchasing a new or used vehicle.');