namespace ExerciseTwo;

public class FileLogger
{
    private string filePath = "/Users/artemponomarenko/logPD22.txt";

    private void OnMessageSent(object sender, MessageEventArgs e)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");
        string line = "[" + time + "]" + e.Message;

        File.AppendAllText(filePath, line + Environment.NewLine);
    }

    public void Listen(MessagePublisher publisher)
    {
        publisher.MessageSent += OnMessageSent;
    }
}