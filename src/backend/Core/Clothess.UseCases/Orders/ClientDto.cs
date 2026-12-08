using Clothess.Core;
using Clothess.Core.Orders;

namespace Clothess.UseCases.Orders;

public sealed class ClientDto
{
    public string Firstname { get; set; } = null!;
    public string Lastname { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;

    public ClientDto() { }
    public ClientDto(Client client)
    {
        Firstname = client.Firstname;
        Lastname = client.Lastname;
        Phone = client.Phone;
        Email = client.Email;
    }

    public static Result<Client> ToDomain(ClientDto dto)
    {
        return Client.Create(dto.Firstname, dto.Lastname, dto.Phone, dto.Email);
    }
}
