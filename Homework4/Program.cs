
while (true)
{
  Console.WriteLine(" - - - - - - - ");
  Console.WriteLine("For closing an app enter 'exit' ");
  Console.Write("Your input: ");
  string command = Console.ReadLine();
  if (command == "exit")
  {
    Console.WriteLine("You have closed an application");
    break;
  }
  else
  {
    var number = Convert.ToDecimal(command);
    Console.WriteLine(number % 5 != 0 ? "No" : "Yes");
  }
}
