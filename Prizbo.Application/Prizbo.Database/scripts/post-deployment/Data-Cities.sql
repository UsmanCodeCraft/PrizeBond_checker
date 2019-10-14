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

SET IDENTITY_INSERT [dbo].[Cities] ON 

INSERT INTO dbo.Cities(ID, Name) VALUES(1, 'Karachi');
INSERT INTO dbo.Cities(ID, Name) VALUES(2, 'Peshawar');
INSERT INTO dbo.Cities(ID, Name) VALUES(3, 'Quetta');
INSERT INTO dbo.Cities(ID, Name) VALUES(4, 'Muzaffarabad');
INSERT INTO dbo.Cities(ID, Name) VALUES(5, 'Hyderabad');
INSERT INTO dbo.Cities(ID, Name) VALUES(6, 'Faisalabad');
INSERT INTO dbo.Cities(ID, Name) VALUES(7, 'Lahore');
INSERT INTO dbo.Cities(ID, Name) VALUES(8, 'Multan');
INSERT INTO dbo.Cities(ID, Name) VALUES(9, 'Rawalpindi');

SET IDENTITY_INSERT [dbo].[Cities] OFF
