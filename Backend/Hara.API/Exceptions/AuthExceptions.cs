namespace Hara.API.Exceptions;

public class EmailAlreadyExistsException : Exception
{
    public EmailAlreadyExistsException(string email)
        : base("Email already exists")
    {
        Email = email;
    }

    public string Email { get; }
}

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("Invalid email or password")
    {
    }
}
