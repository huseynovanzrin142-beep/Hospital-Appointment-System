using System;
using System.Collections.Generic;

namespace Collection_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Pediatrics pediatrics = new Pediatrics();
            pediatrics.Doctors.AddRange(new List<Doctor>
{
    new Doctor("James", "Wilson") { WorkExperience = "10 years" },
    new Doctor("Robert", "Smith") { WorkExperience = "5 years" }
});

            Traumatology traumatology = new Traumatology();
            traumatology.Doctors.AddRange(new List<Doctor>
{
    new Doctor("Michael", "Brown") { WorkExperience = "8 years" },
    new Doctor("Emily", "Davis") { WorkExperience = "12 years" }
});

            Stomatology stomatology = new Stomatology();
            stomatology.Doctors.AddRange(new List<Doctor>
{
    new Doctor("David", "Miller") { WorkExperience = "3 years" }
});

            Hospital hospital = new Hospital
            {
                Pediatrics = pediatrics,
                Traumatology = traumatology,
                Stomatology = stomatology
            };


            Menu menu = new Menu();
            InputService inputService = new InputService();

            MenuHandler handler = new MenuHandler(hospital, menu, inputService);

            Console.WriteLine("\n\t\t\t\t\t======== WELCOME TO HOSPITAL SYSTEM 2026 ========");

            handler.Start();
        }
    }
}

