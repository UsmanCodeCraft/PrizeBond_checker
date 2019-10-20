-- =============================================
-- Author:		Muhammad Iqbal
-- Create date: 10-15-2019
-- Description:	Add prize bond information into respective tables
-- =============================================
CREATE PROCEDURE [dbo].[Prizbo_AddDrawResult]
	-- Add the parameters for the stored procedure here
	@DrawBondValue INT,
	@DrawCity VARCHAR(150),
	@DrawDate DATETIME2(7),
	@DrawNumber INT,
	@FirstWinnerBondNumber INT,
	@FirstWinnerBondPrize INT,
	@SecondWinnderBondNumbers StringListTableType READONLY,
	@SecondWinnerBondPrize INT,
	@ThirdWinnerBondNumbers StringListTableType READONLY,
	@ThirdWinnerBondPrize INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @CityID INT;
	DECLARE @DenominationID INT;
	DECLARE @PrizeBondID INT;

	SELECT 
		@CityID = ID
	FROM 
		dbo.Cities
	WHERE 
		Name LIKE '%'+@DrawCity+'%';

	SELECT 
		@DenominationID = ID
	FROM 
		dbo.Denominations
	WHERE 
		Value = @DrawBondValue;

	INSERT INTO dbo.PrizeBonds
	(DrawDate, CityID, DenominationID, DrawNumber)
	VALUES
	(@DrawDate, @CityID, @DenominationID, @DrawNumber);

	SELECT @PrizeBondID = SCOPE_IDENTITY()

	INSERT INTO dbo.PrizeBondDrawResults
	(PrizeBondID, RewardType, PrizeBondNumber)
	SELECT @PrizeBondID, 1, @FirstWinnerBondNumber;

	INSERT INTO dbo.PrizeBondDrawResults
	(PrizeBondID, RewardType, PrizeBondNumber)
	SELECT @PrizeBondID, 2, swbn.ListItem
	FROM @SecondWinnderBondNumbers swbn;

	INSERT INTO dbo.PrizeBondDrawResults
	(PrizeBondID, RewardType, PrizeBondNumber)
	SELECT @PrizeBondID, 3, twbn.ListItem
	FROM @ThirdWinnerBondNumbers twbn;
END