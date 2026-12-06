using RepoStudyPP.Models;

namespace RepoStudyPP.Data;

public static class RequestStore
{
    public static List<RequestItem> Requests { get; } =
    [
        new()
        {
            Id = 1,
            ClientName = "Иванова Анна",
            Phone = "+7 900 111-11-11",
            TypeValue = RequestType.Adoption,
            AnimalNumber = "A-118",
            AnimalName = "Мурка",
            Date = new DateTime(2026, 10, 2)
        },
        new()
        {
            Id = 2,
            ClientName = "Петров Иван",
            Phone = "+7 900 222-22-22",
            TypeValue = RequestType.Surrender,
            AnimalDescription = "Собака, метис, самец, около 5 лет",
            Date = new DateTime(2026, 10, 1)
        }
    ];
}
