namespace CET2007_Assignment.Data;

public sealed class StorageException : Exception
{
    public StorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {

    }
}