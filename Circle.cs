namespace Labb3_Polymorfism
{
    internal class Circle : Geometry
    {
        double Radius { get; set; }

        // Constructor with specified radius
        public Circle(double radius)
        {
            if (radius > 0)
            {
                Radius = radius;
            }
            else
            {
                Radius = 1.0;
            }
        }

        // Basic constructor with default radius
        public Circle()
        {
            Radius = 1.0;
        }

        // Override method to calculate the area of the circle
        public override double Area()
        {
            double area = Math.Round(Math.PI * Radius * Radius, 2);
            Console.WriteLine($"Area of Circle: {area}");
            return area;
        }

        // Override method to calculate the circumference of the circle
        public override double Circumference()
        {
            double circumference = Math.Round(2 * Math.PI * Radius, 2);
            Console.WriteLine($"Circumference of Circle: {circumference}");
            return circumference;
        }
    }
}
