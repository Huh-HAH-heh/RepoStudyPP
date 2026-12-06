using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void UpdateReport()
    {
        ReportsPage.ReportsPage.ReportAnimalsText.Text = $"Животных в приюте: {AnimalStore.Animals.Count}";
        ReportsPage.ReportsPage.ReportAdoptedText.Text = $"Отданы в семьи: {AnimalStore.AdoptedCount}";
        ReportsPage.ReportsPage.ReportTreatmentText.Text = $"На лечении: {AnimalStore.Animals.Count(a => a.Status == "На лечении")}";
        ReportsPage.ReportsPage.ReportWaitingText.Text = $"Ожидают семью: {AnimalStore.Animals.Count(a => a.Status == "Ожидает семью")}";
        ReportsPage.ReportsPage.ReportRequestsText.Text = $"Всего заявок: {RequestStore.Requests.Count}";
        ReportsPage.ReportsPage.ReportVetText.Text = $"Ветеринарных записей: {VeterinaryStore.Records.Count}";
    }
}
