using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp10
{
    public class MyText
    {
        string text;

        public MyText(string text)
        {
            this.text = text;
        }
        public int numOfLines
        {
            get
            {
                string[] r = text.Split(new char[] { '\n','\r',},StringSplitOptions.RemoveEmptyEntries);
                return r.Length;
            }
        }
        public int numberofLetters
        {
            get
            {
                int count = 0;
                for(int i=0;i<text.Length;i++)
                {
                    if(Char.IsLetter(text[i]))
                        {
                        count++;
                    }

                }
                return count;

            }
        }
        public int numberofUpperLetters
        {
            get
            {
                int count = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (Char.IsUpper(text[i]))
                    {
                        count++;
                    }

                }
                return count;

            }
        }
        public int numberofIntegers
        {
            get
            {
                int num = 0,count2=0;
             string[] d= text.Split(new char[] { ',',' ',';', '/','\n', '\r',':' }, StringSplitOptions.RemoveEmptyEntries);
               foreach(string f in d)
                {
                if(int.TryParse(f,out num)==true)
                    {
                        count2++;
                    }
                }
                return count2;

            }
        }
        public int numberofDoubles
        {
            get
            {
                int num = 0;
                double num2 = 0;
                int count = 0, count2 = 0;
                string[] d = text.Split(new char[] { ',',' ', ';', '/', '\n', '\r', ':' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string f in d)
                {
                    if (int.TryParse(f, out num) == true)
                    {
                        count++;
                    }
                    else if (double.TryParse(f, out num2) == true)
                    {
                        count2++;
                    }
                }
                return count2;

            }
        }
        public string Text { get => text; set => text = value; }
    }
}
