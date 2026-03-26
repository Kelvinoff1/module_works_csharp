namespace ExerciseTwo;

public class Program
{
    static void Main(string[] args)
    {
        MessagePublisher publisher = new MessagePublisher();
        FileLogger logger = new FileLogger();
        
        logger.Listen(publisher);

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine("Введіть текст:");
            string input = Console.ReadLine();
            publisher.Send(input);
        }
        
        Console.WriteLine("Логи збережені");
    }
}