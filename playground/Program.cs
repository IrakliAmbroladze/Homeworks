int[] arr = new int[] { 10, 9, 8, 7, 6, 1, 2, 3, 4, 5 };
Console.WriteLine($"Initial array is: {String.Join(", ", arr)}");
for (int i = 0; i < arr.Length; i++)
{
  for (int j = 0; j < arr.Length - 1; j++)
  {
    if (arr[j] > arr[j + 1])
    {
      var temp = arr[j + 1];
      arr[j + 1] = arr[j];
      arr[j] = temp;
    }
  }
}

Console.WriteLine($"Sorted array is: {String.Join(", ", arr)}");
