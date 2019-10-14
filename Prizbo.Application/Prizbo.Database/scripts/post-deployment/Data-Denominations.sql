/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

SET IDENTITY_INSERT [dbo].[Denominations] ON 

INSERT INTO dbo.Denominations VALUES(1, 100, 700000, 200000, 1000, 1, 3 ,1199, '100');
INSERT INTO dbo.Denominations VALUES(2, 200, 750000, 250000, 1250, 1, 5, 2394, '200');
INSERT INTO dbo.Denominations VALUES(3, 750, 1500000, 500000, 9300, 1, 3, 1696, '750');
INSERT INTO dbo.Denominations VALUES(4, 1500, 3000000, 1000000, 18500, 1, 3, 1696, '1500');
INSERT INTO dbo.Denominations VALUES(5, 7500, 15000000, 5000000, 93000, 1, 3, 1696, '7500');
INSERT INTO dbo.Denominations VALUES(6, 15000, 30000000, 10000000, 185000, 1, 3, 1696, '15000');
INSERT INTO dbo.Denominations VALUES(7, 25000, 50000000, 15000000, 312000, 1, 3, 1696, '25000');
INSERT INTO dbo.Denominations VALUES(8, 40000, 75000000, 25000000, 500000, 1, 3, 1696, '40000');
INSERT INTO dbo.Denominations VALUES(9, 40000, 75000000, 25000000, 500000, 1, 3, 1696, 'Premium');

SET IDENTITY_INSERT [dbo].[Denominations] OFF 