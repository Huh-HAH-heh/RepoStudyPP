namespace RepoStudyPP.Models;

public sealed record VeterinaryItem(
    string AnimalName,
    string AnimalNumber,
    string Procedure,
    DateTime Date,
    string Notes)
{
    public string DateText => Date.ToString("dd.MM.yyyy");
    public string AnimalText => $"Питомец: {AnimalName} ({AnimalNumber})";
}
