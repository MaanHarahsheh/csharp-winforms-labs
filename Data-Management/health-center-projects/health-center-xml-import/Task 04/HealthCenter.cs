using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_04
{
    public class HealthCenter
    {
     
        

        string name;
        List<Person> persons = new List<Person>();

        public string Name { get => name; set => name = value; }
        public List<Person> Persons { get => persons; set => persons = value; }
        public HealthCenter() { }
        public HealthCenter(string name)
        {
            this.name = name;
            persons = new List<Person>();

        }
        public List<Person>GetPersons()
        {
            return persons;
        }
        public void AddPerson(Person person)
        {
            persons.Add(person);
        }
     
       
    }
}
