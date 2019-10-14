CREATE TABLE [dbo].[Schedules] (
    [Id]             INT           IDENTITY (1, 1) NOT NULL,
    [DenominationID] INT           NOT NULL,
    [CityID]         INT           NOT NULL,
    [Date]           DATETIME2 (7) NOT NULL,
    [DrawNumber]     INT           NOT NULL,
    CONSTRAINT [FK_Schedule_City] FOREIGN KEY ([CityID]) REFERENCES [dbo].[Cities] ([ID]),
    CONSTRAINT [FK_Schedule_Denomination] FOREIGN KEY ([DenominationID]) REFERENCES [dbo].[Denominations] ([ID])
);

