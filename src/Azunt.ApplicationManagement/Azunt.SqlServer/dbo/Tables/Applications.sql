CREATE TABLE [dbo].[Applications](
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [Active] BIT NULL CONSTRAINT [DF_Applications_Active] DEFAULT((1)),
    [AppFormat] NVARCHAR(MAX) NULL,
    [AppID] NVARCHAR(MAX) NULL,
    [AppStatus] NVARCHAR(MAX) NULL,
    [AppType] NVARCHAR(MAX) NULL,
    [CandidateID] NVARCHAR(MAX) NULL,
    [CandidatePortalURL] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIMEOFFSET(7) NULL,
    [CreatedBy] NVARCHAR(70) NULL,
    [DateCompleted] DATETIMEOFFSET(7) NULL,
    [DateIssued] DATETIMEOFFSET(7) NULL,
    [DocumentPortalURL] NVARCHAR(MAX) NULL,
    [DueDate] DATETIMEOFFSET(7) NULL,
    [EmployeeID] BIGINT NULL,
    [FileName] NVARCHAR(MAX) NULL,
    [FormData] NVARCHAR(MAX) NULL,
    [FormID] NVARCHAR(MAX) NULL,
    [Instructions] NVARCHAR(MAX) NULL,
    [InvestigationID] BIGINT NULL,
    [IssuedBy] NVARCHAR(MAX) NULL,
    [LicenseType] NVARCHAR(MAX) NULL,
    [Status] NVARCHAR(MAX) NULL,
    [VendorID] BIGINT NULL,
    [ContactID] BIGINT NULL,
    [PortalName] NVARCHAR(MAX) NULL CONSTRAINT [DF_Applications_PortalName] DEFAULT(N'Hawaso'),
    [Language] NVARCHAR(255) NULL CONSTRAINT [DF_Applications_Language] DEFAULT(N'en-US'),
    CONSTRAINT [PK_Applications] PRIMARY KEY CLUSTERED ([ID] ASC)
);
GO

CREATE NONCLUSTERED INDEX [IX_Applications_EmployeeID]
    ON [dbo].[Applications]([EmployeeID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_Applications_InvestigationID]
    ON [dbo].[Applications]([InvestigationID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_Applications_VendorID]
    ON [dbo].[Applications]([VendorID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_Applications_ContactID]
    ON [dbo].[Applications]([ContactID] ASC);
GO
