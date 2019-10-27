-- =============================================
-- Author:		Muhammad Iqbal
-- Create date: 10-19-2019
-- Description:	Search Prize Bond
-- =============================================
CREATE PROCEDURE [dbo].[Prizbo_Search]
	-- Add the parameters for the stored procedure here
	@DenominationID INT,
	@PrizeBondNumbers StringListTableType READONLY,
	@DrawNumber INT = 0
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	CREATE TABLE #PastSixYears(
			Year INT
	);

	IF (@DrawNumber = 0)
	BEGIN
		INSERT INTO #PastSixYears SELECT (year(GETDATE()));
		INSERT INTO #PastSixYears SELECT (year(GETDATE()) - 1);
		INSERT INTO #PastSixYears SELECT (year(GETDATE()) - 2);
		INSERT INTO #PastSixYears SELECT (year(GETDATE()) - 3);
		INSERT INTO #PastSixYears SELECT (year(GETDATE()) - 4);
		INSERT INTO #PastSixYears SELECT (year(GETDATE()) - 5);
	END

    -- Insert statements for procedure here
	SELECT
		pbdr.PrizeBondNumber AS 'PrizeBondNumber',
		pbdr.RewardType AS 'PrizeBondPosition',
		c.Name AS 'DrawLocation',
		CASE WHEN pbdr.RewardType = 1 THEN d.FirstPrize ELSE CASE WHEN pbdr.RewardType = 2 THEN d.SecondPrize ELSE d.ThirdPrize END END AS 'PrizeBondRewardAmount',
		pb.DrawNumber AS 'DrawNumber',
		pb.DrawDate AS 'DrawDate'
	FROM 
		dbo.PrizeBonds pb
	INNER JOIN
		dbo.PrizeBondDrawResults pbdr
			ON pb.ID = pbdr.PrizeBondID
			AND pbdr.PrizeBondNumber IN (SELECT ListItem FROM @PrizeBondNumbers)
	INNER JOIN
		dbo.Cities c
			ON pb.CityID = c.ID
	INNER JOIN
		dbo.Denominations d
			ON pb.DenominationID = d.ID
	WHERE
		(
			(@DrawNumber > 0 AND pb.DrawNumber =  @DrawNumber) 
			OR
			(pb.DrawNumber IN (SELECT DrawNumber FROM PrizeBonds WHERE DenominationID = @DenominationID AND DATEPART(yy, DrawDate) IN (SELECT Year FROM #PastSixYears )))
		)
		AND pb.DenominationID = @DenominationID
	ORDER BY
		pbdr.RewardType;

	IF (@DrawNumber <> 0)
	BEGIN
		SELECT
			pbdr.PrizeBondNumber AS 'PrizeBondNumber',
			pbdr.RewardType AS 'PrizeBondPosition',
			c.Name AS 'DrawLocation',
			CASE WHEN pbdr.RewardType = 1 THEN d.FirstPrize ELSE CASE WHEN pbdr.RewardType = 2 THEN d.SecondPrize ELSE d.ThirdPrize END END AS 'PrizeBondRewardAmount',
			pb.DrawNumber AS 'DrawNumber',
			pb.DrawDate AS 'DrawDate'
		FROM 
			dbo.PrizeBonds pb
		INNER JOIN
			dbo.PrizeBondDrawResults pbdr
				ON pb.ID = pbdr.PrizeBondID
		INNER JOIN
			dbo.Cities c
				ON pb.CityID = c.ID
		INNER JOIN
			dbo.Denominations d
				ON pb.DenominationID = d.ID
		WHERE
			pb.DrawNumber =  @DrawNumber
			AND pb.DenominationID = @DenominationID
		ORDER BY
			pbdr.RewardType;
	END

	IF OBJECT_ID('tempdb..#PastSixYears') IS NOT NULL DROP TABLE #PastSixYears
END