using System;
using System.Text.Json.Serialization;

namespace localMarket.api.models;

public class UserProfile
{
    public int Id {get; set;}
    public required string address {get; set;}
    public required string city {get; set;}
    public required string region {get; set;}
    public required double rating {get; set;}
    public required string status {get; set;}
    public DateTime createdAt {get; set;}
    
    public required string userId {get; set;}

    [JsonIgnore]
    public ApplicationUser? User {get; set;}
}
