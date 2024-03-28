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

INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(1, 'Karachi', '/images/Karachi.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(2, 'Peshawar', '/images/Peshawar.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(3, 'Quetta', '/images/Quetta.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(4, 'Muzaffarabad', '/images/Muzaffarabad.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(5, 'Hyderabad', '/images/Hyderabad.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(6, 'Faisalabad', '/images/Faisalabad.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(7, 'Lahore', '/images/Lahore.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(8, 'Multan', '/images/Multan.png');
INSERT INTO dbo.Cities(ID, Name, ImageURL) VALUES(9, 'Rawalpindi', '/images/Rawalpindi.png');

SET IDENTITY_INSERT [dbo].[Cities] OFF
