namespace Domain.ValueObjects;

public sealed record class Address(string Line1, string? City, string? State, string? Country, string? ZipCode);