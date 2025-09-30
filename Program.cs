using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Utils;
using System;

namespace LibraryManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //  1. Setup Dependencies 

            // Repositories 
            IRepository<BaseItem> itemRepo = new Repository<BaseItem>();
            IRepository<Member> memberRepo = new Repository<Member>();

            // Services (Utilities & Notifications)
            NotificationService notificationService = new NotificationService();
            Logger logger = new Logger();

            // Core Business Logic 
            LibraryService libraryService = new LibraryService(memberRepo, itemRepo, notificationService);

            //  2. Subscribe Logger to Events ---
            logger.SubscribeToNotifications(notificationService);
            logger.SubscribeToLibraryEvents(libraryService);

            Console.WriteLine("--- Library Management System Initialized ---");
            Console.WriteLine();

            //  3. Seed Initial Data ---

            // Add Items
            var book1 = new Book(101, "The Great Gatsby", "Fiction", "F. Scott Fitzgerald", 180);
            var dvd1 = new DVD(201, "Inception", "Sci-Fi", "Christopher Nolan", 2, 28);
            var book2 = new Book(102, "Cosmos", "Science", "Carl Sagan", 365);

            itemRepo.Add(book1);
            itemRepo.Add(dvd1);
            itemRepo.Add(book2);

            // Add Members
            var memberA = new Member(1, "Alice Smith", "alice@example.com");
            var memberB = new Member(2, "Bob Johnson", "bob@example.com");

            memberRepo.Add(memberA);
            memberRepo.Add(memberB);

            Console.WriteLine("Initial Data Seeded:");
            Console.WriteLine(new string('-', 40));

            //  4. Demonstrate Use Cases ---

            // Case 1: Simple Borrow/Return
            try
            {
                Console.WriteLine("\n[Scenario 1: Simple Borrow & Return]");
                libraryService.BorrowItem(memberA.Id, book1.Id); // Alice borrows Gatsby

                libraryService.ReturnItem(memberA.Id, book1.Id); // Alice returns Gatsby
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR: {ex.Message}");
            }

            // Case 2: Reservation Queue
            try
            {
                Console.WriteLine("\n[Scenario 2: Reservation Queue]");

                // 1. Member A borrows the only copy of DVD (making it unavailable)
                libraryService.BorrowItem(memberA.Id, dvd1.Id);

                // 2. Member B tries to borrow it (will fail/throw) but places a reservation
                try
                {
                    libraryService.BorrowItem(memberB.Id, dvd1.Id);
                }
                catch (InvalidOperationException)
                {
                    // Item is unavailable, so Bob reserves it.
                    libraryService.ReserveItem(memberB.Id, dvd1.Id);
                }

                // 3. Member A returns the DVD
                libraryService.ReturnItem(memberA.Id, dvd1.Id);
               

                // 4. Member B fulfills the reservation and borrows the item
                libraryService.FulfillReservation(memberB.Id, dvd1.Id);
             
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR: {ex.Message}");
            }

            Console.WriteLine(new string('-', 40));

            // --- 5. Display Final Status (Optional) ---
            Console.WriteLine("\n--- FINAL STATUS ---");
            Console.WriteLine($"Member A Borrowed Items: {memberRepo.GetById(memberA.Id)?.BorrowedItems.Count}");
            Console.WriteLine($"Member B Borrowed Items: {memberRepo.GetById(memberB.Id)?.BorrowedItems.Count}");
            Console.WriteLine($"Book 1 Available: {itemRepo.GetById(book1.Id)?.IsAvailable}");
            Console.WriteLine($"DVD 1 Available: {itemRepo.GetById(dvd1.Id)?.IsAvailable}");
        }
    }
}