using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp2
{
    public enum GENDER{ Male,Female }
    public enum LEVEL
    {
        UnderWeight,
        Normal,
        OverWeight,
        Obesity
    }
    internal class Person : IComparable<Person>
    {
        string fullName;
        double weight;
        double height;
        int age;
        GENDER gender;
        private int id;
        

        public Person() { }
        public Person(string fullName, double weight, double height, GENDER g, int age, int i)
        {

            this.fullName = fullName;
            this.weight = weight;
            this.height = height;
            this.age = age;
            this.gender = g;
            this.id = i;
        }

        public string FullName { get => fullName; set => fullName = value; }
        public double Weight { get => weight; set => weight = value; }
        public double Height { get => height; set => height = value; }
        public int Age { get => age; set => age = value; }
        public GENDER Gender { get => gender; set => gender = value; }
        public int Id { get => id; set => id = value; }

        public double BMI
        {
            get => weight / (height * height);
        }

        public LEVEL BMILevel
        {
            get
            {
                if (BMI < 18.5)
                    return LEVEL.UnderWeight;
                else if (BMI >= 18.5 && BMI < 25)
                    return LEVEL.Normal;
                else if (BMI >= 25 && BMI < 30)
                    return LEVEL.OverWeight;
                else
                    return LEVEL.Obesity;
            }
        }

        public int CompareTo(Person? other)
        {
            return this.BMI.CompareTo(other.BMI);
        }
        public override string ToString()
        {
            return $" Name: {fullName}, BMI: {BMI}";
        }
    }
}
