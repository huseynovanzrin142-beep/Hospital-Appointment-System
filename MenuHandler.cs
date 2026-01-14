namespace Collection_Task
{
    public class MenuHandler
    {
        private readonly Hospital _hospital;
        private readonly Menu _menu;
        private readonly InputService _inputService;
        private User? _currentUser;

        public MenuHandler(Hospital hospital, Menu menu, InputService inputService)
        {
            _hospital = hospital;
            _menu = menu;
            _inputService = inputService;
        }

        public void Start()
        {
            UserReceiver receiver = new UserReceiver();
            _currentUser = new User();

            _currentUser = receiver.SetUserData(_inputService, _currentUser);

            while (true)
            {
                _menu.ShowMainMenu();
                string choice = _inputService.ProcessInputForSelection(2);
                if (choice == "2") break;

                HandleDepartmentSelection();
            }
        }

        private void HandleDepartmentSelection()
        {
            while (true)
            {
                Console.WriteLine("\nChoose Department:\n1. Pediatrics\n2. Traumatology\n3. Stomatology\n4. Back");
                string depChoice = _inputService.ProcessInputForSelection(4);
                if (depChoice == "4") return;

                Department? selectedDep = depChoice switch
                {
                    "1" => _hospital.Pediatrics,
                    "2" => _hospital.Traumatology,
                    "3" => _hospital.Stomatology,
                    _ => null
                };

                if (selectedDep != null)
                    HandleDoctorSelection(selectedDep);
            }
        }

        private void HandleDoctorSelection(Department department)
        {
            while (true)
            {
                _menu.ShowDoctorSelectionMenu();
                string choice = _inputService.ProcessInputForSelection(3);
                if (choice == "3") return;

                if (choice == "1")
                {
                    department.ShowDoctors();
                    continue;
                }

                if (department.Doctors.Count == 0)
                {
                    Console.WriteLine("No doctors available in this department.");
                    return;
                }

                Console.WriteLine($"\nEnter Doctor's index (1 to {department.Doctors.Count}):");
                int docIdx = int.Parse(_inputService.ProcessInputForSelection(department.Doctors.Count)) - 1;

                HandleBooking(department.Doctors[docIdx]);
            }
        }

        private void HandleBooking(Doctor doctor)
        {
            while (true)
            {
                _menu.ShowScheduleMenu();
                string choice = _inputService.ProcessInputForSelection(2);
                if (choice == "2") return;

                var myCalendar = doctor.Calendar?.MyCalendar;

                if (myCalendar == null || myCalendar.Count == 0)
                {
                    Console.WriteLine("This doctor has no available work days.");
                    return;
                }

                foreach (var day in myCalendar)
                {

                    Console.WriteLine($"\nDate: {day.Key.ToShortDateString()}");

                   
                    Console.WriteLine(day.Value.ToString());

                    Console.WriteLine("\n1. Book for this day\n2. Next Day\n3. Cancel");
                    string subChoice = _inputService.ProcessInputForSelection(3);

                    if (subChoice == "3") return;
                    if (subChoice == "2") continue;

                    Console.WriteLine("Select Shift: 1. Morning, 2. Afternoon, 3. Evening");
                    int shiftChoice = int.Parse(_inputService.ProcessInputForSelection(3));

                    Shift? selectedShift = shiftChoice switch
                    {
                        1 => day.Value.MorningShift,
                        2 => day.Value.AfternoonShift,
                        3 => day.Value.EveningShift,
                        _ => null
                    };

                    if (selectedShift == null) continue;

                    if (selectedShift.ReservationStatus == ReservationStatus.Closed)
                    {
                        Console.WriteLine("The reservation is full for this hour.");
                    }
                    else
                    {
                        selectedShift.AddPatient();
                        Console.WriteLine($"\nSuccessfully booked for {doctor.Name} at {selectedShift.ShiftHour}");
                        return; 
                    }
                }
                Console.WriteLine("No more available dates for this doctor.");
                break;
            }
        }
    }
}
