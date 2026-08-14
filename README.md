# Git & GitHub Practice Lab

Um pequeno projeto .NET 10 criado para praticar Git e GitHub sem medo de estragar um projeto real.

O aplicativo exibe uma saudação de bom dia, boa tarde ou boa noite de acordo com o horário local.

## Executar

```powershell
dotnet run --project src/GitHubPractice
```

## Trilha sugerida

1. Faça o primeiro `push` da branch `main`.
2. Crie uma Issue para uma nova saudação.
3. Crie a branch `feature/time-based-greeting` a partir da `main`.
4. Implemente a mudança em commits pequenos.
5. Envie a branch com `git push -u origin feature/time-based-greeting`.
6. Abra um Pull Request e revise o diff antes do merge.
7. Faça o merge pelo GitHub e atualize sua `main` local com `git pull`.
8. Siga os desafios em [`docs/PRACTICE-GUIDE.md`](docs/PRACTICE-GUIDE.md).

## Regras do laboratório

- Não trabalhe diretamente na `main` após o primeiro push.
- Use uma branch por Issue.
- Prefira commits pequenos com mensagens que expliquem a intenção.
- Leia o diff antes de cada commit e Pull Request.
