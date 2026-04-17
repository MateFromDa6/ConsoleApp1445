using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1445
{
    public class Trip
    {
        public List<Participarion> Participarions {get; set; }
        public string Destination { get; set; }
        public int maxCapacitiy { get; set; }
        public int pricePerPerson { get; set; }

        public Trip(List<Participarion> participarions, string destination, int maxCapacitiy, int pricePerPerson)
        {
            Participarions = participarions;
            Destination = destination;
            this.maxCapacitiy = maxCapacitiy;
            this.pricePerPerson = pricePerPerson;
            
        }
        public Trip(string[] data)
        {
            Destination = data[0];
            maxCapacitiy = int.Parse(data[1]);
            pricePerPerson = int.Parse(data[2]);
            Participarions = new List<Participarion>();
        }
        public void AddParticipant(Participarion p)
        {
            if (Participarions.Count < maxCapacitiy)
            {
                Participarions.Add(p);
                
            }
           
        }
        
        public bool RemoveParticipant(string name)
        {
            var participant = Participarions.FirstOrDefault(p => p.Name == name);
            if (participant != null)
            {
                Participarions.Remove(participant);
                return true;
            }
            return false;
        }
        public int CountParticipants()
        {
            return Participarions.Count;
        }
        public int CountStudents()
        {
            return Participarions.Count(p => p.role == "diák");
        }
        public int countTeachers()
        {
            return Participarions.Count(p => p.role == "tanár");
        }
        public List<Participarion> GetUnpaidParticipants()
        {
            return Participarions.Where(p => !p.paid).ToList();
        }
        public int GetTotalIncome()
        {
            int sum = 0;
            foreach (var x in Participarions) 
            {
                sum = sum + x.price;
                
            }
            return sum;
        }
        public bool IsFull()
        {
            return Participarions.Count >= maxCapacitiy;
        }

        public bool FindByEmail(string email)
        {
            foreach (var x in Participarions)
            {
                if (x.email == email)
                {
                    return true;
                }
            }
            return false;
        }





    }
}
