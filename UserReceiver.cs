namespace Collection_Task
{
    public class UserReceiver
    {
        public User SetUserData(InputService inputService, User user)
        {
            Console.WriteLine("\n\t\t\t\t\t\t=== User Registration ===");

            Console.WriteLine("\n Enter Name: ");
            user.Name = inputService.CheckNameOrSurname();

            Console.WriteLine("\n Enter Surname: ");
            user.Surname = inputService.CheckNameOrSurname();

            Console.WriteLine("Enter Email: ");
     
            user.Email = inputService.CheckEmail(user);

            Console.WriteLine("Enter Phone: ");
    
            user.Phone = inputService.CheckPhone(user);

         
            return user;
        }
    }
}
