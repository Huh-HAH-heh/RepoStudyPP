using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void UpdateStatistics()
    {
        ShelterPage.ShelterPage.AnimalsCountText.Text = AnimalStore.Animals.Count.ToString();
        ShelterPage.ShelterPage.AdoptedCountText.Text = AnimalStore.AdoptedCount.ToString();
        ShelterPage.ShelterPage.TreatmentCountText.Text = AnimalStore.Animals.Count(a => a.Status == "На лечении").ToString();
        ShelterPage.ShelterPage.WaitingCountText.Text = AnimalStore.Animals.Count(a => a.Status == "Ожидает семью").ToString();
    }

    private void AnimalSearchBox_TextChanged(object sender, TextChangedEventArgs e) =>
        RefreshAnimalList();

    private void AnimalFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        RefreshAnimalList();

    private void UpdateBreedFilter()
    {
        string selected = ShelterPage.ShelterPage.BreedFilterBox?.SelectedItem?.ToString() ?? "Все породы";
        var breeds = new[] { "Все породы" }.Concat(
            AnimalStore.Animals.Select(a => a.Breed).Distinct().OrderBy(b => b)).ToList();
        ShelterPage.ShelterPage.BreedFilterBox.ItemsSource = breeds;
        ShelterPage.ShelterPage.BreedFilterBox.SelectedItem = breeds.Contains(selected) ? selected : "Все породы";
    }

    private void RefreshAnimalList()
    {
        if (ShelterPage.ShelterPage.AnimalsList is null)
            return;

        string search = ShelterPage.ShelterPage.AnimalSearchBox?.Text?.Trim() ?? "";
        string species = ShelterPage.ShelterPage.SpeciesFilterBox?.SelectedItem?.ToString() ?? "Все виды";
        string gender = ShelterPage.ShelterPage.GenderFilterBox?.SelectedItem?.ToString() ?? "Любой пол";
        string breed = ShelterPage.ShelterPage.BreedFilterBox?.SelectedItem?.ToString() ?? "Все породы";

        var animals = AnimalStore.Animals
            .Where(a => string.IsNullOrWhiteSpace(search)
                || a.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || a.Number.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Where(a => species == "Все виды" || a.Species == species)
            .Where(a => gender == "Любой пол" || a.Gender == gender)
            .Where(a => breed == "Все породы" || a.Breed == breed)
            .ToList();

        ShelterPage.ShelterPage.AnimalsList.ItemsSource = animals;
        ShelterPage.ShelterPage.AnimalCountLabel.Text = $"Найдено: {animals.Count}";
    }

    private void AnimalsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ShelterPage.ShelterPage.AnimalsList.SelectedItem is not AnimalItem animal)
            return;

        ShelterPage.ShelterPage.AnimalDetailsText.Text =
            $"Кличка: {animal.Name}\n" +
            $"Номер: {animal.Number}\n" +
            $"Вид: {animal.Species}\n" +
            $"Порода: {animal.Breed}\n" +
            $"Пол: {animal.Gender}\n" +
            $"Окрас: {animal.Color}\n" +
            $"Размер: {animal.Size}\n" +
            $"Возраст: {animal.Age}\n" +
            $"Вес: {animal.Weight}\n" +
            $"Прививки: {animal.Vaccinations}\n" +
            $"Фото: {animal.Photo}\n" +
            $"Дата поступления: {animal.ArrivalDate}\n" +
            $"Статус: {animal.Status}";
    }

    private void SaveAnimalButton_Click(object sender, RoutedEventArgs e)
    {
        AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "";

        if (!IsAdmin && !IsVolunteer)
        {
            AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "Нет прав для добавления животных.";
            return;
        }

        string name = AddAnimalPage.AddAnimalPage.NewAnimalNameBox.Text.Trim();
        string number = AddAnimalPage.AddAnimalPage.NewAnimalNumberBox.Text.Trim();
        string species = (AddAnimalPage.AddAnimalPage.NewAnimalSpeciesBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Собака";
        string gender = (AddAnimalPage.AddAnimalPage.NewAnimalGenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Самка";
        string size = (AddAnimalPage.AddAnimalPage.NewAnimalSizeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Средний";
        string breed = AddAnimalPage.AddAnimalPage.NewAnimalBreedBox.Text.Trim();
        string color = AddAnimalPage.AddAnimalPage.NewAnimalColorBox.Text.Trim();
        string age = AddAnimalPage.AddAnimalPage.NewAnimalAgeBox.Text.Trim();
        string weight = AddAnimalPage.AddAnimalPage.NewAnimalWeightBox.Text.Trim();
        string vaccinations = AddAnimalPage.AddAnimalPage.NewAnimalVaccinationsBox.Text.Trim();
        string photo = AddAnimalPage.AddAnimalPage.NewAnimalPhotoBox.Text.Trim();
        string arrivalDateText = AddAnimalPage.AddAnimalPage.NewAnimalDateBox.Text.Trim();

        if (!DateTime.TryParseExact(arrivalDateText, "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var arrivalDate))
        {
            AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "Введите дату поступления в формате ДД.ММ.ГГГГ.";
            return;
        }

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(number))
        {
            AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "Заполните кличку и номер животного.";
            return;
        }

        if (AnimalStore.Animals.Any(a =>
            a.Number.Equals(number, StringComparison.OrdinalIgnoreCase)))
        {
            AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "Животное с таким номером уже есть в списке.";
            return;
        }

        AnimalStore.Animals.Add(new AnimalItem(
            name, number, species,
            string.IsNullOrWhiteSpace(breed) ? "Не указана" : breed,
            gender,
            string.IsNullOrWhiteSpace(color) ? "Не указан" : color,
            size,
            string.IsNullOrWhiteSpace(age) ? "Не указан" : age,
            string.IsNullOrWhiteSpace(weight) ? "Не указан" : weight,
            string.IsNullOrWhiteSpace(vaccinations) ? "Не указаны" : vaccinations,
            "В приюте",
            string.IsNullOrWhiteSpace(photo) ? "Не прикреплено" : photo,
            arrivalDate.ToString("dd.MM.yyyy")));

        UpdateStatistics();
        UpdateBreedFilter();
        RefreshAnimalList();
        ShowPage(ShelterPage);
        GlobalMessageText.Text = $"Животное «{name}» добавлено.";
    }
}
