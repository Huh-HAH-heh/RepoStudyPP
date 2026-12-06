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

        AddAnimalPage.AddAnimalPage.NewAnimalNameBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalNumberBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalBreedBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalColorBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalAgeBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalWeightBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalVaccinationsBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalPhotoBox.Text = "";
        AddAnimalPage.AddAnimalPage.NewAnimalDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        AddAnimalPage.AddAnimalPage.AddAnimalErrorText.Text = "";
        ShowPage(AddAnimalPage);
    }
}
