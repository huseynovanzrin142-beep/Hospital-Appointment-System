using Collection_Task;

public class WorkSchedule
{
    public MorningShift? MorningShift { get; set; } = new MorningShift();
    public AfternoonShift? AfternoonShift { get; set; } = new AfternoonShift();
    public EveningShift? EveningShift { get; set; } = new EveningShift();

    public override string ToString()
    {
        return $"  [1] Morning  : {MorningShift!.ShiftHour} - : {MorningShift.ReservationStatus}\n" +
               $"  [2] Afternoon: {AfternoonShift!.ShiftHour} - : {AfternoonShift.ReservationStatus}\n" +
               $"  [3] Evening  : {EveningShift!.ShiftHour} - : {EveningShift.ReservationStatus}";
    }
}
