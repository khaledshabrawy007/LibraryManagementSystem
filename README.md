# Library Management System

## Overview

This is a simple, console-based application built with C# and .NET that simulates the core operations of a library. It manages books and DVDs, handles member borrowing and returning, and implements a reservation queue system using a decoupled architecture based on the **Repository Pattern** and **Events**.

### Key Features

* **Item Management**: Separate classes for **Book** and **DVD** inheriting from a **BaseItem**.
* **Borrowing Logic**: Members can borrow and return items, with availability tracked via the **IBorrowable** interface.
* **Data Access**: Uses a generic, in-memory **Repository<T>** for managing **BaseItem**s and **Member**s.
* **Business Logic Layer**: The **LibraryService** handles all transactional logic, such as ensuring an item is available before borrowing and managing the reservation queue.
* **Decoupled Events**: Uses C# events (`OnBorrowed`, `OnReturned`, etc.) to notify the system of major actions.
* **Logging & Notifications**: The **Logger** subscribes to these events to record all actions and notifications, ensuring high visibility into the system's operation.

***

## Project Structure

The project is organized into logical folders to follow modern C# application design principles:
```
LibraryManagementSystem/
├── Models/              # Data structures: BaseItem, Book, DVD, Member
├── Interfaces/          # Contracts: IRepository<T>, IBorrowable
├── Repositories/        # Data access logic: Repository<T>
├── Services/            # Business logic: LibraryService, NotificationService
├── Utils/               # Helper utilities: Logger
└── Program.cs           # Application entry point and demonstration
```

***

## Getting Started

### Prerequisites

* **.NET SDK (8.0 or later)**: The project targets `net8.0`.

### Running the Application

1.  **Navigate to the project root** in your terminal.
2.  **Run the application** using the .NET CLI:

    ```bash
    dotnet run
    ```

The `Program.cs` file will execute a set of predefined scenarios to demonstrate borrowing, returning, and the reservation queue flow, with all actions being outputted to the console by the Logger.

***

## Demonstration Scenarios

The `Main` method in `Program.cs` executes two core scenarios, showcasing the system's functionality:

### Scenario 1: Simple Borrow & Return

* **MemberA** ("Alice Smith") borrows "The Great Gatsby".
* The system logs an **[ACTION]** message.
* **MemberA** returns "The Great Gatsby".
* The system logs a second **[ACTION]** message.

### Scenario 2: Reservation Queue Fulfillment

1.  **MemberA** borrows the only copy of "Inception" ($\text{DVD1}$).
2.  **MemberB** tries to borrow it, fails (since it's unavailable), and places a reservation.
3.  **MemberA** returns "Inception".
4.  The **LibraryService** detects the reservation and uses the **NotificationService** to send an alert to **MemberB**.
5.  The **Logger** outputs a **[NOTIFICATION]** message.
6.  **MemberB** calls `FulfillReservation` to complete the borrowing process.
