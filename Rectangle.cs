namespace Labb3_Polymorfism
{
    internal class Rectangle : Geometry
    {
        double Length { get; set; }
        double Width { get; set; }

        // Constructor with specified length and width
        public Rectangle(double length, double width)
        {
            if (length > 0 && width > 0)
            {
                Length = length;
                Width = width;
            }
            else
            {
                Length = 1.0;
                Width = 1.0;
            }
        }

        // Basic constructor with default length and width
        public Rectangle()
        {
            Length = 1.0;
            Width = 1.0;
        }

        // Override method to calculate the area of the rectangle
        public override double Area()
        {
            double area = Math.Round(Length * Width, 2);
            Console.WriteLine($"Area of Rectangle: {area}");
            return area;
        }

        // Override method to calculate the circumference of the rectangle
        public override double Circumference()
        {
            double circumference = Math.Round(2 * (Length + Width), 2);
            Console.WriteLine($"Circumference of Rectangle: {circumference}");
            return circumference;
        }
    }
}
