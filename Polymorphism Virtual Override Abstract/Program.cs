using System;
using Polymorphism_Virtual_Override_Abstract.Models;

namespace Polymorphism_Virtual_Override_Abstract
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                DoctorService service = new DoctorService();


                service.AddDoctor(new Doctor { Fullname = "Araz Huseynov", Age = 30, Email = "araz@mail.com", Address = "Baku" });
                service.AddDoctor(new Doctor { Fullname = "Lale Abbasova", Age = 42, Email = "lale@mail.com", Address = "Ganja" });
                service.AddDoctor(new Doctor { Fullname = "Ramil Quliyev", Age = 28, Email = "ramil@mail.com", Address = "Sumqayit" });
                service.AddDoctor(new Doctor { Fullname = "Murad Ismayilov", Age = 36, Email = "murad@mail.com", Address = "Sheki" });
                service.GetAll();
                service.SearchByFullname("Lale Abbasova");
                service.SortByAge();
                service.GetAverageByAge();
            }
        }
    }
}


