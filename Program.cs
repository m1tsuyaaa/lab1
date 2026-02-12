using System;

class Program {
  static void Main() {
    int baseNumber, exponent, powerResult, secondCharIndex, initialValue, minNumberForTransformation;
    secondCharIndex = 1;
    initialValue = 1;
    minNumberForTransformation = 100;

    Console.Write("Task 1: Power calculation\nEnter base number: ");
    baseNumber = Convert.ToInt32(Console.ReadLine());

    Console.Write("Enter exponent: ");
    exponent = Convert.ToInt32(Console.ReadLine());

    if (baseNumber <= 0 || exponent <= 0) {
      Console.WriteLine("\nError: Both numbers must be natural (greater than zero)");
    }
    else {
      powerResult = initialValue;

      for (int counter = 0; counter < exponent; ++counter) {
        powerResult *= baseNumber;
        }

        Console.WriteLine($"\nResult: {baseNumber}^{exponent} = {powerResult}");
    }

    Console.WriteLine("\nTask 2: Number transformation\nEnter number(must be >= 100):");
    int originalNumber = Convert.ToInt32(Console.ReadLine());

    if (originalNumber < minNumberForTransformation) {
      Console.WriteLine("\nError: Input number must be >= 100 and contain more than two digits");
    }
    else {
      string numberString = originalNumber.ToString();
      string resultString = numberString.Remove(secondCharIndex, 1) + numberString[secondCharIndex];
      int transformedNumber = int.Parse(resultString);

      Console.WriteLine($"\nOriginal number: {originalNumber}\nTransformed number: {{transformedNumber}}\"");
    }
  }
}