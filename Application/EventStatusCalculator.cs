using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public static class EventStatusCalculator
    {
        public static string GetStatus(DateTime start, DateTime finish)
        {
            var now = DateTime.UtcNow;

            if (now < start)
                return "recruiting";

            if (now >= start && now <= finish)
                return "started";

            return "finished";
        }
    }
}
