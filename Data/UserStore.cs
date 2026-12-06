using RepoStudyPP.Models;

namespace RepoStudyPP.Data;

public static class UserStore
{
    public static List<User> Users { get; } =
    [
        new()
        {
            FullName = "Nerd",
            Phone = "+7 666 666-66-66",
            Login = "Nerd",
            Password = "Nerd",
            Role = UserRole.Admin
        },
        new()
        {
            FullName = "GOON",
            Phone = "+7 900 000-00-00",
            Login = "GOON",
            Password = "GOON",
            Role = UserRole.Client
        },
        new()
        {
            FullName = "WERDO",
            Phone = "+7 900 000-00-00",
            Login = "WERDO",
            Password = "WERDO",
            Role = UserRole.Volunteer
        },
        new()
        {
            FullName = "Доктор Иванов",
            Phone = "+7 901 111-11-11",
            Login = "vet",
            Password = "vet",
            Role = UserRole.Veterinarian
        }
    ];
}
