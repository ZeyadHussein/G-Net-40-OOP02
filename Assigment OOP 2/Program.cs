namespace Assigment_OOP_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1
            #region Question 1: Consider the following class:



            /*
            Q1:
            a) Identify at least two problems with this design from an encapsulation perspective.
            b) Describe how you would fix this class to follow proper encapsulation principles.
            c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
            */

            // a)
            // 1- Fields are public which breaks encapsulation.
            // 2- No validation when setting values.

            // b)Make fields private.Use public properties with validation inside set.

            // c) Public fields allow direct modification from outside the class.This can lead to invalid data and makes the class harder to maintain.
            #endregion

            #region Question 2
            /*
            Q2:
            What is the difference between a field and a property in C#?
            Can a property contain logic?
            Give an example of a read-only property that returns a calculated value.
            */

            // Field:
            // A variable declared inside a class.

            // Property:
            // A member that provides controlled access to a field.

            // Yes, a property can contain logic in get and set.

            // Example of read-only calculated property:
            // The following class must be declared outside of Main method.
            //the code example is in Rectangle.cs file in the same project.
            #endregion
            #region Question 3
            /*
            Q3:
            a) What is this[int index] called?
            b) What happens if register[10] = "Ali"?
            c) Can a class have more than one indexer?
            */

            // a) It is called an Indexer.It allows object access like an array.

            // b) If index 10 is out of range, it throws IndexOutOfRangeException. Make it safer by checking bounds inside get and set.

            // c) Yes.Example: one indexer by int index, another by string key.

            #endregion
            #region Question 4: Consider the following code and answer the questions below

            /*
            Q4:
            a) What does static mean on TotalOrders?
            b) Can a static method access Item field directly?
            */

            // a) static means the field belongs to the class, not to objects. It is shared between all instances.

            // b) No.Because static methods cannot access instance (non-static) members directly.
            #endregion
            #endregion
            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            /*
             Practical (Extending the Movie Ticket Booking System)

             
             */


            //Console.WriteLine("=========== Ticket Booking ===========\n");

            //Cinema cinema = new Cinema();

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter data for Ticket {i + 1}:");

            //    Console.Write("Movie Name: ");
            //    string name = Console.ReadLine();

            //    Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
            //    TicketType type = (TicketType)int.Parse(Console.ReadLine());

            //    Console.Write("Seat Row (A-Z): ");
            //    string rowInput = Console.ReadLine();

            //    Console.Write("Seat Number: ");
            //    int seatNum = int.Parse(Console.ReadLine());

            //    Console.Write("Price: ");
            //    double price = double.Parse(Console.ReadLine());
            //    int row = char.ToUpper(rowInput[0]) - 'A' + 1;

            //    SeatLocation seat = new SeatLocation(row, seatNum);
            //    Ticket ticket = new Ticket(name, type, seat, price);

            //    cinema.AddTicket(ticket);

            //    Console.WriteLine();
            //}

            //Console.WriteLine("=========== All Tickets ===========\n");

            //for (int i = 0; i < 3; i++)
            //{
            //    var t = cinema[i];

            //    if (t != null)
            //    {
            //        Console.WriteLine(
            //            $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | " +
            //            $"Seat: {((char)(t.Seat.Row + 64))}-{t.Seat.SeatNumber} | " +
            //            $"Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP");
            //    }
            //}

            //Console.WriteLine("\n=========== Search by Movie ===========");

            //Console.Write("\nEnter movie name to search: ");
            //string search = Console.ReadLine();

            //var found = cinema.GetMovieByName(search);

            //if (found != null)
            //{
            //    Console.WriteLine(
            //        $"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | " +
            //        $"Seat: {((char)(found.Seat.Row + 64))}-{found.Seat.SeatNumber} | " +
            //        $"Price: {found.Price} EGP");
            //}
            //else
            //{
            //    Console.WriteLine("Movie not found.");
            //}

            //Console.WriteLine("\n=========== Statistics ===========");
            //Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            //Console.WriteLine("\nBooking Reference 1: " + BookingHelper.GenerateBookingReference());
            //Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

            //double discount = BookingHelper.CalcGroupDiscount(5, 80);
            //Console.WriteLine($"\nGroup Discount (5 tickets × 80 EGP): {discount} EGP (10% off applied)");

            #endregion
        }
    }
}
