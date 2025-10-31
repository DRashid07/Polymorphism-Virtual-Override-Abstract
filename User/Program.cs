namespace User
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                User user = new User("Ali", 20, "Test1234");
                Console.WriteLine("User uğurla yaradıldı!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta: " + ex.Message);
            }

        }
    }
}
