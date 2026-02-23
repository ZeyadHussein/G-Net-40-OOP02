using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_OOP_2
{
    public class Ticket
    {
        #region Fields
        private string movieName;
        private double price;
        private static int ticketCounter = 0;
        #endregion

        #region Constructor
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

            ticketCounter++;
            TicketId = ticketCounter;
        }
        #endregion

        #region Properties

        public int TicketId { get; private set; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return price * 1.14; }
        }

        #endregion

        #region Static Methods
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
        #endregion
    }
}
