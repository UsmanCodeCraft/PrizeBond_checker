CREATE TABLE [dbo].[Denomination] (
    [ID]               INT IDENTITY (1, 1) NOT NULL,
    [Value]            INT NOT NULL,
    [FirstPrize]       INT NOT NULL,
    [SecondPrize]      INT NOT NULL,
    [ThirdPrize]       INT NOT NULL,
    [FirstPrizeCount]  INT NOT NULL,
    [SecondPrizeCount] INT NOT NULL,
    [ThirdPrizeCount]  INT NOT NULL,
    CONSTRAINT [PK_Denomination] PRIMARY KEY CLUSTERED ([ID] ASC)
);

