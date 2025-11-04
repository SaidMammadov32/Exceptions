using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class Exceptionsss
    {
        public class ReservedDateIntervalException : ApplicationException
        {
            public ReservedDateIntervalException(): base("Gonderilmis tarix intervalinda meeting  var")
            {

            }
            
        }
        public class WrongDateIntervalException : ApplicationException
        {
            public WrongDateIntervalException() : base("Fromdate todate den kicikdir ")
            {
            }
        }
    }
}
