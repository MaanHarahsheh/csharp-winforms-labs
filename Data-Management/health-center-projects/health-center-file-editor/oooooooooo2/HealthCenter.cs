using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oooooooooo2
{
    internal class HealthCenter
    {
        string name;
        List<Person> Persons;

        public string Name { get => name; set => name = value; }

        public HealthCenter(string name) {
            this.Name = name;
            Persons = new List<Person>();
        }
        public void AddNewPerson(Person p) {
            Persons.Add(p);
        }
        public List<Person> GetPersons() {
            return Persons;
        }

    }
}
