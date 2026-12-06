using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void HomeNav_Click(object sender, RoutedEventArgs e) => ShowPage(HomePage);

    private void ShelterNav_Click(object sender, RoutedEventArgs e)
    {
        UpdateStatistics();
        UpdateBreedFilter();
        RefreshAnimalList();
        ShowPage(ShelterPage);
    }

    private void RequestsNav_Click(object sender, RoutedEventArgs e)
    {
        RefreshRequestList();
        UpdateRequestFormAccess();
        ShowPage(RequestsPage);
    }

    private void VeterinaryNav_Click(object sender, RoutedEventArgs e)
    {
        if (!IsVeterinarian)
        {
            GlobalMessageText.Text = "Раздел доступен ветеринарному врачу.";
            return;
        }

        RefreshVeterinaryList();
        ShowPage(VeterinaryPage);
    }

    private void ReportsNav_Click(object sender, RoutedEventArgs e)
    {
        if (!IsAdmin)
        {
            GlobalMessageText.Text = "Отчёт доступен только администратору.";
            return;
        }

        UpdateReport();
        ShowPage(ReportsPage);
    }

    private void AddAnimalNav_Click(object sender, RoutedEventArgs e)
    {
        if (!IsAdmin && !IsVolunteer)
        {
            GlobalMessageText.Text = "Добавлять животных могут администратор и волонтёр.";
            return;
        }

        AddAnimalPage.NewAnimalNameBox.Text = "";
        AddAnimalPage.NewAnimalNumberBox.Text = "";
        AddAnimalPage.NewAnimalBreedBox.Text = "";
        AddAnimalPage.NewAnimalColorBox.Text = "";
        AddAnimalPage.NewAnimalAgeBox.Text = "";
        AddAnimalPage.NewAnimalWeightBox.Text = "";
        AddAnimalPage.NewAnimalVaccinationsBox.Text = "";
        AddAnimalPage.NewAnimalPhotoBox.Text = "";
        AddAnimalPage.NewAnimalDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        AddAnimalPage.AddAnimalErrorText.Text = "";
        ShowPage(AddAnimalPage);
    }
}
