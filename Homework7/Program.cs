/*Task 1
static void findQuantity(int a, int b, int n)
{
  int counter = 0;
  for (int i = 1; i < b; i++)
  {
    if (Math.Pow(i, n) > b) break;
    if (Math.Pow(i, n) >= a && Math.Pow(i, n) <= b)
      counter++;
  }
  Console.WriteLine($"Quantity: {counter}");
}

findQuantity(49, 71, 2);
findQuantity(2, 27, 4);
*/

/*Task 5*/

static void PrintDigits(int n)
{
  if (n < 0)
  {
    Console.Write("negative ");
    PrintDigits(-n);
    return;
  }
  if (n < 10)
  {
    Console.Write(n);
    return;
  }
  PrintDigits(n / 10);
  Console.Write($" - {n % 10}");
}

PrintDigits(12345);
Console.WriteLine();
PrintDigits(-12345);
