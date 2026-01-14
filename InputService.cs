namespace Collection_Task
{
    public class InputService 
    {
        public string GetDataFromUser()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        public string CheckNameOrSurname()
        {
            while (true)
            {
                try
                {
                    string rawInput = GetDataFromUser();
                    string result = new ValidationService(rawInput)
                        .CheckNullOrEmpty()
                        .Validate();
                    return result;
                }
                catch (ArgumentNullException e) { Console.WriteLine(e.Message); }
            }
        }

        public string CheckPhone(User user)
        {
            while (true)
            {
                try
                {
                    string rawInput = GetDataFromUser();
                    string result = new ValidationService(rawInput)
                        .CheckNullOrEmpty()
                        .CheckPhone()
                        .Validate();

                    user.Phone = result;
                    return result;
                }
                catch (Exception e) when (e is ArgumentNullException || e is PhoneLengthException || e is InvalidCountryCodeException)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        public string CheckEmail(User user)
        {
            while (true)
            {
                try
                {
                    string rawInput = GetDataFromUser();
                    string result = new ValidationService(rawInput)
                        .CheckNullOrEmpty()
                        .CheckEmail()
                        .Validate();

                    user.Email = result;
                    return result;
                }
                catch (Exception e) when (e is ArgumentNullException || e is EmailLengthException || e is InvalidEmailDomainException)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        public string ProcessInputForSelection(int maxRange)
        {
            while (true)
            {
                try
                {
                    string rawInput = GetDataFromUser();
                    string result = new ValidationService(rawInput)
                        .CheckNullOrEmpty()
                        .CheckFormat()
                        .CheckRangeValidate(maxRange)
                        .Validate();
                    return result;
                }
                catch (Exception e) { Console.WriteLine(e.Message); }
            }
        }
    }
}

