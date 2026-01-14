
namespace Collection_Task
{
    public class ReceptionHour
    {
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public override string ToString()
        {
            return $"{StartTime} - {EndTime}";
        }

    }
}
