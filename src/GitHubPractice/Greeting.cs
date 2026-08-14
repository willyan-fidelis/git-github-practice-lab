namespace GitHubPractice;

public static class Greeting
{
    public static string Create(string? name, DateTimeOffset currentTime)
    {
        var normalizedName = string.IsNullOrWhiteSpace(name) ? "pessoa desenvolvedora" : name.Trim();
        var greeting = currentTime.Hour switch
        {
            < 12 => "Bom dia",
            < 18 => "Boa tarde",
            _ => "Boa noite"
        };

        return $"{greeting}, {normalizedName}! Bons estudos de Git.";
    }
}
