using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp2
{
    internal class HealthCenter
    {

        string name;
        List<Person> persons;

        public HealthCenter() { }
        public HealthCenter(string name)
        {
            this.name = name;
            persons = new List<Person>();
        }

        public string Name { get => name; set => name = value; }
        public List<Person> Persons { get => persons; set => persons = value; }

        public List <Person> GetPersons() { return persons; }
        public void AddPerson(Person p) { persons.Add(p); }
    }
}
