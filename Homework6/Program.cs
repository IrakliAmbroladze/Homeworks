/* Task 1
Console.Write("Enter radius: ");

double radius = Convert.ToDouble(Console.ReadLine());

double difference = 2 * Math.Pow(radius, 2);

Console.WriteLine(difference);
*/

/*
 * let radius is 'r'.
 * let side of a large square is 'a' and of a small - 'b'.
 * a = 2r = b*sqrt(2)
 * b=r*sqrt(2)
 * we need 'a^2-b^2' = (a-b)*(a+b) = b^2 = 2*r^2
 * */

/*Task 2
var Jackpot = new int[] { 1, 2, 3, 4 };

while (true)
{
  Console.Write("Enter your numbers with spaces: ");
  var inputs = Console.ReadLine() ?? "";
  List<int>? user_inputs = transform_inputs_into_list(inputs);
  if (user_inputs is null)
  {
    Console.WriteLine("Please provide appropriate inputs\n");
    continue;
  }
  if (got_jackpot(Jackpot, user_inputs))
  {
    Console.WriteLine("Congratulations! You won the Jackpot!\n");
    break;
  }
  else
  {
    Console.WriteLine("Missed. Please try again!\n");
  }
}

static bool got_jackpot(int[] Jackpot, List<int> user_inputs)
{
  if (Jackpot.Length != user_inputs.Count) return false;
  for (int i = 0; i < Jackpot.Length; i++)
  {
    if (Jackpot[i] != user_inputs[i]) return false;
  }
  return true;
}

static List<int>? transform_inputs_into_list(string input)
{
  if (input.Length == 0) return null;
  var inputs_arr = input.Split(" ");
  var user_inputs = new List<int>();
  foreach (string val in inputs_arr)
  {
    if (!int.TryParse(val, out int number)) return null;
    user_inputs.Add(number);
  }
  return user_inputs;
}
*/
/*Task 3
int[]? data = collect_data();
display_result(data);

static int[]? collect_data()
{
  int[] data = new int[3];
  while (true)
  {
    Console.Write("Enter number of wins: ");
    if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
    {
      data[0] = number;
      break;
    }
    else
    {
      Console.WriteLine("input must be non negative integer");
    }
  }
  while (true)
  {
    Console.Write("Enter number of draws: ");
    if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
    {
      data[1] = number;
      break;
    }
    else
    {
      Console.WriteLine("input must be non negative integer");
    }
  }
  while (true)
  {
    Console.Write("Enter number of loses: ");
    if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
    {
      data[2] = number;
      break;
    }
    else
    {
      Console.WriteLine("input must be non negative integer");
    }
  }
  return data;
}

static void display_result(int[]? data)
{
  if (data == null)
  {
    Console.WriteLine("Please provide appropriate data");
    return;
  }
  if (data.Length != 3)
  {
    Console.WriteLine("data must contain just three numbers");
    return;
  }
  var win = data[0];
  var draw = data[1];
  var lost = data[2];
  Console.WriteLine($"Total score for win - {win}, draw - {draw} and loses - {lost} is {win * 3 + draw * 1 + lost * 0}");
}*/
/*Task 4
while (true)
{
  int[]? worked_hours = gather_worked_hours();
  double? salary = calculate_salary(worked_hours);
  if (salary is null)
  {
    warning_message();
    continue;
  }
  Console.WriteLine($"Total salary is: {salary}");
}

static double? calculate_salary(int[]? hours)
{
  if (hours is null) return null;
  double salary = 0;
  for (int i = 0; i < hours.Length; i++)
  {
    salary += get_day_salary(hours[i], i);
  }
  return salary;
}

static int[]? gather_worked_hours()
{
  Console.WriteLine("\nPlease enter worked hour for seven days. input must be space seperated: ");
  string input = Console.ReadLine()?.Trim() ?? "";
  int[] worked_hours = new int[7];
  string[] input_arr = input.Split(" ");
  if (input_arr.Length != 7) return null;
  if (is_all_positive_integer(input_arr))
  {
    for (int i = 0; i < input_arr.Length; i++)
    {
      worked_hours[i] = int.Parse(input_arr[i]);
    }
    return worked_hours;
  }
  else
  {
    return null;
  }
}

static bool is_all_positive_integer(string[] input)
{
  foreach (string value in input)
  {
    if (!int.TryParse(value, out int number) || number < 0) return false;
  }
  return true;
}

static void warning_message()
{
  Console.WriteLine("input must be seven nonnegative integer");
}

static double get_day_salary(int val, int index)
{
  double standard_salary = 10.0;
  double overtime_salary = 5.0;
  double weekends_salary = standard_salary * 2;
  if (index > 4) return val * weekends_salary;
  if (val <= 8) return val * standard_salary;
  return 8 * standard_salary + (val - 8) * (standard_salary + overtime_salary);
}*/

/*Task 5

while (true)
{
  List<double>? distances = gather_distances();
  double? longest = calculate_longest(distances);
  if (longest is null)
  {
    warning_message();
    continue;
  }
  Console.WriteLine($"The longest improvment days is: {longest}");
}

static List<double>? gather_distances()
{
  Console.WriteLine("\nPlease enter all distances seperated: ");
  string input = Console.ReadLine()?.Trim() ?? "";
  List<double> distances = new List<double>();
  string[] input_arr = input.Split(" ");
  if (is_all_nonnegative_double(input_arr))
  {
    for (int i = 0; i < input_arr.Length; i++)
    {
      distances.Add(double.Parse(input_arr[i]));
    }
    return distances;
  }
  else
  {
    return null;
  }
}

static bool is_all_nonnegative_double(string[] input)
{
  foreach (string value in input)
  {
    if (!double.TryParse(value, out double number) || number < 0) return false;
  }
  return true;
}
static void warning_message()
{
  Console.WriteLine("input must be nonnegative double numbers");
}
static double? calculate_longest(List<double>? distances)
{
  if (distances is null) return null;
  double longest = 0;
  List<int>? consecutive_days = get_consecutive_days(distances);
  if (consecutive_days is null) return null;
  longest = consecutive_days.Max();
  return longest;
}

static List<int>? get_consecutive_days(List<double>? distances)
{
  int counter = 0;
  if (distances is null) return null;
  List<int> consecutive_days = new List<int>();
  for (int i = 1; i < distances.Count; i++)
  {
    if (distances[i] > distances[i - 1])
    {
      counter++;
      if (i == distances.Count - 1)
      {
        consecutive_days.Add(counter);
      }
    }
    else
    {
      consecutive_days.Add(counter);
      counter = 0;
    }
  }
  Console.WriteLine($"{String.Join(", ", consecutive_days)}");
  return consecutive_days;
}*/
/*Task 6*/
while (true)
{
  string[] data = new string[4] { "Hello", "World", "Programming", "communication" };
  Console.Write("Please enter the length of words: ");
  if (int.TryParse(Console.ReadLine(), out int input) && input > 0)
  {
    string[] result = data.Where(word => word.Length == input).ToArray();
    if (result.Length == 0)
    {
      Console.WriteLine("No elements found\n"); continue;
    }
    Console.WriteLine($"Words with length {input} are: {string.Join(", ", result)}\n");
  }
  else
  {
    Console.WriteLine("Please enter positive integer\n");
  }
}
