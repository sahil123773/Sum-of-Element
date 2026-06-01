int[] numbers = [ 1, 2, 3, 4, 5, 6];
int sum = 0;
for (int i = 0; i < numbers.Length; i++)
{
    
    sum += numbers[i];
}
Console.WriteLine("Sum: " + sum);