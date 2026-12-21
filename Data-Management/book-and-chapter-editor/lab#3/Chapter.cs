using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_3
{
   

    internal class Chapter:IComparable<Chapter>
    { 
        private String title;
        private int chapterNumber;
        private int numberOfPages;
        private double readingTimePerPage;
        public double getChapterReadingTime
        {
            get {
                return numberOfPages * readingTimePerPage;
            }
        }

        public Chapter(string title, int chapterNumber, int numberOfPages, double readinTimePerPage)
        {
            this.title = title;
            this.chapterNumber = chapterNumber;
            this.numberOfPages = numberOfPages;
            this.readingTimePerPage = readinTimePerPage;

        }

        public string Title { get => title; set => title = value; }
        public int ChapterNumber { get => chapterNumber; set => chapterNumber = value; }
        public int NumberOfPages { get => numberOfPages; set => numberOfPages = value; }
        public double ReadingTimePerPage { get => readingTimePerPage; set => readingTimePerPage = value; }

        public override String ToString() {
            return title + "\t" + chapterNumber + "\t" + numberOfPages + "\t" + readingTimePerPage;
        }
       
        public int CompareTo(Chapter ch)
        {
            return this.numberOfPages.CompareTo(ch.numberOfPages);
        }
    }
}
