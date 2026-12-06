namespace RepoStudyPP.Models;

public sealed class RequestItem
{
    public int Id { get; init; }
    public string ClientName { get; init; } = "";
    public string Phone { get; init; } = "";
    public RequestType TypeValue { get; init; }
    public string AnimalNumber { get; init; } = "";
    public string AnimalName { get; init; } = "";
    public string AnimalDescription { get; init; } = "";
    public DateTime Date { get; init; }
    public string Status { get; set; } = "Новая";

    public string Type => TypeValue == RequestType.Adoption
        ? "Взятие животного в семью"
        : "Передача животного в приют";

    public string DateText => Date.ToString("dd.MM.yyyy");

    public string AnimalText => TypeValue == RequestType.Adoption
        ? $"Питомец: {AnimalName} ({AnimalNumber})"
        : $"Животное: {AnimalDescription}";
}
