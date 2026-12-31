int[] arr = new int[] { 10, 9, 8, 7, 6, 1, 2, 3, 4, 5 };
Console.WriteLine($"Initial array is: {String.Join(", ", arr)}");
for (int i = 0; i < arr.Length; i++)
{
  var temp = arr[i];
  var j = i - 1;
  while (j >= 0 && arr[j] > temp)
  {
    arr[j + 1] = arr[j];
    j--;
  }
  arr[j + 1] = temp;
}

Console.WriteLine($"Sorted array is: {String.Join(", ", arr)}");
