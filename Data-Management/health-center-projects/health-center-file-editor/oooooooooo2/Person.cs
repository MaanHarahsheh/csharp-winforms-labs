using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oooooooooo2
{
    public enum GENDER {Male,Female };
    public enum LEVEL { UnderWeight,Normal, OverWeight };
    internal class Person:IComparable<Person>
    {
        string name;
        double weight;
        int age;
        double height;
        GENDER gender;
        

        public string Name { get => name; set => name = value; }
        public double Weight { get => weight; set => weight = value; }
        public int Age { get => age; set => age = value; }
        public double Height { get => height; set => height = value; }
        public GENDER Gender { get => gender; set => gender = value; }

        public double BMI {
            get 
            {
                return weight / Math.Pow(height, 2);
            } 
        }
        public LEVEL BMIlevel{
            get 
            {
                if (BMI<18.5)
                    return LEVEL.UnderWeight;
                else if (BMI>18.5 && BMI<25.9)
                    return LEVEL.Normal;
                else return LEVEL.OverWeight;


            }
        }

        public int CompareTo(Person other)
        {
            return this.BMI.CompareTo(other.BMI);
        }

        public override string ToString()
        {
            return $"Name: {name} \r\n" + $"BMI : {BMI} {BMIlevel} Level \r\n";
        }

    }
}
