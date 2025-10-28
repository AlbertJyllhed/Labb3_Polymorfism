namespace Labb3_Polymorfism
{
    internal class Square : Geometry
    {
        double SideLength { get; set; }

        // Constructor with specified side length
        public Square(double sideLength)
        {
            if (sideLength > 0)
            {
                SideLength = sideLength;
            }
            else
            {
                SideLength = 1.0;
            }
        }

        // Basic constructor with default side length
        public Square()
        {
            SideLength = 1.0;
        }

        // Override method to calculate the area of the square
        public override double Area()
        {
            double area = Math.Round(SideLength * SideLength, 2);
            Console.WriteLine($"Area of Square: {area}");
            return area;
        }

        // Override method to calculate the circumference of the square
        public override double Circumference()
        {
            double circumference = Math.Round(4 * SideLength, 2);
            Console.WriteLine($"Circumference of Square: {circumference}");
            return circumference;
        }
    }
}
