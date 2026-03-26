namespace ExerciseTwo;

public class MessagePublisher
{
    public event EventHandler<MessageEventArgs> MessageSent;

    public void Send(string message)
    {
        if (MessageSent != null)
        {
            MessageSent(this, new MessageEventArgs(message));
        }
    }
}