namespace User.Models
{
    internal class User
    {
        private string _username;
        private int _age;
        private string _password;

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Username boş ola bilməz.");
                _username = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 0)
                    throw new Exception("Age mənfi ola bilməz.");
                _age = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Password boş ola bilməz.");

                if (value.Length < 8)
                    throw new Exception("Password minimum 8 simvol olmalıdır.");

                if (!HasUpper(value))
                    throw new Exception("Passwordda ən az 1 böyük hərf olmalıdır.");

                if (!HasDigit(value))
                    throw new Exception("Passwordda ən az 1 rəqəm olmalıdır.");

                _password = value;
            }
        }

        public User(string username, int age, string password)
        {
            Username = username;
            Age = age;
            Password = password;
        }

        private bool HasUpper(string text)
        {
            foreach (char c in text)
            {
                if (char.IsUpper(c)) return true;
            }
            return false;
        }

        private bool HasDigit(string text)
        {
            foreach (char c in text)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }
    }
}




