
namespace Collection_Task
{
    public class Shift
    {
        public Shift()
        {
            SetShiftHour();
        }
        public int PatientCapacity { get; set; } = 3;
        public ReservationStatus ReservationStatus { get; set; } = ReservationStatus.Available;
        public int CurrentPatients { get; set; } = 0;
        public ReceptionHour? ShiftHour { get; set; } = new ReceptionHour();
        public virtual void SetShiftHour() { }
        public void AddPatient()
        {
            if (CurrentPatients < PatientCapacity)
            {
                CurrentPatients++;
                if (CurrentPatients == PatientCapacity) 
                {
                    ReservationStatus = ReservationStatus.Closed;
                    Console.WriteLine("The reservation is full for this hour.\n");
                }
                    
            }
        }


    }
    public class MorningShift : Shift
    {
        public override void SetShiftHour()
        {
            TimeOnly time = new TimeOnly(9, 0);
            ShiftHour!.StartTime = time;
            ShiftHour!.EndTime = time.AddHours(3);
        }

    }
    public class AfternoonShift : Shift
    {
        public override void SetShiftHour()
        {
            TimeOnly time = new TimeOnly(13, 0);
            ShiftHour!.StartTime = time;
            ShiftHour!.EndTime = time.AddHours(3);
        }
    }
    public class EveningShift : Shift
    {
        public override void SetShiftHour()
        {
            TimeOnly time = new TimeOnly(17, 0);
            ShiftHour!.StartTime = time;
            ShiftHour!.EndTime = time.AddHours(3);
        }
    }


}
