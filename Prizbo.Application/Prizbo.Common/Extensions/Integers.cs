namespace Prizbo.Common
{
    public static class Integers
    {
        /// <summary>
        /// Retrieve the ordinal value of integers >= 0
        /// </summary>
        /// <param name="number">The integer</param>
        /// <returns>The ordinal of the integer as a string</returns>
        /// <remarks>
        /// Only works for English-based cultures.
        /// Code from: http://stackoverflow.com/questions/20156/is-there-a-quick-way-to-create-ordinals-in-c/31066#31066
        /// With help: http://www.wisegeek.com/what-is-an-ordinal-number.htm
        /// </remarks>
        public static string OrdinalToString(this int number)
        {
            string result = number.ToString();

            if (number >= 0)
            {
                number %= 100;

                if ((number >= 11) && (number <= 13))
                {
                    result = number + "th";
                }
                else
                {
                    switch (number % 10)
                    {
                        case 1:
                            result = number + "st";
                            break;
                        case 2:
                            result = number + "nd";
                            break;
                        case 3:
                            result = number + "rd";
                            break;
                        default:
                            result = number + "th";
                            break;
                    }
                }
            }

            return result;
        }
    }
}