namespace RepoStudyPP.Models;

public sealed record AnimalItem(
    string Name,
    string Number,
    string Species,
    string Breed,
    string Gender,
    string Color,
    string Size,
    string Age,
    string Weight,
    string Vaccinations,
    string Status,
    string Photo,
    string ArrivalDate)
{
    public string Details => $"{Species} · {Breed} · {Gender} · {Age} · {Weight}";
    public string DisplayName => $"{Number} — {Name}";
}
