CREATE TABLE [dbo].[PrizeBond] (
    [ID]             INT      IDENTITY (1, 1) NOT NULL,
    [DrawDate]       DATETIME NOT NULL,
    [CityID]         INT      NOT NULL,
    [DenominationID] INT      NOT NULL,
    [DrawNumber]     INT      NOT NULL,
    CONSTRAINT [PK_PrizeBond] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PrizeBond_City] FOREIGN KEY ([CityID]) REFERENCES [dbo].[City] ([ID]),
    CONSTRAINT [FK_PrizeBond_Denomination] FOREIGN KEY ([ID]) REFERENCES [dbo].[Denomination] ([ID])
);

