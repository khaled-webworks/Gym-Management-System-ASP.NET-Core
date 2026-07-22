using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities.Helpers
{
    public static class DateTimeHelpers
    {
        public static DateTime EgyptNow
        {
            get
            {
                var egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");

                return TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    egyptTimeZone);
            }
        }
    }
}
