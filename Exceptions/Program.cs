using Exceptions;

MeetingSchedule schedule = new MeetingSchedule();

try
{
    schedule.SetMeeting(
        new DateTime(2025,11,5,10,0,0),
        new DateTime(2025,11,5,11,0,0),
        "Said Mammadov");

    schedule.SetMeeting(
        new DateTime(2025,11,5,11,0,0),
        new DateTime(2025,11,5,12,0,0),
        "sd md");

    schedule.SetMeeting(
        new DateTime(2025, 11, 5, 10, 30, 0),
        new DateTime(2025, 11, 5, 11, 30, 0),
        "s m");
}
catch (Exceptionsss.WrongDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
}
catch (Exceptionsss.ReservedDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
}
