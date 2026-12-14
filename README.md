# adaptia_back

## Banco local e primeiro acesso

Configure o usuário inicial fora do repositório, usando User Secrets no projeto da API:

```powershell
dotnet user-secrets set "InitialAdmin:Name" "Administrador AdaptIA" --project src\AdaptIA.API
dotnet user-secrets set "InitialAdmin:Email" "admin@adaptia.local" --project src\AdaptIA.API
dotnet user-secrets set "InitialAdmin:Cpf" "00000000000" --project src\AdaptIA.API
dotnet user-secrets set "InitialAdmin:Password" "<senha com ao menos 12 caracteres>" --project src\AdaptIA.API
```

Em Development, a inicialização aplica as migrations e cria o `SystemAdmin` somente se o e-mail ainda não existir. A senha é armazenada no banco com BCrypt; altere o CPF de exemplo para um valor de 11 dígitos não utilizado.

Para criar dados fictícios de teste, habilite a carga de desenvolvimento e configure a senha do professor fora do repositório:

```powershell
dotnet user-secrets set "DevelopmentSeed:Enabled" "true" --project src\AdaptIA.API
dotnet user-secrets set "DevelopmentSeed:Teacher:Password" "<senha com ao menos 12 caracteres>" --project src\AdaptIA.API
```

Ao iniciar a API em Development, a carga cria uma escola, um professor com disciplinas e anos letivos, três alunos e seus perfis. Ela é idempotente e não apaga nem substitui dados existentes. O admin inicial continua sendo configurado separadamente por `InitialAdmin`.