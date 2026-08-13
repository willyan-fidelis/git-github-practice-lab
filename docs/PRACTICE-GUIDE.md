# Guia prático de Git e GitHub

Marque cada item quando concluir.

## Nível 1 — fluxo básico

- [ ] Criar o repositório remoto e configurar `origin`.
- [ ] Fazer `push` da `main`.
- [ ] Criar uma Issue chamada "Add time-based greeting".
- [ ] Criar a branch `feature/time-based-greeting`.
- [ ] Alterar o projeto, usar `git diff`, `git add` e `git commit`.
- [ ] Fazer `push` da branch e abrir um Pull Request.
- [ ] Fazer merge pelo GitHub e executar `git pull` na `main` local.
- [ ] Excluir a branch local e remota depois do merge.

## Nível 2 — colaboração simulada

- [ ] Criar duas branches a partir da `main`.
- [ ] Em cada branch, alterar a mesma linha do `README.md` de maneiras diferentes.
- [ ] Fazer merge da primeira branch.
- [ ] Tentar integrar a segunda branch e resolver o conflito manualmente.
- [ ] Usar `git log --oneline --graph --all` para visualizar o histórico.

## Nível 3 — recursos do GitHub

- [ ] Criar labels `learning`, `bug` e `enhancement`.
- [ ] Criar uma Issue usando checklist e relacioná-la a um Pull Request com `Closes #NUMERO`.
- [ ] Criar um Project simples com colunas de trabalho.
- [ ] Ativar a Wiki e publicar nela o conteúdo inicial de `wiki/Home.md`.
- [ ] Criar uma Release `v1.0.0` com uma tag Git.

## Comandos de referência

```powershell
git status
git switch -c feature/minha-feature
git diff
git add caminho/do/arquivo
git commit -m "feat: describe the change"
git push -u origin feature/minha-feature
git switch main
git pull
git branch -d feature/minha-feature
git log --oneline --graph --decorate --all
```

## Recuperação segura

Antes de desfazer algo, execute `git status` e confira o que será afetado. Para tirar temporariamente mudanças não commitadas do caminho, pratique `git stash` e `git stash pop`.
