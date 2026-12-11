# Gerenciamento de Migrations — KanbanLite

```
Rodar migration em todos os modulos

$startup = "KanbanLite.Host"
$modules = "Identity", "Organizations", "Boards", "Cards", "Notifications"

foreach ($m in $modules) {
    $proj = "Modules\$m\KanbanLite.$m.Infrastructure"

    dotnet ef migrations add InitialCreate `
        --project $proj `
        --startup-project $startup `
        --context "${m}DbContext" `
        --output-dir Migrations

    dotnet ef database update `
        --project $proj `
        --startup-project $startup `
        --context "${m}DbContext"
}

Rodar migration em um modulo

$proj = "Modules\Organizations\KanbanLite.Organizations.Infrastructure"
dotnet ef migrations add InitialCreate `
  --project $proj --startup-project KanbanLite.Host `
  --context OrganizationsDbContext --output-dir Migrations
dotnet ef database update `
  --project $proj --startup-project KanbanLite.Host `
  --context OrganizationsDbContext
```


Este documento explica como criar e aplicar migrations do Entity Framework Core nos módulos do **KanbanLite**, utilizando o Package Manager Console ou o terminal com PowerShell.

Como o projeto utiliza a arquitetura de **Monólito Modular**, cada módulo possui seu próprio `DbContext`, projeto de infraestrutura e histórico de migrations.

## 1. Pré-requisitos

Antes de executar os comandos, verifique:

- O SDK do .NET está instalado.
- O pacote `Microsoft.EntityFrameworkCore.Design` está disponível no projeto de infraestrutura.
- A ferramenta `dotnet-ef` está instalada.
- A connection string está configurada corretamente.
- O projeto `KanbanLite.Host` compila sem erros.
- O banco de dados SQL Server está acessível.

Para verificar a instalação do Entity Framework CLI:

```powershell
dotnet ef --version
```

Caso a ferramenta não esteja instalada:

```powershell
dotnet tool install --global dotnet-ef
```

Para atualizar uma instalação existente:

```powershell
dotnet tool update --global dotnet-ef
```

## 2. Estrutura dos módulos

Cada módulo possui seu próprio contexto de banco de dados:

| Módulo | Projeto de infraestrutura | DbContext |
|---|---|---|
| Identity | `KanbanLite.Identity.Infrastructure` | `IdentityDbContext` |
| Organizations | `KanbanLite.Organizations.Infrastructure` | `OrganizationsDbContext` |
| Boards | `KanbanLite.Boards.Infrastructure` | `BoardsDbContext` |
| Cards | `KanbanLite.Cards.Infrastructure` | `CardsDbContext` |
| Notifications | `KanbanLite.Notifications.Infrastructure` | `NotificationsDbContext` |

**Importante:** cada módulo deve possuir suas próprias migrations. Não compartilhe migrations entre diferentes `DbContext`.

## 3. Criando e aplicando migrations em todos os módulos

Utilize este procedimento quando houver alterações estruturais em vários módulos ou quando precisar inicializar todos os bancos de dados.

Execute o script no **PowerShell**, a partir da raiz da solução, onde está localizado o projeto `KanbanLite.Host`.

### Script completo

```powershell
$startup = "KanbanLite.Host"

$modules = @(
    "Identity",
    "Organizations",
    "Boards",
    "Cards",
    "Notifications"
)

foreach ($m in $modules) {

    Write-Host "`n===================================="
    Write-Host "Processando módulo: $m"
    Write-Host "===================================="

    $proj = "Modules\$m\KanbanLite.$m.Infrastructure"

    # Criar migration
    dotnet ef migrations add InitialCreate `
        --project $proj `
        --startup-project $startup `
        --context "${m}DbContext" `
        --output-dir Migrations

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Falha ao criar migration do módulo $m."
        break
    }

    # Aplicar migration no banco
    dotnet ef database update `
        --project $proj `
        --startup-project $startup `
        --context "${m}DbContext"

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Falha ao atualizar o banco do módulo $m."
        break
    }

    Write-Host "Módulo $m processado com sucesso."
}
```

### O que o script faz?

1. Define o projeto principal da aplicação (`KanbanLite.Host`).
2. Percorre a lista de módulos.
3. Localiza o projeto de infraestrutura correspondente.
4. Cria uma migration chamada `InitialCreate`.
5. Aplica a migration no banco de dados correspondente.
6. Interrompe a execução caso ocorra algum erro.

**Atenção:** `InitialCreate` deve ser utilizado apenas para a primeira migration de cada contexto. Se o contexto já possuir migrations, utilize um nome descritivo para a nova alteração, como `AddBoardDescription` ou `AddOrganizationStatus`.

## 4. Criando e aplicando migration em um único módulo

Quando a alteração afetar apenas um módulo, não é necessário executar o script completo.

Neste exemplo, vamos trabalhar com o módulo Organizations.

### 4.1. Definir o projeto de infraestrutura

```powershell
$proj = "Modules\Organizations\KanbanLite.Organizations.Infrastructure"
```

### 4.2. Criar a migration

```powershell
dotnet ef migrations add AddOrganizationStatus `
    --project $proj `
    --startup-project KanbanLite.Host `
    --context OrganizationsDbContext `
    --output-dir Migrations
```

### 4.3. Aplicar a migration

```powershell
dotnet ef database update `
    --project $proj `
    --startup-project KanbanLite.Host `
    --context OrganizationsDbContext
```

Substitua `AddOrganizationStatus` pelo nome que descreve a alteração realizada.

## 5. Entendendo os parâmetros

| Parâmetro | Finalidade |
|---|---|
| `migrations add` | Cria uma nova migration com base nas alterações do modelo. |
| `database update` | Aplica as migrations pendentes no banco de dados. |
| `--project` | Define o projeto onde estão o `DbContext` e as migrations. |
| `--startup-project` | Define o projeto utilizado para inicializar a aplicação e obter suas configurações. |
| `--context` | Especifica qual `DbContext` será utilizado. |
| `--output-dir` | Define a pasta onde os arquivos de migration serão armazenados. |

### Por que utilizar `KanbanLite.Host` como Startup Project?

O `Host` é o ponto de entrada da aplicação e realiza a composição dos módulos.

Ele disponibiliza as configurações necessárias para inicializar os contextos, incluindo:

- Connection strings.
- Configurações de ambiente.
- Registro de dependências.
- Configuração dos módulos.

Por isso, mesmo executando migrations de um projeto de infraestrutura, utilizamos o `Host` como projeto de inicialização.

## 6. Cuidados importantes

### 6.1. Não repetir InitialCreate

Se o módulo já possui uma migration inicial, não tente criar outra com o mesmo nome.

Utilize nomes que representem as alterações:

```powershell
AddUserProfile
AddOrganizationMembers
AddBoardVisibility
AddCardDueDate
AddNotificationReadAt
```

### 6.2. Não executar migrations no projeto errado

Sempre confira se o `--project` corresponde ao módulo que você deseja modificar.

Por exemplo:

- Alterações de usuários: `Identity.Infrastructure`.
- Alterações de organizações: `Organizations.Infrastructure`.
- Alterações de quadros: `Boards.Infrastructure`.
- Alterações de cartões: `Cards.Infrastructure`.
- Alterações de notificações: `Notifications.Infrastructure`.

### 6.3. Verificar migrations existentes

Para listar as migrations de um módulo:

```powershell
dotnet ef migrations list `
    --project $proj `
    --startup-project KanbanLite.Host `
    --context OrganizationsDbContext
```

### 6.4. Não apagar migrations já aplicadas sem planejamento

Uma migration aplicada pode fazer parte do histórico do banco de dados.

Evite excluir ou modificar migrations que já foram compartilhadas ou aplicadas em outros ambientes.

Se precisar corrigir uma alteração já aplicada, normalmente crie uma nova migration.

### 6.5. Verificar o banco antes de aplicar

O comando `database update` altera a estrutura do banco de dados.

Em ambientes compartilhados ou de produção, revise a migration antes de aplicá-la e tenha um backup adequado.

## 7. Fluxo recomendado de trabalho

Sempre que realizar alterações nas entidades ou configurações do Entity Framework Core, siga esta sequência:

1. Modifique as entidades ou configurações do módulo.
2. Compile a solução para verificar possíveis erros.
3. Crie uma migration no módulo correspondente.
4. Revise os arquivos gerados.
5. Aplique a migration no banco de dados.
6. Verifique se a atualização foi realizada corretamente.

**Resumo dos comandos:**

```powershell
# Criar migration
dotnet ef migrations add NomeDaMigration ...

# Aplicar migrations pendentes
dotnet ef database update ...

# Listar migrations
dotnet ef migrations list ...

# Remover última migration (somente se ainda não aplicada)
dotnet ef migrations remove ...
```

---

**KanbanLite — Gerenciamento de banco de dados**

Cada módulo é responsável pelo próprio contexto e histórico de migrations. O projeto Host atua como ponto de inicialização e composição da aplicação.