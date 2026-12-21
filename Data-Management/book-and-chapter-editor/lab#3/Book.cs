using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace lab_3
{
    internal class Book:IComparable<Book>
    {
        private string bookTitle;
        private List<Chapter> chapters = new List<Chapter>();
        public int getTotlaPages { get {
                var a = from ch in chapters select ch.NumberOfPages;
                return a.Sum() ;
            }
        }
        public double getBookReadinTime { get {
            var a = from ch in chapters select ch.getChapterReadingTime;
                return a.Sum() ;
            } }
        public Chapter getLongesChapter { get {
                chapters.Sort();
                return chapters.Last();
                                                              } }

        public Book(string bookTitle) {
            this.bookTitle = bookTitle;
        }

        public void addNewChapter(Chapter ch) {
            chapters.Add(ch);
        }

        public override string ToString()
        {
            return bookTitle;
        }

        public int CompareTo(Book book) {
            return this.getTotlaPages.CompareTo(book.getTotlaPages);
        
        }
       

        public string BookTitle { get => bookTitle; set => bookTitle = value; }
        internal List<Chapter> Chapters { get => chapters; set => chapters = value; }
    }
}
