namespace Polymorphism_Virtual_Override_Abstract.Models
{
    internal class Doctor
    {
        public string Fullname;
        public int Age;
        public string Email;
        public string Address;
    }

    internal class DoctorService
    {
        private List<Doctor> doctors = new List<Doctor>();


        public void AddDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
            Console.WriteLine($"{doctor.Fullname} əlavə olundu.");
        }


        public void GetAll()
        {
            if (doctors.Count == 0)
            {
                Console.WriteLine("Həkim siyahısı boşdur.");
                return;
            }

            Console.WriteLine("\n==== Bütün həkimlər ====");
            foreach (var d in doctors)
            {
                Console.WriteLine($"Fullname: {d.Fullname}, Age: {d.Age}, Email: {d.Email}, Address: {d.Address}");
            }
        }


        public void SearchByFullname(string fullname)
        {
            var found = doctors.FirstOrDefault(d => d.Fullname.Equals(fullname, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                Console.WriteLine($"\nTapıldı: {found.Fullname} | Yaş: {found.Age} | Email: {found.Email} | Ünvan: {found.Address}");
            }
            else
            {
                Console.WriteLine($"\n{fullname} adlı həkim tapılmadı.");
            }
        }


        public void SortByAge()
        {
            if (doctors.Count == 0)
            {
                Console.WriteLine("Siyahıda həkim yoxdur.");
                return;
            }

            var sorted = doctors.OrderBy(d => d.Age).ToList();

            Console.WriteLine("\n==== Həkimlər yaşa görə sıralandı ====");
            foreach (var d in sorted)
            {
                Console.WriteLine($"{d.Fullname} | Yaş: {d.Age}");
            }
        }


        public void GetAverageByAge()
        {
            if (doctors.Count == 0)
            {
                Console.WriteLine("Siyahıda həkim yoxdur.");
                return;
            }

            double average = doctors.Average(d => d.Age);
            Console.WriteLine($"\nOrta yaş: {average:F1}");
        }
    }
}

