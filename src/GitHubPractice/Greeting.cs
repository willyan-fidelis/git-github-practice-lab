namespace GitHubPractice;

public static class Greeting
{
    public static string Create(string? name)
    {
        var normalizedName = string.IsNullOrWhiteSpace(name) ? "pessoa desenvolvedora" : name.Trim();
        return $"Olá, {normalizedName}! Bons estudos de Git.";
    }
}
