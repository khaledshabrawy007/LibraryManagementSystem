using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public abstract class BaseItem:IEquatable<BaseItem>
    {

        public int Id { get; private set; }
        public string Title { get; protected set; }
        public bool IsAvailable { get;  protected set; }
        public string Genre { get; protected set; }
        public DateTime DateAdded { get; protected set; }
        public BaseItem(int id, string title, string genre)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");
            if (string.IsNullOrWhiteSpace(genre))
                throw new ArgumentException("Genre cannot be empty.");

            Id = id;
            Title = title;
            Genre = genre;
            IsAvailable = true;
            DateAdded = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Id}] {Title} ({Genre}) - {(IsAvailable ? "Available" : "Borrowed")}";
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
        public bool Equals(BaseItem? other)
        {
            if (other is null)
            {
                return false;
            }
            return this.Id.Equals(other.Id);
        }
    }
}
