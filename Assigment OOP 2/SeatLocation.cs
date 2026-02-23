using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_OOP_2
{
    public struct SeatLocation
    {
        public int Row { get; set; }
        public int SeatNumber { get; set; }

        public SeatLocation(int row, int seatNumber)
        {
            Row = row;
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"Row: {Row}, Seat: {SeatNumber}";
        }
    }
}
