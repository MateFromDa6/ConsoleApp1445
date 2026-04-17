using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1445
{
    public class Participarion
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string role { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public bool paid { get; set; }
        public int price { get; set; }

        public override string ToString()
        {
            return $"{Name}--{Age}--{role}--{email}--{phone}--{paid}--{price}";
        }
        public Participarion(string name, int age,string role,string email, string phone, bool paid, int price)
        {
            Name = name;
            Age = age;
            this.role = role;
            this.email = email;
            this.phone = phone;
            this.paid = paid;
            this.price = price;
        }
        public Participarion(string[] data)
        {
            Name = data[0];
            Age = int.Parse(data[1]);
            role = data[2];
            email = data[3];
            phone = data[4];
            paid = bool.Parse(data[5]);
            price = int.Parse(data[6]);
        }
    }
}
