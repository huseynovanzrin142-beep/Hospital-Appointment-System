
namespace Collection_Task
{
    public class OnDutyCalendar
    {
        public static int Year = DateTime.Now.Year;
        public static int Month = DateTime.Now.Month;
        public static int Day = DateTime.Now.Day;

        public static List<DateTime> Holidays = new List<DateTime>();
        static OnDutyCalendar() 
        {
            SetHolidays();
        }
        public static void SetHolidays()
        {
            Holidays.Add(new DateTime(Year, 1, 1));   // New Year's Day
            Holidays.Add(new DateTime(Year, 1, 2));   // New Year's Day (Day 2)
            Holidays.Add(new DateTime(Year, 1, 20));  // Black January (Martyrs' Day)
            Holidays.Add(new DateTime(Year, 3, 8));   // International Women's Day
            Holidays.Add(new DateTime(Year, 3, 9));   // Substitution for Sunday (Women's Day)
            Holidays.Add(new DateTime(Year, 3, 20));  // Novruz Holiday
            Holidays.Add(new DateTime(Year, 3, 21));  // Novruz Holiday
            Holidays.Add(new DateTime(Year, 3, 22));  // Novruz Holiday
            Holidays.Add(new DateTime(Year, 3, 23));  // Novruz Holiday
            Holidays.Add(new DateTime(Year, 3, 24));  // Novruz Holiday
            Holidays.Add(new DateTime(Year, 5, 9));   // Victory over Fascism Day
            Holidays.Add(new DateTime(Year, 5, 11));  // Substitution for Saturday (Victory Day)
            Holidays.Add(new DateTime(Year, 5, 28));  // Independence Day
            Holidays.Add(new DateTime(Year, 6, 15));  // National Salvation Day
            Holidays.Add(new DateTime(Year, 6, 26));  // Armed Forces Day
            Holidays.Add(new DateTime(Year, 11, 8));  // Victory Day
            Holidays.Add(new DateTime(Year, 11, 9));  // National Flag Day
            Holidays.Add(new DateTime(Year, 11, 10)); // Substitution for Sunday (Flag Day)
            Holidays.Add(new DateTime(Year, 12, 31)); // World Azerbaijanis Solidarity Day
        }

        public static Dictionary<DateTime, WorkSchedule> GenerateDoctorCalendar()
        {
            var calendar = new Dictionary<DateTime, WorkSchedule>();

            for (int month = DateTime.Now.Month; month <= 12; month++)
            {
                int days = DateTime.DaysInMonth(Year, month);
                int startDay = (month == DateTime.Now.Month) ? DateTime.Now.Day : 1;

                for (int day = startDay; day <= days; day++)
                {
                    DateTime date = new DateTime(Year, month, day);

                    if (!Holidays.Contains(date) &&
                        date.DayOfWeek != DayOfWeek.Saturday &&
                        date.DayOfWeek != DayOfWeek.Sunday)
                    {
                        calendar[date] = new WorkSchedule();
                    }
                }
            }
            return calendar;
        }



    }
}


