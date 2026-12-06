namespace RepoStudyPP.Models;

public sealed class User
{
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public UserRole Role { get; set; }
}
