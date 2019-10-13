CREATE TABLE [dbo].[Schedule] (
    [Id]             INT      IDENTITY (1, 1) NOT NULL,
    [DenominationID] INT      NOT NULL,
    [CityID]         INT      NOT NULL,
    [Date]           DATETIME NOT NULL,
    [DrawNumber]     INT      NOT NULL,
    CONSTRAINT [FK_Schedule_City] FOREIGN KEY ([CityID]) REFERENCES [dbo].[City] ([ID]),
    CONSTRAINT [FK_Schedule_Denomination] FOREIGN KEY ([DenominationID]) REFERENCES [dbo].[Denomination] ([ID])
);

