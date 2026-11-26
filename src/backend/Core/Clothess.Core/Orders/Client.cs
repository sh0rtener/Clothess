namespace Clothess.Core.Orders;

public sealed class Client
{
    public string Firstname { get; init; } = null!;
    public string Lastname { get; init; } = null!;
    public string Phone { get; init; } = null!;
    public string Email { get; init; } = null!;

    public static Result<Client> Create(
        string firstname,
        string lastname,
        string phone,
        string email
    )
    {
        try
        {
            GuardException.ThrowIfStringNullOrEmpty(firstname, nameof(firstname));
            GuardException.ThrowIfStringNullOrEmpty(lastname, nameof(lastname));
            GuardException.ThrowIfStringNullOrEmpty(phone, nameof(phone));
            GuardException.ThrowIfStringNullOrEmpty(email, nameof(email));

            return Result<Client>.Success(
                new Client()
                {
                    Firstname = firstname,
                    Lastname = lastname,
                    Phone = GuardException.FormatPhone(phone),
                    Email = GuardException.FormatEmail(email),
                }
            );
        }
        catch (CoreException ex)
        {
            return Result<Client>.Failure(new(ex.Message, null, ex));
        }
    }
}
