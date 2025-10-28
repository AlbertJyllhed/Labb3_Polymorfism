namespace Labb3_Polymorfism
{
    internal abstract class Geometry
    {
        // Abstract method to calculate area, serves as a base for child classes
        // Each child class must implement this method
        public abstract double Area();

        // Abstract method to calculate circumference, serves as a base for child classes
        // Each child class must implement this method
        public abstract double Circumference();
    }
}
