namespace Collection_Task
{
    public class Menu
    {
        public void ShowMainMenu()
        {
            Console.WriteLine("1. Select Shift\n" +
                              "2. Exit");
        }

        public void ShowDoctorSelectionMenu()
        {
            Console.WriteLine("1. Look Doctors\n" +
                              "2. Choose Doctor\n" +
                              "3. Back");
        }

        public void ShowScheduleMenu()
        {
            Console.WriteLine("1. Look Doctor's Work Hours\n" +
                              "2. Back");
        }
    }
}