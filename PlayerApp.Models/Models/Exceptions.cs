namespace PlayerApp.Models.Exceptions;


// For later custom exceptions, we can create a base exception class that inherits from the built-in Exception class. 
// This allows us to create more specific exceptions that can be caught and handled separately if needed.
public class CharacterLockedException : Exception
{
    public CharacterLockedException(string message) : base(message)
    {
    }
}