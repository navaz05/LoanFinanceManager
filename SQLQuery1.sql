CREATE TABLE [dbo].[Payments] (
    [PaymentID]   INT             IDENTITY (1, 1) NOT NULL,
    [LoanID]      INT             NOT NULL,
    [PaymentDate] DATE            NOT NULL,
    [AmountPaid]  DECIMAL (18, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([PaymentID] ASC),
    FOREIGN KEY ([LoanID]) REFERENCES [dbo].[Loans] ([LoanID])
);