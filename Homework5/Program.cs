/* Task1
Console.Write("Enter array length: ");
var isValidInput = int.TryParse(Console.ReadLine(), out int arrLength);

if (isValidInput && arrLength > 0)
{
 int[] numbers = new int[arrLength];

 for (int i = 0; i < numbers.Length; i++)
   numbers[i] = i + 1;

 int[] evenNumbers = new int[arrLength];
 int[] oddNumbers = new int[arrLength];
 int evenCount = 0; int oddCount = 0;

 foreach (int number in numbers)
 {
   if (number % 2 == 0)
     evenNumbers[evenCount++] = number;
   else
     oddNumbers[oddCount++] = number;
 }

 Console.Write("Array even: ");
 for (int i = 0; i < evenCount; i++)
   Console.Write($"{evenNumbers[i]} ");

 Console.Write("\nArray odd: ");
 for (int i = 0; i < oddCount; i++)
   Console.Write($"{oddNumbers[i]} ");
}
else
{
 Console.WriteLine("Please enter a valid positive integer.");
}
*/

// Task 2
while (true)
{
  Console.WriteLine("Contact App");
}
