Console.Write("Enter radius: ");

double radius = Convert.ToDouble(Console.ReadLine());

double difference = 2 * Math.Pow(radius, 2);

Console.WriteLine(difference);

/*
 * let radius is 'r'.
 * let side of a large square is 'a' and of a small - 'b'.
 * a = 2r = b*sqrt(2)
 * b=r*sqrt(2)
 * we need 'a^2-b^2' = (a-b)*(a+b) = b^2 = 2*r^2
 * */
