using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Member
    {

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime JoinDate { get; private set; }
        public HashSet<BaseItem> BorrowedItems { get; private set; }
        
        // Reservation tracking (order + fast lookup)
        public Queue<BaseItem> ReservedItems { get; private set; }
        private HashSet<BaseItem> ReservedLookup { get; set; }
        public Member(int id, string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            Id = id;
            Name = name;
            Email = email;
            JoinDate = DateTime.Now;
            BorrowedItems = new HashSet<BaseItem>();
            ReservedItems = new Queue<BaseItem>();
            ReservedLookup = new HashSet<BaseItem>();
        }
        public void BorrowItem(IBorrowable item)// Borrow logic = member-specific
        { 
            if(item is BaseItem baseitem )
            {
                if(baseitem.IsAvailable)
                {
                    if (BorrowedItems.Add(baseitem))
                    {
                        item.MarkAsBorrowed();
                    }
                    else
                    {
                        throw new InvalidOperationException("Cannot borrow this item you already borrowed it.");
                    }
                }
                else
                    throw new InvalidOperationException("The item is unavailable.");
            }
            else
                throw new ArgumentException("Item must be a BaseItem to be borrowed.");
        }

        public void ReturnItem(IBorrowable item)// Return logic = member-specific
        { 
            if(item is BaseItem baseitem)
            {
                if (BorrowedItems.Remove(baseitem))
                {
                    item.MarkAsReturned();
                }
                else
                    throw new InvalidOperationException("The item is not borrowed, so can't be returned.");
            }
            else
                throw new ArgumentException("Item must be a BaseItem to be borrowed.");

        }

       
        public void AddReservation(BaseItem item)
        {
            if (ReservedLookup.Add(item)) // only add if not already reserved
                ReservedItems.Enqueue(item);
        }

        // Called by LibraryService when reservation is fulfilled or cancelled
        public void RemoveReservation(BaseItem item)
        {
            if (ReservedLookup.Remove(item))
                //rebuilds the new queue in the same order 
                ReservedItems = new Queue<BaseItem>(ReservedItems.Where(i => i != item));
        }

        public override string ToString()
        {
            return $"Member ID::{Id}::Name::{Name}::Email::{Email}";
        }
    }
}
