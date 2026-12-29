/*Task 1*/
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
