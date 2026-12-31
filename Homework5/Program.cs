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

/* Task 2
Dictionary<string, string> contacts = new Dictionary<string, string>();
while (true)
{
  Console.WriteLine("-- Contact App --");
  Console.WriteLine("1. Add contact");
  Console.WriteLine("2. Delete contact");
  Console.WriteLine("3. Update contact");
  Console.WriteLine("4. Show contacts");
  Console.WriteLine("5. Exit");
  Console.Write("Choose option: ");
  string? choice = Console.ReadLine();
  switch (choice)
  {
    case "1":
      Console.Write("Enter name: ");
      string name = Console.ReadLine() ?? "";
      if (contacts.ContainsKey(name))
      {
        Console.WriteLine("Contact already exists ");
        break;
      }
      Console.Write("Enter phone: ");
      string value = Console.ReadLine() ?? "";
      contacts.Add(name, value);
      if (contacts.TryGetValue(name, out string? new_value))
      {
        Console.WriteLine($"Added contact: name - {name}; phone - {new_value}");
      }
      break;
    case "2":
      Console.Write("Enter name to delete: ");
      string name_to_delete = Console.ReadLine() ?? "";
      if (string.IsNullOrWhiteSpace(name_to_delete))
      {
        Console.WriteLine("Input must not be empty.");
        break;
      }
      if (!contacts.ContainsKey(name_to_delete))
        Console.WriteLine($"In contacts '{name_to_delete}' does not exist");

      if (contacts.Remove(name_to_delete, out string? deleted_value))
        Console.WriteLine($"Deleted name - {name_to_delete}, phone- {deleted_value}");
      break;
    case "3":
      Console.Write("Enter name to update: ");
      string name_to_update = Console.ReadLine() ?? "";
      if (string.IsNullOrWhiteSpace(name_to_update))
      {
        Console.WriteLine("Input must not be empty.");
        break;
      }
      if (!contacts.ContainsKey(name_to_update))
      {
        Console.WriteLine($"In contacts '{name_to_update}' does not exist");
        break;
      }
      Console.WriteLine($"Enter new phone number for {name_to_update}");
      string newValue = Console.ReadLine() ?? "";
      contacts.Remove(name_to_update);
      contacts.Add(name_to_update, newValue);
      Console.WriteLine($"Updated name - {name_to_update}; phone - {contacts[name_to_update]}");
      break;
    case "4":
      Console.WriteLine("-- contacts --");
      foreach (var contact in contacts)
      {
        Console.WriteLine($"name - {contact.Key}; phone - {contact.Value}");
      }
      Console.WriteLine("-------");
      break;
    case "5":
      Console.WriteLine("Exit program");
      return;
  }
}*/

/* Task 3
while (true)
{
  Console.Write("Enter array length: ");
  if (int.TryParse(Console.ReadLine(), out int arrLength) && arrLength > 0)
  {
    int[] arr = new int[arrLength];
    for (int i = 0; i < arrLength; i++)
    {
      Console.Write($"Enter number {i + 1} out of {arrLength}: ");
      while (!int.TryParse(Console.ReadLine(), out arr[i]))
        Console.Write("Invalid input. Enter a number: ");
    }
    var groups = arr.GroupBy(x => x);
    foreach (var group in groups)
    {
      int count = group.Count();
      int sum = group.Key * count;
      Console.WriteLine(
          $"{group.Key} appears {count} times sum {sum}"
      );
    }
  }
}*/
/*Task 4*/
var results = new int[] { 1, 5, 3, 2, 9, 6, 7, 8, 4, 10 };
Console.Write("Enter number of last scores: ");
var input = Console.ReadLine();
if (int.TryParse(input, out int lastScores))
{
  var result = results.OrderBy(x => x).TakeLast(lastScores);
  Console.WriteLine(String.Join(", ", result));
}


















