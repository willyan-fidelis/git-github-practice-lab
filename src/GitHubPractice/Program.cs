using GitHubPractice;

Console.WriteLine("Git & GitHub Practice Lab");
Console.WriteLine("Digite seu nome:");

var name = Console.ReadLine();
Console.WriteLine(Greeting.Create(name, TimeProvider.System.GetLocalNow()));
