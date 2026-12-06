using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void RefreshVeterinaryList()
    {
        if (VeterinaryPage.VetRecordsList is null)
            return;

        VeterinaryPage.VetRecordsList.ItemsSource = VeterinaryStore.Records
            .OrderByDescending(r => r.Date)
            .ToList();

        VeterinaryPage.VetRecordsCountLabel.Text = $"Всего записей: {VeterinaryStore.Records.Count}";

        var animals = AnimalStore.Animals.ToList();
        VeterinaryPage.VetAnimalBox.ItemsSource = animals;
        if (VeterinaryPage.VetAnimalBox.SelectedItem is null && animals.Count > 0)
            VeterinaryPage.VetAnimalBox.SelectedIndex = 0;
    }

    private void SaveVetButton_Click(object sender, RoutedEventArgs e)
    {
        VeterinaryPage.VetErrorText.Text = "";

        if (!IsVeterinarian)
        {
            VeterinaryPage.VetErrorText.Text = "Добавлять записи может только ветеринар.";
            return;
        }

        if (VeterinaryPage.VetAnimalBox.SelectedItem is not AnimalItem animal)
        {
            VeterinaryPage.VetErrorText.Text = "Выберите животное.";
            return;
        }

        string procedure = VeterinaryPage.VetProcedureBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(procedure))
        {
            VeterinaryPage.VetErrorText.Text = "Укажите процедуру.";
            return;
        }

        if (!DateTime.TryParseExact(VeterinaryPage.VetDateBox.Text.Trim(), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            VeterinaryPage.VetErrorText.Text = "Введите дату в формате ДД.ММ.ГГГГ.";
            return;
        }

        string notes = VeterinaryPage.VetNotesBox.Text.Trim();
        VeterinaryStore.Records.Add(new VeterinaryItem(
            animal.Name, animal.Number, procedure, date,
            string.IsNullOrWhiteSpace(notes) ? "Без примечания" : notes));

        VeterinaryPage.VetProcedureBox.Text = "";
        VeterinaryPage.VetNotesBox.Text = "";
        VeterinaryPage.VetDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        RefreshVeterinaryList();
        GlobalMessageText.Text = "Ветеринарная запись сохранена.";
    }
}
