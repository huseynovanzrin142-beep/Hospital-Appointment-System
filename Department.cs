
namespace Collection_Task
{
    public abstract class Department
    {
        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public abstract void ShowDoctors();


    }
    public class Pediatrics : Department
    {
        public override void ShowDoctors()
        {
            foreach (var doctor in Doctors)
            {
                Console.WriteLine(doctor.ToString());
            }
        }
    }

    public class Traumatology : Department
    {
        public override void ShowDoctors()
        {
            foreach (var doctor in Doctors)
            {
                Console.WriteLine(doctor.ToString());
            }
        }
    }
    public class Stomatology : Department
    {
        public override void ShowDoctors()
        {
            foreach (var doctor in Doctors)
            {
                Console.WriteLine(doctor.ToString());
            }
        }
    }
}
