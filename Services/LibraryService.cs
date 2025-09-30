using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Services
{
    public class LibraryService
    {
        private readonly IRepository<Member> _memberRepo;
        private readonly IRepository<BaseItem> _itemRepo;
        private readonly Dictionary<BaseItem, Queue<Member>> _reservationQueue;
        private readonly NotificationService _notificationService;// to notify the members

        // Events
        //general system events that can be subscribed to by any part of your program.
        public event Action<string>? OnBorrowed;
        public event Action<string>? OnReturned;
        public event Action<string>? OnReserved;
        public event Action<string>? OnFulfilled;

        public LibraryService(
            IRepository<Member> memberRepo,
            IRepository<BaseItem> itemRepo,
            NotificationService notificationService)
        {
            _memberRepo = memberRepo;
            _itemRepo = itemRepo;
            _reservationQueue = new Dictionary<BaseItem, Queue<Member>>();
            _notificationService = notificationService;
        }

        public void BorrowItem(int memberId, int itemId)
        {
            var member = _memberRepo.GetById(memberId);
            var item = _itemRepo.GetById(itemId);

            if (member == null ||  item == null)
                throw new InvalidOperationException("Member or Item not found.");

            if(item is IBorrowable borrowableitem)
            {
                member.BorrowItem(borrowableitem);
                OnBorrowed?.Invoke($"{member.Name} borrowed {item.Title}");
            }
            else
            {
                throw new InvalidOperationException($"Item '{item.Title}' cannot be borrowed because it is not borrowable.");
            }
                
        }

        public void ReturnItem(int memberId, int itemId)
        {
            var member = _memberRepo.GetById(memberId);
            var item = _itemRepo.GetById(itemId);

            if (member == null ||  item == null)
                throw new InvalidOperationException("Member or Item not found.");

            if (item is IBorrowable borrowableItem)
            {
                member.ReturnItem(borrowableItem);
                OnReturned?.Invoke($"{member.Name} returned {item.Title}");
            }
            else
            {
                throw new InvalidOperationException($"Item '{item.Title}' cannot be returned because it is not borrowable.");
            }

            if (_reservationQueue.ContainsKey(item) && _reservationQueue[item].Count > 0)
            {
                var nextMember = _reservationQueue[item].Peek();
                _notificationService.Notify($"{nextMember.Name}, the item '{item.Title}' you reserved is now available!");
            }
        }

        public void ReserveItem(int memberId, int itemId)
        {
            var member = _memberRepo.GetById(memberId);
            var item = _itemRepo.GetById(itemId);

            if (member == null ||  item == null)
                throw new InvalidOperationException("Member or Item not found.");

            if (item.IsAvailable)
                throw new InvalidOperationException("The item is available, no need to reserve it.");

            if (!_reservationQueue.ContainsKey(item))
                _reservationQueue[item] = new Queue<Member>();

            if (_reservationQueue[item].Contains(member))
                throw new InvalidOperationException("You already reserved this item.");

            _reservationQueue[item].Enqueue(member);
            member.AddReservation(item);

            OnReserved?.Invoke($"{member.Name} reserved {item.Title}");
        }

        public void FulfillReservation(int memberId, int itemId)
        {
            var member = _memberRepo.GetById(memberId);
            var item = _itemRepo.GetById(itemId);

            if (member == null ||  item == null)
                throw new InvalidOperationException("Member or Item not found.");

            if (_reservationQueue.ContainsKey(item) && _reservationQueue[item].Peek() == member)
            {
                _reservationQueue[item].Dequeue();
                member.RemoveReservation(item);
                BorrowItem(memberId, itemId);
                OnFulfilled?.Invoke($"{member.Name} fulfilled reservation for {item.Title}");
            }
            else
            {
                throw new InvalidOperationException("You are not first in line for this reservation.");
            }
        }
    }
}