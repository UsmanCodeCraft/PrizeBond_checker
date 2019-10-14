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


SET IDENTITY_INSERT [dbo].[Schedules] ON 

INSERT INTO dbo.Schedules VALUES(1, 6, 1, '2019-01-02 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(2, 3, 2, '2019-01-15 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(3, 5, 4, '2019-02-01 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(4, 7, 3, '2019-02-01 00:00:00.000', 28)
INSERT INTO dbo.Schedules VALUES(5, 1, 6, '2019-02-15 00:00:00.000', 25)
INSERT INTO dbo.Schedules VALUES(6, 4, 5, '2019-02-15 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(7, 8, 7, '2019-03-01 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(8, 9, 9, '2019-03-11 00:00:00.000', 8)
INSERT INTO dbo.Schedules VALUES(9, 2, 8, '2019-03-15 00:00:00.000', 77)
INSERT INTO dbo.Schedules VALUES(10, 6, 9, '2019-04-01 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(11, 3, 7, '2019-04-15 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(12, 5, 5, '2019-05-02 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(13, 7, 1, '2019-05-02 00:00:00.000', 29)
INSERT INTO dbo.Schedules VALUES(14, 4, 8, '2019-05-15 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(15, 1, 3, '2019-05-15 00:00:00.000', 26)
INSERT INTO dbo.Schedules VALUES(16, 8, 6, '2019-06-03 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(17, 9, 2, '2019-06-10 00:00:00.000', 9)
INSERT INTO dbo.Schedules VALUES(18, 2, 4, '2019-06-17 00:00:00.000', 78)
INSERT INTO dbo.Schedules VALUES(19, 6, 6, '2019-07-02 00:00:00.000', 79)
INSERT INTO dbo.Schedules VALUES(20, 3, 1, '2019-07-15 00:00:00.000', 79)
INSERT INTO dbo.Schedules VALUES(21, 5, 3, '2019-08-01 00:00:00.000', 79)
INSERT INTO dbo.Schedules VALUES(22, 7, 9, '2019-08-01 00:00:00.000', 30)
INSERT INTO dbo.Schedules VALUES(23, 1, 5, '2019-08-16 00:00:00.000', 27)
INSERT INTO dbo.Schedules VALUES(24, 4, 2, '2019-08-16 00:00:00.000', 79)
INSERT INTO dbo.Schedules VALUES(25, 9, 4, '2019-09-11 00:00:00.000', 10)
INSERT INTO dbo.Schedules VALUES(26, 2, 7, '2019-09-16 00:00:00.000', 79)
INSERT INTO dbo.Schedules VALUES(27, 6, 4, '2019-10-01 00:00:00.000', 80)
INSERT INTO dbo.Schedules VALUES(28, 3, 9, '2019-10-15 00:00:00.000', 80)
INSERT INTO dbo.Schedules VALUES(29, 7, 8, '2019-11-01 00:00:00.000', 31)
INSERT INTO dbo.Schedules VALUES(30, 5, 7, '2019-11-01 00:00:00.000', 80)
INSERT INTO dbo.Schedules VALUES(31, 4, 6, '2019-11-15 00:00:00.000', 80)
INSERT INTO dbo.Schedules VALUES(32, 1, 1, '2019-11-15 00:00:00.000', 28)
INSERT INTO dbo.Schedules VALUES(33, 9, 3, '2019-12-10 00:00:00.000', 11)
INSERT INTO dbo.Schedules VALUES(34, 2, 2, '2019-12-16 00:00:00.000', 80)


SET IDENTITY_INSERT [dbo].[Schedules] OFF