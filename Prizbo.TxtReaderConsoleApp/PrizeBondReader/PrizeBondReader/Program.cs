using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace PrizeBondReader
{
    public class PrizeBond
    {
        public int DrawBondValue { get; set; }
        public string DrawCity { get; set; }
        public int DrawNumber { get; set; }
        public DateTime DrawDate { get; set; }
        public int FirstWinnerBondNumber { get; set; }
        public int FirstWinnerBondPrize { get; set; }
        public List<int> SecondWinnderBondNumbers { get; set; }
        public int SecondWinnerBondPrize { get; set; }
        public List<int> ThirdWinnerBondNumbers { get; set; }
        public int ThirdWinnerBondPrize { get; set; }
    }

    class Program
    {
        // Default folder  
        static readonly string rootFolder = @"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader";
        //Default file. MAKE SURE TO CHANGE THIS LOCATION AND FILE PATH TO YOUR FILE 
        static readonly string textFile = @"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader\01-10-2019-Rs-15000.txt";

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
                            isValid = int.TryParse(line, out parseValue);

                            if (isValid)
                            {
                                drawInformation.FirstWinnerBondNumber = parseValue;
                            }
                        }
                        else if (firstWinnerRead == true && secondWinnerRead == true && thirdWinnerRead == false)
                        {
                            var secondWinner = new List<int>();
                            var secondWinnerList = line.Trim().Split("\t");

                            foreach (var second in secondWinnerList)
                            {
                                isValid = int.TryParse(second, out parseValue);

                                if (isValid)
                                {
                                    secondWinner.Add(parseValue);
                                }
                            }

                            drawInformation.SecondWinnderBondNumbers = secondWinner;
                        }
                        else if (firstWinnerRead == true && secondWinnerRead == true && thirdWinnerRead == true)
                        {
                            var thirdWinner = new List<int>();
                            var thirdWinnerList = line.Trim().Split("\t");

                            foreach (var third in thirdWinnerList)
                            {
                                isValid = int.TryParse(third, out parseValue);

                                if (isValid)
                                {
                                    thirdWinner.Add(parseValue);
                                }
                            }

                            if (drawInformation.ThirdWinnerBondNumbers == null)
                            {
                                drawInformation.ThirdWinnerBondNumbers = new List<int>();
                            }

                            drawInformation.ThirdWinnerBondNumbers.AddRange(thirdWinner);
                        }
                    }
                    fileContent += line;
                }
            }

            PrintBond(drawInformation);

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
                        fileContent+=ln;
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
    }
}