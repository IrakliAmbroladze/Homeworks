// Task 1

// while (true)
// {
//   Console.WriteLine(" - - - - - - - ");
//   Console.WriteLine("For closing an app enter 'exit' ");
//   Console.Write("Your input: ");
//   string command = Console.ReadLine();
//   if (command == "exit")
//   {
//     Console.WriteLine("You have closed an application");
//     break;
//   }
//   else
//   {
//     var number = Convert.ToDecimal(command);
//     Console.WriteLine(number % 5 != 0 ? "No" : "Yes");
//   }
// }
//
// Task 2
// while (true)
// {
//   Console.WriteLine(" - - - - - - - ");
//   Console.WriteLine("For closing an app enter 'exit' ");
//   Console.Write("Your input: ");
//   string command = Console.ReadLine();
//   if (command == "exit")
//   {
//     Console.WriteLine("You have closed an application");
//     break;
//   }
//   else
//   {
//     Console.Write("X: ");
//     var x = Convert.ToDecimal(Console.ReadLine());
//     Console.Write("Y: ");
//     var y = Convert.ToDecimal(Console.ReadLine());
//     Console.WriteLine($"X + Y = {x + y}");
//     Console.WriteLine((x > y) ? $"X - Y = {x - y}" : $"Y - X = {y - x}");
//     Console.WriteLine($"X * Y = {x * y}");
//     Console.WriteLine((x == 0 || y == 0) ? "Not Allowed To Divide By Zero" : (x > y) ? $"X / Y = {x / y}" : $"Y / X = {y / x}");
//   }
// }
//
// Task 3
// while (true)
// {
//   Console.WriteLine(" - - - - - - - ");
//   Console.WriteLine("For closing an app enter 'exit' ");
//   Console.Write("Your input: ");
//   string command = Console.ReadLine();
//   if (command == "exit")
//   {
//     Console.WriteLine("You have closed an application");
//     break;
//   }
//   else
//   {
//     Console.Write("X: ");
//     var x = Convert.ToDecimal(Console.ReadLine());
//     Console.Write("Y: ");
//     var y = Convert.ToDecimal(Console.ReadLine());
//     var temp = x;
//     x = y;
//     y = temp;
//     Console.WriteLine($"X: {x}, Y: {y}");
//   }
// }
//
// Task 4
// while (true)
// {
//   Console.WriteLine(" - - - - - - - ");
//   Console.WriteLine("For closing an app enter 'exit' ");
//   Console.Write("command: ");
//   string command = Console.ReadLine();
//   if (command == "exit")
//   {
//     Console.WriteLine("You have closed an application");
//     break;
//   }
//   else
//   {
//     Console.Write("Enter integer: ");
//     var x = Convert.ToDecimal(Console.ReadLine());
//     for (int i = 1; i <= 9; i++)
//     {
//       Console.WriteLine($"{x} * {i} = {x * i}");
//     }
//   }
// }
//
// Task 5
while (true)
{
  Console.WriteLine(" - - - - - - - ");
  Console.WriteLine("For closing an app enter 'exit' ");
  Console.Write("command: ");
  string command = Console.ReadLine();
  if (command == "exit")
  {
    Console.WriteLine("You have closed an application");
    break;
  }
  else
  {
    Console.Write("Enter integer: ");
    var n = Convert.ToDecimal(Console.ReadLine());
    for (int i = 2; i < n; i += 2)
    {
      Console.WriteLine($"{i} * {i} = {i * i}");
    }
  }
}

