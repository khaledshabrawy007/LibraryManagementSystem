using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Book:BaseItem,IBorrowable
    {
        public string Author { get; protected set; }
        public int Pages { get; protected set; }
        public Book(int id, string title, string genre,string author, int pages):base(id, title, genre) 
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author cannot be empty.");
            if (pages <= 0)
                throw new ArgumentException("Pages must be greater than zero.");
            Author = author;
            Pages = pages;
        }
        public override string ToString()
        {
            return $"{base.ToString()} Author::{Author}::Pages::{Pages}";
        }

        public void MarkAsBorrowed()
        {
            IsAvailable = false;
        }
        public void MarkAsReturned()
        {
            IsAvailable = true;
        }
    }
}

