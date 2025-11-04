using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class Meeting
    {
        public DateTime FromDate;
        public DateTime ToDate;
        public string FullName { get; set; }

        public Meeting(DateTime fromDate, DateTime toDate, string fullName)
        {
            FromDate = fromDate;
            ToDate = toDate;
            FullName = fullName;
        }

        public override string ToString()
        {            
            return $"Meeting with {FullName} from {FromDate} to {ToDate}";
        }
    }
}
