using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class DVD : BaseItem,IBorrowable
    {
        public string Director { get; protected set; }
        public TimeSpan Duration { get; protected set; } 

        public DVD(int id, string title, string genre, string director, int hours, int minutes)
            : base(id, title, genre)
        {
            if (string.IsNullOrWhiteSpace(director))
                throw new ArgumentException("Director cannot be empty.");

            if (hours < 0 || minutes < 0 || minutes >= 60)
                throw new ArgumentException("Invalid duration. Hours must be >= 0 and minutes between 0-59.");

            Director = director;
            Duration = new TimeSpan(hours, minutes, 0);
        }

        public override string ToString()
        {
            return $"{base.ToString()} Director::{Director}::Duration::{Duration.Hours}h {Duration.Minutes}m";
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

