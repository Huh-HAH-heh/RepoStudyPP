using RepoStudyPP.Models;

namespace RepoStudyPP.Data;

public static class VeterinaryStore
{
    public static List<VeterinaryItem> Records { get; } =
    [
        new("Белка", "A-104", "Вакцинация", DateTime.Today, "Без дополнительных сведений"),
        new("Барсик", "A-112", "Осмотр", new DateTime(2026, 10, 1), "Без дополнительных сведений"),
        new("Рекс", "A-107", "Обработка", new DateTime(2026, 9, 30), "Без дополнительных сведений")
    ];
}
