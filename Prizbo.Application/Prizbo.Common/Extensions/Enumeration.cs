using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Prizbo.Common
{
    public static class Enumeration
    {
        /// <summary>
        /// Retrieve text from description
        /// </summary>
        /// <param name="enumValue">Enum value</param>
        /// <returns>The string value for enum</returns>
        public static string ToDescriptionString(this Enum enumValue)
        {
            Type type = enumValue.GetType();
            string name = Enum.GetName(type, enumValue);

            MemberInfo member = type.GetMembers()
                .Where(w => w.Name == name)
                .FirstOrDefault();

            DescriptionAttribute attribute = member != null
                ? member.GetCustomAttributes(true)
                    .Where(w => w.GetType() == typeof(DescriptionAttribute))
                    .FirstOrDefault() as DescriptionAttribute
                : null;

            return attribute != null ? attribute.Description : name;
        }
    }
}
