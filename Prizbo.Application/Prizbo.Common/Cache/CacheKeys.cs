using System;
using System.Collections.Generic;
using System.Text;

namespace Prizbo.Common.Cache
{
    public static partial class CacheKeys
    {
        /// <summary>
        /// Last prize bond key
        /// </summary>
        public static string GetLastPrizeBondKey => "GetLastPrizeBond";

        /// <summary>
        /// Get denominations Draw
        /// </summary>
        /// <remarks>
        /// {0} : DenominationID
        /// </remarks>
        public static string GetDominationDrawKey => "GetDominationDraw-{0}";

        /// <summary>
        /// Get sibling schedules
        /// </summary>
        public static string GetSiblingScheduleKey => "GetSiblingSchedules";
    }
}
