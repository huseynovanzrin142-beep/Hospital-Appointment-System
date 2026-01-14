namespace Collection_Task
{
    public class Calendar
    {
        public WorkSchedule? WorkShedule { get; set; } = new WorkSchedule();

        public static OnDutyCalendar? OnDutyCalendar { get; set; }
        public Dictionary<DateTime, WorkSchedule> MyCalendar { get; set; } = new();

        public Calendar()
        {
            MyCalendar = Collection_Task.OnDutyCalendar.GenerateDoctorCalendar();
        }

        public override string ToString()
        {
            return $"Morning Shift:  {WorkShedule!.MorningShift!.ShiftHour} {WorkShedule?.MorningShift?.ReservationStatus}\n" +
                   $"Afternoon Shift:  {WorkShedule!.AfternoonShift!.ShiftHour} {WorkShedule?.AfternoonShift?.ReservationStatus}\n" +
                   $"Evening Shift:  {WorkShedule!.EveningShift!.ShiftHour} {WorkShedule?.EveningShift?.ReservationStatus}";
        }
    }
}
