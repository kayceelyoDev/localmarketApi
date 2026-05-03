using System;

namespace localMarket.api.Dtos.AuthDtos;

public class UserRetrieveDto
{
    public Guid Id { get; set; }
    public required string Fullname { get; set; }
    public required string Email { get; set; }
}
