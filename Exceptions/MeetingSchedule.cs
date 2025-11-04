using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class MeetingSchedule
    {
        Meeting[] meetings = new Meeting[0];

        public void SetMeeting( DateTime fromdate , DateTime toTime, string fullname)
        {
            if (fromdate >= toTime)
            {
                throw new Exceptionsss.WrongDateIntervalException();
            }
            foreach (var meeting in meetings)
            {
                if (fromdate < meeting.ToDate && toTime > meeting.FromDate)
                {
                    throw new Exceptionsss.ReservedDateIntervalException();
                }
            }
            Meeting newMeeting = new Meeting(fromdate, toTime, fullname);
            Array.Resize(ref meetings, meetings.Length + 1);
            meetings[meetings.Length - 1] = newMeeting;
        }

    }
}
