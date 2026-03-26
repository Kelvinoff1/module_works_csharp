namespace ExerciseOne;

public class Program
{
    delegate string TextOperation(string line);

    static string ToUpperCase(string line)
    {
        return line.ToUpper();
    }

    static string NumberOfCharacters(string line)
    {
        return $"Кількість символів: {line.Length}";
    }

    static string CountWords(string line)
    {
        string[] words = line.Split(' ');
        int numberOfWords = 0;

        foreach (string word in words)
        {
            if (word != "")
            {
                numberOfWords += 1;
            }
        }

        string result = "Кількість слів: " + numberOfWords;
        return result;
    }

    static void ProcessFile(string inputFile, string outputFile, TextOperation operation)
    {
        string text = File.ReadAllText(inputFile);
        string result = operation(text);
        File.AppendAllText(outputFile, result + Environment.NewLine);
    }
    
    static void Main(string[] args)
    {
        string inputFile = "/Users/artemponomarenko/textPD22.txt";
        string outputFile = "/Users/artemponomarenko/resultPD22.txt";
        
        ProcessFile(inputFile, outputFile, ToUpperCase);
        ProcessFile(inputFile, outputFile, NumberOfCharacters);
        ProcessFile(inputFile, outputFile, CountWords);

        Console.WriteLine("Результат:");
        Console.WriteLine(File.ReadAllText(outputFile));
    }
}