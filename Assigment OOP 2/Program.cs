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


            #endregion

        }
    }
}
