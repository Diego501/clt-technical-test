namespace TechnicalTest.Api.Application.Entities;

public class Currency
{
    public int Id { get; set; }
    public required string Code {get; set;}
    public required string Name {get; set;}
    public required decimal RateToBase {get; set;}
}