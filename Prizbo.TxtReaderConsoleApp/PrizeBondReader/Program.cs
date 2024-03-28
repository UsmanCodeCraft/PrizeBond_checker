using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace PrizeBondReader
{
    class Program
    {
        // Default folder  
        static readonly string rootFolder = @"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader";
        //Default file. MAKE SURE TO CHANGE THIS LOCATION AND FILE PATH TO YOUR FILE 
        //static readonly string textFile = @"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader\01-10-2019-Rs-15000.txt";
        static readonly string textFile = @"C:\Users\win 10\Documents\Project\Prizbopk\Prizbo.TxtReaderConsoleApp\PrizeBondReader\01-10-2019-Rs-15000.txt";

        static void Main(string[] args)
        {
            string fileContent = string.Empty;

            var timer = new Stopwatch();
            TimeSpan timeTaken;

            timer.Start();
            fileContent = ReadFileLineByLine();
            timer.Stop();
            timeTaken = timer.Elapsed;
            Console.WriteLine("2.Time taken: " + timeTaken.ToString(@"m\:ss\.fff"));
            Console.ReadKey();
        }

        public static string ReadFileEntire()
        {
            string fileContent = string.Empty;
            PrizeBond drawInformation = new PrizeBond();

            if (File.Exists(textFile))
            {
                // Read entire text file content in one string  
                fileContent = File.ReadAllText(textFile);
            }

            return fileContent;
        }

        public static string ReadFileLineByLine()
        {
            string fileContent = string.Empty;
            PrizeBond drawInformation = new PrizeBond();
            bool firstWinnerRead = false, secondWinnerRead = false, thirdWinnerRead = false, isValid = false;
            int parseValue = 0;

            if (File.Exists(textFile))
            {
                // Read a text file line by line.
                string[] lines = File.ReadAllLines(textFile);

                foreach (string line in lines)
                {
                    string lineValue = line.ToLower().Trim();

                    if (lineValue.Contains("draw of"))
                    {
                        string drawValue = string.Empty;

                        foreach (char c in lineValue)
                        {
                            if (char.IsDigit(c))
                            {
                                drawValue += c;
                            }
                        }

                        isValid = int.TryParse(drawValue, out parseValue);

                        if (isValid)
                        {
                            drawInformation.DrawBondValue = parseValue;
                        }
                    }
                    else if (lineValue.Contains("held at"))
                    {
                        int drawCityStartIndex = lineValue.IndexOf("at");
                        drawInformation.DrawCity = lineValue.Substring(drawCityStartIndex + 3).ToUpper();
                    }
                    else if (lineValue.Contains("draw no"))
                    {
                        string drawNumber = string.Empty;

                        foreach (char c in lineValue)
                        {
                            if (char.IsDigit(c))
                            {
                                drawNumber += c;
                            }
                        }

                        isValid = int.TryParse(drawNumber, out parseValue);

                        if (isValid)
                        {
                            drawInformation.DrawNumber = Convert.ToInt32(parseValue);
                        }
                    }
                    else if (lineValue.Contains("date"))
                    {
                        string drawDate = string.Empty;

                        foreach (char c in line)
                        {
                            if (char.IsDigit(c) || c == '/')
                            {
                                drawDate += c;
                            }
                        }

                        drawInformation.DrawDate = Convert.ToDateTime(drawDate);
                    }
                    else if (lineValue.Contains("first prize"))
                    {
                        string firstPrize = string.Empty;

                        foreach (char c in lineValue)
                        {
                            if (char.IsDigit(c))
                            {
                                firstPrize += c;
                            }
                        }

                        isValid = int.TryParse(firstPrize, out parseValue);
                        firstWinnerRead = true;

                        if (isValid)
                        {
                            drawInformation.FirstWinnerBondPrize = parseValue;
                        }
                    }
                    else if (lineValue.Contains("second prize"))
                    {
                        string secondPrize = string.Empty;

                        foreach (char c in lineValue)
                        {
                            if (char.IsDigit(c))
                            {
                                secondPrize += c;
                            }
                        }

                        isValid = int.TryParse(secondPrize, out parseValue);
                        secondWinnerRead = true;

                        if (isValid)
                        {
                            drawInformation.SecondWinnerBondPrize = parseValue;
                        }
                    }
                    else if (lineValue.Contains("third prize"))
                    {
                        string thirdPrize = string.Empty;

                        foreach (char c in lineValue)
                        {
                            if (char.IsDigit(c))
                            {
                                thirdPrize += c;
                            }
                        }

                        isValid = int.TryParse(thirdPrize, out parseValue);
                        thirdWinnerRead = true;

                        if (isValid)
                        {
                            drawInformation.ThirdWinnerBondPrize = parseValue;
                        }
                    }
                    else if (!lineValue.Contains("------------") && !string.IsNullOrEmpty(line))
                    {
                        if (firstWinnerRead == true && secondWinnerRead == false && thirdWinnerRead == false)
                        {
                            isValid = IsValidIntegerString(line);

                            if (isValid)
                            {
                                drawInformation.FirstWinnerBondNumber = line;
                            }
                        }
                        else if (firstWinnerRead == true && secondWinnerRead == true && thirdWinnerRead == false)
                        {
                            var secondWinner = new List<string>();
                            var secondWinnerList = line.Trim().Split("\t");

                            foreach (var second in secondWinnerList)
                            {
                                isValid = IsValidIntegerString(second);

                                if (isValid)
                                {
                                    secondWinner.Add(second);
                                }
                            }

                            if (drawInformation.SecondWinnderBondNumbers == null)
                            {
                                drawInformation.SecondWinnderBondNumbers = new List<string>();
                            }

                            drawInformation.SecondWinnderBondNumbers = secondWinner;
                        }
                        else if (firstWinnerRead == true && secondWinnerRead == true && thirdWinnerRead == true)
                        {
                            var thirdWinner = new List<string>();
                            var thirdWinnerList = line.Trim().Split("\t");

                            foreach (var third in thirdWinnerList)
                            {
                                isValid = IsValidIntegerString(third);

                                if (isValid)
                                {
                                    thirdWinner.Add(third);
                                }
                            }

                            if (drawInformation.ThirdWinnerBondNumbers == null)
                            {
                                drawInformation.ThirdWinnerBondNumbers = new List<string>();
                            }

                            drawInformation.ThirdWinnerBondNumbers.AddRange(thirdWinner);
                        }
                    }
                    fileContent += line;
                }
            }

            PrintBond(drawInformation);
            //PrizboDAL.Prizbo_AddDrawResult(drawInformation);

            return fileContent;
        }

        public static string ReadFileByStream()
        {
            string fileContent = string.Empty;
            PrizeBond drawInformation = new PrizeBond();

            if (File.Exists(textFile))
            {
                // Read file using StreamReader. Reads file line by line
                using (StreamReader file = new StreamReader(textFile))
                {
                    int counter = 0;
                    string ln;

                    while ((ln = file.ReadLine()) != null)
                    {
                        fileContent += ln;
                        counter++;
                    }
                    file.Close();
                }
            }

            return fileContent;
        }

        public static void PrintBond(PrizeBond prizeBond)
        {
            Console.WriteLine($"Prize Bond Value is {prizeBond.DrawBondValue}");
            Console.WriteLine($"Prize Bond City is {prizeBond.DrawCity}");
            Console.WriteLine($"Prize Bond Draw Number is {prizeBond.DrawNumber}");
            Console.WriteLine($"Prize Bond Draw Date is {prizeBond.DrawDate}");
            Console.WriteLine($"Prize Bond First Winner Bond Prize is {prizeBond.FirstWinnerBondPrize}");
            Console.WriteLine($"Prize Bond First Winner Bond Number is {prizeBond.FirstWinnerBondNumber}");
            Console.WriteLine($"Prize Bond Second Winner Bond Prize is {prizeBond.SecondWinnerBondPrize}");
            Console.WriteLine($"Prize Bond Second Winner Bond Numbers is {string.Join(", ", prizeBond.SecondWinnderBondNumbers)}");
            Console.WriteLine($"Prize Bond Third Winner Bond Prize is {prizeBond.ThirdWinnerBondPrize}");
            Console.WriteLine($"Prize Bond Third Winner Bond Numbers is {string.Join(", ", prizeBond.ThirdWinnerBondNumbers)}");
        }

        public static bool IsValidIntegerString(string data)
        {
            bool isNumber = true;

            foreach (var item in data)
            {
                if (!char.IsNumber(item))
                {
                    isNumber = false;
                }

                if (!isNumber)
                {
                    break;
                }
            }

            return isNumber;
        }
    }
}






using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace PrizeBondReader
{
    class Program
    {
        // Default folder  
        static readonly string rootFolder = @"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader";

        // Add a list to store file paths of prize bond text files
        static readonly List<string> textFiles = new List<string>
        {
            @"C:\Users\win 10\Documents\Project\Prizbopk\Prizbo.TxtReaderConsoleApp\PrizeBondReader\01-10-2019-Rs-15000.txt",
            // Add more file paths as needed
        };

        static void Main(string[] args)
        {
            // Iterate over each file path and process the prize bond files
            foreach (string textFile in textFiles)
            {
                string fileContent = string.Empty;

                var timer = new Stopwatch();
                TimeSpan timeTaken;

                timer.Start();
                fileContent = ReadFileLineByLine(textFile); // Pass the file path to the method
                timer.Stop();
                timeTaken = timer.Elapsed;
                Console.WriteLine("2.Time taken: " + timeTaken.ToString(@"m\:ss\.fff"));
                Console.ReadKey();
            }
        }

        // Modify the method to accept the file path as a parameter
        public static string ReadFileLineByLine(string textFile)
        {
            string fileContent = string.Empty;
            PrizeBond drawInformation = new PrizeBond();
            bool firstWinnerRead = false, secondWinnerRead = false, thirdWinnerRead = false, isValid = false;
            int parseValue = 0;

            if (File.Exists(textFile))
            {
                // Read a text file line by line.
                string[] lines = File.ReadAllLines(textFile);

                foreach (string line in lines)
                {
                    string lineValue = line.ToLower().Trim();

                    // Remaining code remains the same
                    // Update logic to process each line of the file
                }
            }

            // Returning fileContent is optional based on your requirements
            return fileContent;
        }

        // The rest of the methods remain unchanged
        // You can continue to use them to process the prize bond information
        // and print the results as needed
    }
}
