using System.Text.RegularExpressions;

namespace Collection_Task
{
    public class ValidationService
    {
        private string? Input { get; }
        public ValidationService(string input) { Input = input; }

        public ValidationService CheckNullOrEmpty()
        {
            if (string.IsNullOrWhiteSpace(Input))
                throw new ArgumentNullException(null, "Input cannot be null or empty!");
            return this;
        }

        public ValidationService CheckFormat()
        {
            if (!int.TryParse(Input, out _))
                throw new FormatException("Your choice must be a numeric value!");
            return this;
        }

        public ValidationService CheckRangeValidate(int maxRange)
        {
            // Input! usage is safe here as CheckNullOrEmpty is called first in your chain
            if (int.Parse(Input!) < 1 || int.Parse(Input!) > maxRange)
                throw new ArgumentOutOfRangeException(null, $"Please make a selection between 1 and {maxRange}!");
            return this;
        }

        public ValidationService CheckNameFormat()
        {
            if (Input!.Length < 2)
                throw new Exception("Name or Surname must be at least 2 characters long!");

            if (!Regex.IsMatch(Input, @"^[a-zA-ZİçöüğıəÇÖÜĞİƏ]+$"))
                throw new FormatException("Name or Surname must contain only letters!");
            return this;
        }

        public ValidationService CheckEmail()
        {
            if (Input!.Length <= 12)
                throw new Exception("Email must be at least 13 characters long!");

            if (!Input.EndsWith("@gmail.com"))
                throw new Exception("Only @gmail.com addresses are accepted!");
            return this;
        }

        public ValidationService CheckPhone()
        {
            if (Input!.Length < 13)
                throw new Exception("Phone number must follow the (+994)XXXXXXXXX format!");

            if (!Input.StartsWith("(+994)"))
                throw new Exception("Phone number must start with country code (+994)!");
            return this;
        }

        public ValidationService CheckSelection(int max)
        {
            if (!int.TryParse(Input, out int val) || val < 1 || val > max)
                throw new ArgumentOutOfRangeException(null, $"Please choose an option between 1 and {max}!");
            return this;
        }

        public string Validate() => Input!;
    }
}


