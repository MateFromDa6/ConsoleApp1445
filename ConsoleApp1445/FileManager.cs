using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1445
{
    public class FileManager
    {
        public static List<Participarion> ReadFile(string FileName)
        {
            List<Participarion> participarions = new List<Participarion>();
                try
                {
                    
                    foreach (string x in File.ReadAllLines(FileName, Encoding.UTF8)) 
                    {
                        string[] temp = x.Split(";");
                        if (temp.Length == 7)
                        {
                            participarions.Add(new Participarion(temp));
                        

                    }
                    
                    }
                
                }
                catch (Exception e)
                {

                    Console.WriteLine(e.Message);
                    
                }
            
            return participarions;
        }
        
    }
}
