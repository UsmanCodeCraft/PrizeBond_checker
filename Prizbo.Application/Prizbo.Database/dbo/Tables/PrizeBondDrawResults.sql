CREATE TABLE [dbo].[PrizeBondDrawResults] (
    [ID]              INT         IDENTITY (1, 1) NOT NULL,
    [PrizeBondID]     INT         NOT NULL,
    [RewardType]      INT         NOT NULL,
    [PrizeBondNumber] VARCHAR (6) NOT NULL,
    CONSTRAINT [PK_PrizeBondDrawResult] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PrizeBondDrawResult_PrizeBond] FOREIGN KEY ([PrizeBondID]) REFERENCES [dbo].[PrizeBonds] ([ID])
);



