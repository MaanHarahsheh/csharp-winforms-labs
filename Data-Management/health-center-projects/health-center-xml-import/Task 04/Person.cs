using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Task_04
{
    public enum GENDER { Male,Female};
    public enum LEVEL { UnderWeight,Normal,OverWeight,Obesity};
     public class Person:IComparable<Person>
    {
        public override string ToString()
        {
            return $"Name : {fullName}, BMI : {BMI}";
        }
        public int CompareTo(Person other)
        {
            return this.BMI.CompareTo(other.BMI);
        }
        string fullName;
        double weight;
        double height;
        int age;
        GENDER gender;
        private int id;

        public Person() { }
        public Person(string fname, double weight, double height,int age,GENDER g,int i)
        {
            fullName = fname;
            this.weight = weight;
            this.height = height;
                this.age = age;
            gender = g;
            id = i;
        }
      
        public int Id { get => id; set => id = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public double Weight { get => weight; set => weight = value; }
        public double Height { get => height; set => height = value; }
        public int Age { get => age; set => age = value; }
        public GENDER Gender { get => gender; set => gender = value; }
        public double BMI
        {
            get
            {
                return weight / Math.Pow(height, 2);
            }
        }
        public LEVEL BMILevel
        {
            get
            {
                if (BMI < 18.5) return LEVEL.UnderWeight;
                else if (BMI >= 18.5 && BMI < 25) return LEVEL.Normal;
                else if (BMI >= 25 && BMI < 30) return LEVEL.OverWeight;
                else return LEVEL.Obesity;
            }
        }
       

       

    }
}
