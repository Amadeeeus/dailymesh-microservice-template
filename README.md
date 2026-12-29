# DailyMesh Microservice Template

[![CI/CD](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/actions/workflows/ci.yml/badge.svg)](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
![C#](https://img.shields.io/badge/C%23-14-512BD4)
[![GitHub Stars](https://img.shields.io/github/stars/Amadeeeus/DailyMesh-Microservice-Template)](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/stargazers)
[![GitHub Issues](https://img.shields.io/github/issues/Amadeeeus/DailyMesh-Microservice-Template)](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/issues)

[![Telegram](https://img.shields.io/badge/Telegram-@Amadeeeus-229ED9?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/Amadeeeus)

![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![Kafka](https://img.shields.io/badge/Apache%20Kafka-4.1-231F20?logo=apachekafka)
![Redis](https://img.shields.io/badge/Redis-7.4-DC382D?logo=redis)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)
![OpenTelemetry](https://img.shields.io/badge/OpenTelemetry-Observability-F5A800?logo=opentelemetry)

Есть вопросы, предложения или замечания?
Свяжитесь со мной в Telegram: [@Amadeeeus](https://t.me/Amadeeeus).

**DailyMesh Microservice Template** — конфигурируемый шаблон для разработки современных микросервисов на платформе .NET 10 с использованием Vertical Slice Architecture и FastEndpoints.

Проект предоставляет готовую инфраструктурную основу, позволяя разработчикам сосредоточиться на реализации бизнес-логики вместо повторной настройки типовых компонентов приложения.

Шаблон поддерживает условную генерацию исходного кода, NuGet-зависимостей, конфигурационных файлов, контейнерной инфраструктуры и CI/CD pipeline.

Первоначально разработан в рамках проекта DailyMesh, но может использоваться независимо для создания любых микросервисных приложений.

[Репозиторий](https://github.com/Amadeeeus/DailyMesh-Microservice-Template) · [Issues](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/issues) · [Actions](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/actions) · [Releases](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/releases)

---

## Содержание

- [Основные возможности](#основные-возможности)
- [Технологический стек](#технологический-стек)
- [Архитектура](#архитектура)
- [Структура проекта](#структура-проекта)
- [Системные требования](#системные-требования)
- [Быстрый старт](#быстрый-старт)
- [Установка шаблона](#установка-шаблона)
- [Параметры генерации](#параметры-генерации)
- [Примеры генерации](#примеры-генерации)
- [Конфигурация приложения](#конфигурация-приложения)
- [Работа с базой данных](#работа-с-базой-данных)
- [Обмен сообщениями](#обмен-сообщениями)
- [Transactional Outbox](#transactional-outbox)
- [Transactional Inbox](#transactional-inbox)
- [Кэширование](#кэширование)
- [HTTP Resilience](#http-resilience)
- [Observability](#observability)
- [Health Checks](#health-checks)
- [Обработка исключений](#обработка-исключений)
- [Authentication и Authorization](#authentication-и-authorization)
- [Docker](#docker)
- [CI/CD](#cicd)
- [Тестирование](#тестирование)
- [Механизм генерации шаблона](#механизм-генерации-шаблона)
- [Обновление и удаление шаблона](#обновление-и-удаление-шаблона)
- [Ограничения и рекомендации](#ограничения-и-рекомендации)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)
- [Author](#author)

---

## Основные возможности

- Генерация проектов через .NET Template Engine.
- Конфигурируемый набор инфраструктурных компонентов.
- Vertical Slice Architecture.
- REST API на базе FastEndpoints.
- Автоматическая генерация Swagger и OpenAPI.
- Работа с PostgreSQL через EF Core и Dapper.
- Асинхронный обмен сообщениями через Apache Kafka.
- Generic Kafka Producer и Consumer.
- Retry Policy и Dead Letter Topic.
- Transactional Outbox.
- Transactional Inbox.
- Дедупликация входящих сообщений.
- Двухуровневое кэширование через HybridCache и Redis.
- Устойчивость исходящих HTTP-запросов.
- Централизованная обработка исключений.
- Структурированное логирование.
- Распределённая трассировка и метрики.
- Liveness и Readiness Health Checks.
- Docker и Docker Compose.
- Автоматизированная сборка и тестирование.
- Публикация Docker-образов в GitHub Container Registry.

### Конфигурируемость

В отличие от шаблонов с фиксированным набором технологий, DailyMesh Microservice Template позволяет выбирать необходимые компоненты непосредственно при создании проекта.

При отключении инфраструктурного компонента исключаются соответствующие:

- Исходные файлы.
- Пространства имён.
- Регистрации Dependency Injection.
- NuGet-зависимости.
- Секции конфигурации.
- Health Checks.
- Docker-контейнеры.
- Переменные окружения.
- Этапы CI/CD.

Это позволяет создавать как полноценные микросервисы с распределённой инфраструктурой, так и минимальные REST API без лишних зависимостей.

---

## Технологический стек

| Категория | Технологии |
|---|---|
| Platform | .NET 10 |
| Language | C# 14 |
| Web API | ASP.NET Core, FastEndpoints |
| Architecture | Vertical Slice Architecture |
| API Documentation | Swagger, OpenAPI |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Micro ORM | Dapper |
| Database Driver | Npgsql |
| Messaging | Apache Kafka, Confluent.Kafka |
| Messaging Patterns | Transactional Outbox, Transactional Inbox |
| Caching | Redis, HybridCache |
| Resilience | Polly, Microsoft.Extensions.Http.Resilience |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Logging | Serilog |
| Observability | OpenTelemetry |
| Dashboard | Aspire Dashboard |
| Health Monitoring | ASP.NET Core Health Checks |
| Unit Testing | xUnit, Moq |
| Containerization | Docker, Docker Compose |
| CI/CD | GitHub Actions |
| Container Registry | GitHub Container Registry |
| Template Engine | .NET Template Engine |
| License | MIT |

---

## Архитектура

В основе проекта лежит **Vertical Slice Architecture**.

Функциональность приложения группируется по отдельным бизнес-сценариям вместо глобального разделения на Controllers, Services и Repositories.

Каждый Vertical Slice может содержать собственные:

- Endpoint.
- Request.
- Response.
- Validator.
- Mapper.
- Handler.
- Repository.
- Domain Models.

Общие инфраструктурные компоненты располагаются в директории `Shared`.

```mermaid
flowchart TD
    Client[HTTP Client] --> API[FastEndpoints]
    API --> Features[Vertical Slices]

    Features --> Persistence[Persistence]
    Features --> Messaging[Messaging]
    Features --> Caching[Caching]
    Features --> HTTP[HTTP Clients]

    Persistence --> PostgreSQL[(PostgreSQL)]
    Messaging --> Kafka[Apache Kafka]
    Caching --> Redis[(Redis)]
    HTTP --> External[External Services]

    API -.-> Telemetry[OpenTelemetry]
    Persistence -.-> Telemetry
    HTTP -.-> Telemetry
    Telemetry --> Dashboard[Aspire Dashboard]
```

### Архитектурные принципы

- Vertical Slice Architecture.
- Database per Service.
- Dependency Injection.
- Изоляция бизнес-сценариев.
- Независимость микросервисов.
- Минимизация связности компонентов.
- Асинхронное взаимодействие.
- Конфигурируемая инфраструктура.
- Независимый жизненный цикл приложений.

Каждый созданный микросервис может иметь собственный репозиторий, базу данных, Docker-образ, CI/CD pipeline и процесс развёртывания.

---

## Структура проекта

```text
DailyMesh-Microservice-Template/
|
|-- .github/
|   `-- workflows/
|       `-- ci.yml
|
|-- .template.config/
|   `-- template.json
|
|-- src/
|   `-- DailyMesh.ServiceTemplate.Api/
|       |
|       |-- Features/
|       |
|       |-- Shared/
|       |   `-- Infrastructure/
|       |       |
|       |       |-- Persistence/
|       |       |
|       |       |-- Messaging/
|       |       |   |-- Kafka/
|       |       |   |-- Outbox/
|       |       |   `-- Inbox/
|       |       |
|       |       |-- Caching/
|       |       |-- Observability/
|       |       |-- Resilience/
|       |       `-- ...
|       |
|       |-- Program.cs
|       |-- appsettings.json
|       |-- appsettings.Development.json
|       |-- Dockerfile
|       `-- DailyMesh.ServiceTemplate.Api.csproj
|
|-- tests/
|   `-- UnitTests/
|
|-- .dockerignore
|-- .gitignore
|-- .env.example
|-- docker-compose.yml
|-- LICENSE
`-- README.md
```

### Features

Содержит функциональные модули приложения.

Каждый модуль представляет отдельный бизнес-сценарий и включает необходимые для его выполнения компоненты.

### Shared

Содержит общие абстракции, инфраструктурные реализации и механизмы, используемые несколькими функциональными модулями.

### Tests

Содержит модульные тесты приложения.

### .template.config

Содержит конфигурацию .NET Template Engine:

- Метаданные шаблона.
- Параметры генерации.
- Правила переименования.
- Условное исключение файлов.
- Условную обработку исходного кода.
- Дополнительные правила обработки конфигурационных файлов.

Фактическая структура сгенерированного проекта зависит от выбранных параметров.

---

## Системные требования

### Обязательные

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- [Git](https://git-scm.com/).

### Дополнительные

Для использования контейнерной инфраструктуры:

- [Docker](https://www.docker.com/).
- Docker Compose V2.

Для работы с миграциями:

- .NET Entity Framework Core CLI.

### Рекомендуемые IDE

- [JetBrains Rider](https://www.jetbrains.com/rider/).
- [Microsoft Visual Studio](https://visualstudio.microsoft.com/).
- [Visual Studio Code](https://code.visualstudio.com/).

Проверка установленного окружения:

```bash
dotnet --version
git --version
docker --version
docker compose version
```

Docker не является обязательным для генерации и компиляции проекта.

---

## Быстрый старт

Клонируйте репозиторий и установите шаблон:

```bash
git clone https://github.com/Amadeeeus/DailyMesh-Microservice-Template.git

cd DailyMesh-Microservice-Template

dotnet new install .
```

Создайте новый микросервис:

```bash
cd ..

dotnet new dailymesh-service -n DailyMesh.Shopping

cd DailyMesh.Shopping
```

Выполните сборку и тестирование:

```bash
dotnet build
dotnet test
```

Создайте файл `.env`.

Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

Linux / macOS:

```bash
cp .env.example .env
```

Запустите приложение вместе с инфраструктурой:

```bash
docker compose --profile full up -d --build
```

После успешного запуска при стандартной конфигурации доступны:

| Сервис | URL |
|---|---|
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| Liveness | http://localhost:8080/health/live |
| Readiness | http://localhost:8080/health/ready |
| Aspire Dashboard | http://localhost:18888 |

---

## Установка шаблона

На текущем этапе шаблон устанавливается непосредственно из исходного репозитория.

```bash
git clone https://github.com/Amadeeeus/DailyMesh-Microservice-Template.git

cd DailyMesh-Microservice-Template

dotnet new install .
```

Проверить наличие установленного шаблона:

```bash
dotnet new list dailymesh
```

Получить справку:

```bash
dotnet new dailymesh-service --help
```

После установки шаблон доступен из любой директории.

---

## Параметры генерации

Шаблон поддерживает параметры именования, настройки сетевых портов и выбора инфраструктурных компонентов.

Актуальный список параметров:

```bash
dotnet new dailymesh-service --help
```

### Стандартные параметры .NET CLI

| Параметр | Описание |
|---|---|
| `--name`, `-n` | Имя создаваемого проекта |
| `--output`, `-o` | Директория для генерации |
| `--dry-run` | Предварительный просмотр создаваемых файлов |
| `--force` | Разрешение перезаписи существующих файлов |
| `--help`, `-h` | Справка по параметрам шаблона |

### Параметры приложения

| Параметр | Тип | По умолчанию | Описание |
|---|---|---|---|
| `--serviceName` | string | `microservice-template` | Инфраструктурное имя сервиса |
| `--databaseName` | string | `microservice_db` | Имя базы данных PostgreSQL |

Параметр `--name` определяет имя проекта, пространства имён и названия соответствующих файлов.

Параметр `--serviceName` используется для инфраструктурной идентификации приложения.

Рекомендуемый формат инфраструктурного имени — lowercase kebab-case.

```bash
dotnet new dailymesh-service -n DailyMesh.Shopping --serviceName dailymesh-shopping --databaseName shopping_db
```

### Сетевые параметры

| Параметр | Тип | По умолчанию | Описание |
|---|---|---:|---|
| `--apiPort` | int | 8080 | Внешний HTTP-порт API |
| `--postgresPort` | int | 5432 | Внешний порт PostgreSQL |
| `--redisPort` | int | 6379 | Внешний порт Redis |
| `--kafkaPort` | int | 9092 | Внешний порт Kafka |
| `--dashboardPort` | int | 18888 | Веб-интерфейс Aspire Dashboard |
| `--otlpPort` | int | 4317 | Внешний порт OTLP Receiver |

Сетевые параметры позволяют запускать несколько микросервисов на одной машине без конфликтов внешних портов.

Внутренние порты Docker-контейнеров при этом не изменяются.

### Инфраструктурные параметры

Все перечисленные параметры имеют тип `bool` и по умолчанию установлены в `true`.

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `--useKafka` | true | Apache Kafka, Producer и Consumer |
| `--useRedis` | true | Redis и HybridCache |
| `--useOutbox` | true | Transactional Outbox |
| `--useInbox` | true | Transactional Inbox |
| `--useTelemetry` | true | OpenTelemetry и Aspire Dashboard |
| `--useHttpResilience` | true | Устойчивость HTTP-запросов |
| `--useDockerfile` | true | Dockerfile и контейнеризация приложения |
| `--useDockerCompose` | true | Docker Compose и локальная инфраструктура |
| `--useGitHubActions` | true | GitHub Actions workflow |

Для отключения компонента необходимо передать значение `false`.

```bash
dotnet new dailymesh-service -n DailyMesh.Notes --useKafka false --useRedis false
```

### Зависимости компонентов

```mermaid
flowchart TD
    Outbox[Transactional Outbox] --> Kafka[Apache Kafka]
    Inbox[Transactional Inbox] --> Kafka

    Outbox --> PostgreSQL[(PostgreSQL)]
    Inbox --> PostgreSQL

    Kafka --> Polly[Polly]

    Compose[Docker Compose] --> Dockerfile[Dockerfile]
    DockerCI[CI Docker Build] --> Dockerfile

    Dashboard[Aspire Dashboard] --> Telemetry[OpenTelemetry]
    HybridCache[HybridCache] --> Redis[(Redis)]
```

| Условие | Результат |
|---|---|
| `useKafka = false` | Исключаются Kafka, Outbox и Inbox |
| `useOutbox = false` | Исключается Outbox |
| `useInbox = false` | Исключается Inbox |
| `useRedis = false` | Исключаются Redis и HybridCache |
| `useTelemetry = false` | Исключаются OpenTelemetry и Dashboard |
| `useHttpResilience = false` | Остаётся стандартный HttpClient |
| `useDockerfile = false` | Исключаются Dockerfile, Compose и Docker job в CI |
| `useDockerCompose = false` | Исключается локальная Compose-инфраструктура |
| `useGitHubActions = false` | Исключается GitHub Actions workflow |

Отдельная зависимость Polly сохраняется при включённой Kafka, поскольку используется для повторной обработки сообщений.

### Обязательные компоненты

Следующие компоненты входят в базовую конфигурацию:

- ASP.NET Core.
- FastEndpoints.
- Swagger и OpenAPI.
- PostgreSQL.
- Entity Framework Core.
- Dapper.
- Npgsql.
- FluentValidation.
- AutoMapper.
- Serilog.
- Базовые Health Checks.
- xUnit.
- Moq.

---

## Примеры генерации

### Полнофункциональный микросервис

Все необязательные компоненты включены.

```bash
dotnet new dailymesh-service -n DailyMesh.Shopping
```

### Микросервис с собственными именами инфраструктуры

```bash
dotnet new dailymesh-service -n DailyMesh.Budget --serviceName dailymesh-budget --databaseName budget_db
```

### Микросервис с собственными сетевыми портами

```bash
dotnet new dailymesh-service -n DailyMesh.Budget --apiPort 8081 --postgresPort 5433 --redisPort 6380 --kafkaPort 9093 --dashboardPort 18889 --otlpPort 4318
```

### Микросервис без Kafka

```bash
dotnet new dailymesh-service -n DailyMesh.Notes --useKafka false
```

Outbox и Inbox также исключаются.

### Kafka без Outbox и Inbox

```bash
dotnet new dailymesh-service -n DailyMesh.Notifications --useOutbox false --useInbox false
```

### Микросервис без кэширования

```bash
dotnet new dailymesh-service -n DailyMesh.Documents --useRedis false
```

### Микросервис без телеметрии

```bash
dotnet new dailymesh-service -n DailyMesh.Users --useTelemetry false
```

### Микросервис без HTTP Resilience

```bash
dotnet new dailymesh-service -n DailyMesh.Tasks --useHttpResilience false
```

### Микросервис с Dockerfile, но без Docker Compose

Подходит для приложений, инфраструктура которых управляется отдельно.

```bash
dotnet new dailymesh-service -n DailyMesh.Users --useDockerCompose false
```

### Микросервис без контейнеризации

```bash
dotnet new dailymesh-service -n DailyMesh.Tasks --useDockerfile false --useDockerCompose false
```

### Микросервис без GitHub Actions

```bash
dotnet new dailymesh-service -n DailyMesh.Documents --useGitHubActions false
```

### Минимальная конфигурация

```bash
dotnet new dailymesh-service -n DailyMesh.Minimal --useKafka false --useRedis false --useOutbox false --useInbox false --useTelemetry false --useHttpResilience false --useDockerfile false --useDockerCompose false --useGitHubActions false
```

В результате создаётся базовый REST API с PostgreSQL, EF Core, Dapper, логированием, Swagger и модульными тестами.

---

## Конфигурация приложения

Конфигурация осуществляется стандартными средствами ASP.NET Core.

Поддерживаются:

- `appsettings.json`.
- `appsettings.Development.json`.
- Переменные окружения.
- .NET User Secrets.
- Аргументы командной строки.
- Дополнительные Configuration Providers.

### Секции конфигурации

| Секция | Назначение |
|---|---|
| `Application` | Настройки приложения |
| `ConnectionStrings` | Подключения к базам данных |
| `Serilog` | Структурированное логирование |
| `Kafka` | Настройки обмена сообщениями |
| `Outbox` | Настройки фоновой публикации событий |
| `Redis` | Настройки кэширования |
| `Jwt` | Настройки JWT, если сохранены в проекте |
| `Telemetry` | Настройки OpenTelemetry |
| `HttpResilience` | Устойчивость HTTP-запросов |

Наличие необязательных секций зависит от выбранных параметров генерации.

### Переменные окружения

Для переопределения вложенных настроек используется двойное подчёркивание:

```text
ConnectionStrings__DefaultConnection
Kafka__BootstrapServers
Redis__ConnectionString
Telemetry__Endpoint
Outbox__Enabled
```

Не рекомендуется хранить пароли, токены и другие секреты непосредственно в репозитории.

---

## Работа с базой данных

В качестве основной СУБД используется PostgreSQL.

Шаблон поддерживает два способа взаимодействия с базой данных.

### Entity Framework Core

Используется для:

- CRUD-операций.
- Работы с доменными сущностями.
- Change Tracking.
- Управления транзакциями.
- Миграций.
- Transactional Outbox.
- Transactional Inbox.

### Dapper

Используется для:

- Выполнения SQL-запросов.
- Оптимизированных операций чтения.
- Сложных выборок.
- Проекций данных.
- Сценариев, требующих непосредственного контроля над SQL.

### Npgsql

Управление подключениями осуществляется через Npgsql.

Общий `NpgsqlDataSource` используется инфраструктурой приложения для работы с PostgreSQL.

Для получения подключений предусмотрена абстракция `IDbConnectionFactory`.

### Строка подключения

Пример конфигурации для локального запуска:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=microservice_db;Username=postgres;Password=postgres"
  }
}
```

При запуске через Docker Compose строка подключения передаётся через переменные окружения.

### Миграции

Шаблон намеренно не содержит готовых миграций.

Каждый микросервис самостоятельно определяет собственную модель данных и управляет её жизненным циклом.

Установка EF Core CLI:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Для выполнения миграций проект также должен содержать совместимую зависимость `Microsoft.EntityFrameworkCore.Design`.

Создание первоначальной миграции:

```bash
dotnet ef migrations add InitialCreate --project src/DailyMesh.Shopping.Api
```

Применение миграции:

```bash
dotnet ef database update --project src/DailyMesh.Shopping.Api
```

Удаление последней неприменённой миграции:

```bash
dotnet ef migrations remove --project src/DailyMesh.Shopping.Api
```

Перед выполнением команд необходимо настроить строку подключения.

При включённых Outbox и Inbox соответствующие сущности должны быть включены в модель EF Core и первоначальную миграцию.

---

## Обмен сообщениями

Для асинхронного взаимодействия используется Apache Kafka.

Инфраструктура включает:

- Kafka Producer.
- Generic Kafka Consumer.
- Generic Message Handler.
- JSON-сериализацию.
- Ручное подтверждение offset.
- Retry Policy.
- Dead Letter Topic.
- Transactional Outbox.
- Transactional Inbox.

### Kafka Producer

Публикация сообщений выполняется через абстракцию `IKafkaProducer`.

Producer поддерживает:

- Асинхронную публикацию.
- Указание topic.
- Указание message key.
- JSON-сериализацию.
- CancellationToken.
- Подтверждение записи брокерами.
- Идемпотентную публикацию на уровне Kafka Producer.

Пример использования:

```csharp
await kafkaProducer.ProduceAsync(
    "shopping.item.created",
    itemId.ToString(),
    message,
    cancellationToken);
```

### Kafka Consumer

Consumer реализован в виде универсального фонового сервиса.

Обработка делегируется конкретному обработчику:

```csharp
IKafkaMessageHandler<TMessage>
```

Каждый Consumer имеет собственную конфигурацию.

| Параметр | Назначение |
|---|---|
| `Topic` | Исходный topic |
| `GroupId` | Consumer Group |
| `DeadLetterTopic` | Topic для необработанных сообщений |
| `MaxRetryAttempts` | Максимальное количество повторных попыток |
| `RetryDelayMs` | Начальная задержка между попытками |
| `MaxPollIntervalMs` | Максимальный интервал между вызовами Consume |

Пример конфигурации:

```json
{
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "ClientId": "shopping-service",
    "MessageTimeoutMs": 10000,
    "Consumers": {
      "ShoppingItemCreated": {
        "Topic": "shopping.item.created",
        "GroupId": "shopping-service",
        "DeadLetterTopic": "shopping.item.created.dlt",
        "MaxRetryAttempts": 3,
        "RetryDelayMs": 1000,
        "MaxPollIntervalMs": 300000
      }
    }
  }
}
```

Пример регистрации:

```csharp
services.AddKafkaConsumer<
    ShoppingItemCreated,
    ShoppingItemCreatedHandler>(
        configuration,
        "ShoppingItemCreated");
```

Конкретные сообщения и обработчики реализуются непосредственно в создаваемом микросервисе.

Шаблон не регистрирует бизнес-специфичные Consumers автоматически.

### Retry Policy

Повторная обработка сообщений реализована через Polly Resilience Pipeline.

Поддерживаются:

- Настраиваемое количество попыток.
- Экспоненциальное увеличение задержки.
- Jitter.
- Логирование повторных попыток.

Ошибки отмены операции и ошибки десериализации исключаются из политики повторных попыток.

### Dead Letter Topic

Если сообщение не удалось обработать после исчерпания допустимого количества попыток, оно направляется в Dead Letter Topic.

```mermaid
flowchart TD
    Kafka[Kafka Topic] --> Consumer[Kafka Consumer]
    Consumer --> Handler[Message Handler]
    Handler --> Result{Success?}
    Result -->|Yes| Commit[Commit Offset]
    Result -->|No| Retry{Retries available?}
    Retry -->|Yes| Handler
    Retry -->|No| DLT[Dead Letter Topic]
    DLT --> Commit
```

Сообщение DLT содержит:

- Исходный topic.
- Consumer Group.
- Message Key.
- Исходный payload.
- Partition.
- Offset.
- Тип исключения.
- Время возникновения ошибки.

Offset подтверждается после успешной обработки сообщения либо успешной публикации в DLT.

---

## Transactional Outbox

Transactional Outbox предназначен для согласованного сохранения бизнес-данных и событий, которые должны быть опубликованы в Kafka.

```mermaid
sequenceDiagram
    participant App as Application
    participant DB as PostgreSQL
    participant Worker as Outbox Processor
    participant Kafka as Apache Kafka

    App->>DB: Save business data
    App->>DB: Save outbox message
    App->>DB: Commit transaction
    Worker->>DB: Read pending messages
    Worker->>Kafka: Publish message
    Kafka-->>Worker: Acknowledgement
    Worker->>DB: Mark message as processed
```

Бизнес-данные и Outbox-сообщение должны сохраняться в рамках одной транзакции базы данных.

Для добавления событий используется `IOutboxService`.

Фоновый обработчик периодически получает неопубликованные сообщения и отправляет их в Kafka.

### Конфигурация

```json
{
  "Outbox": {
    "Enabled": false,
    "BatchSize": 50,
    "PollingIntervalSeconds": 5
  }
}
```

| Параметр | Назначение |
|---|---|
| `Enabled` | Включение фонового обработчика |
| `BatchSize` | Максимальный размер обрабатываемой пачки |
| `PollingIntervalSeconds` | Интервал опроса базы данных |

По умолчанию фоновый обработчик отключён, поскольку шаблон не содержит готовых миграций.

После создания соответствующих таблиц установите `Enabled` в `true`.

Transactional Outbox обеспечивает публикацию с семантикой at-least-once при доступности инфраструктуры и продолжении повторных попыток.

Повторная доставка сообщений возможна.

---

## Transactional Inbox

Transactional Inbox предназначен для дедупликации входящих сообщений.

```mermaid
flowchart TD
    Kafka[Kafka Message] --> Transaction[Begin Database Transaction]
    Transaction --> Inbox[Register Message ID]
    Inbox --> Duplicate{Already processed?}
    Duplicate -->|Yes| Commit[Commit Transaction]
    Duplicate -->|No| Handler[Execute Business Handler]
    Handler --> Save[Save Changes]
    Save --> Commit
    Commit --> Offset[Commit Kafka Offset]
```

Идентификатор сообщения регистрируется в базе данных вместе с идентификатором Consumer Group.

Регистрация сообщения и выполнение бизнес-логики осуществляются в рамках одной транзакции.

При повторном получении уже обработанного сообщения бизнес-обработчик не вызывается повторно.

Дедупликация применяется к сообщениям, содержащим поддерживаемый заголовок `message-id`.

При отключении Inbox ответственность за идемпотентность обработки переходит к конкретному бизнес-обработчику.

---

## Кэширование

Для кэширования используется HybridCache совместно с Redis.

```mermaid
flowchart TD
    App[Application] --> L1[L1 Cache - Local Memory]
    L1 -->|Cache Miss| L2[L2 Cache - Redis]
    L2 -->|Cache Miss| Source[(Data Source)]
```

### L1 Cache

Локальный кэш экземпляра приложения.

Обеспечивает быстрый доступ к часто используемым данным без дополнительных сетевых запросов.

### L2 Cache

Распределённый кэш на базе Redis.

Позволяет нескольким экземплярам приложения использовать общий набор кэшированных данных.

### Конфигурация

```json
{
  "Redis": {
    "ConnectionString": "localhost:6379",
    "InstanceName": "microservice-template:",
    "ExpirationSeconds": 300,
    "LocalExpirationSeconds": 60
  }
}
```

| Параметр | Назначение |
|---|---|
| `ConnectionString` | Адрес Redis |
| `InstanceName` | Префикс ключей приложения |
| `ExpirationSeconds` | Время жизни распределённого кэша |
| `LocalExpirationSeconds` | Время жизни локального кэша |

Для работы с кэшированием используется стандартная абстракция `HybridCache`.

При отключении Redis соответствующая инфраструктура исключается из проекта.

---

## HTTP Resilience

Для повышения устойчивости исходящих HTTP-запросов используется Microsoft.Extensions.Http.Resilience на базе Polly.

### Поддерживаемые механизмы

| Механизм | Назначение |
|---|---|
| Retry | Повторное выполнение временно неуспешных запросов |
| Exponential Backoff | Увеличение задержки между попытками |
| Jitter | Снижение риска одновременных повторных запросов |
| Attempt Timeout | Ограничение времени отдельной попытки |
| Total Timeout | Ограничение общего времени запроса |
| Circuit Breaker | Временное прекращение запросов к нестабильному сервису |

### Конфигурация

```json
{
  "HttpResilience": {
    "MaxRetryAttempts": 3,
    "RetryDelayMilliseconds": 500,
    "AttemptTimeoutSeconds": 5,
    "TotalTimeoutSeconds": 30,
    "FailureRatio": 0.5,
    "MinimumThroughput": 10,
    "SamplingDurationSeconds": 30,
    "BreakDurationSeconds": 15
  }
}
```

| Параметр | Назначение |
|---|---|
| `MaxRetryAttempts` | Максимальное количество повторных попыток |
| `RetryDelayMilliseconds` | Начальная задержка между попытками |
| `AttemptTimeoutSeconds` | Таймаут отдельной попытки |
| `TotalTimeoutSeconds` | Общий таймаут операции |
| `FailureRatio` | Допустимая доля ошибок |
| `MinimumThroughput` | Минимальное количество запросов для оценки ошибок |
| `SamplingDurationSeconds` | Интервал оценки состояния |
| `BreakDurationSeconds` | Продолжительность размыкания Circuit Breaker |

Политики применяются к HTTP-клиентам, создаваемым через `IHttpClientFactory`.

Повторные попытки для небезопасных HTTP-методов ограничены для предотвращения непреднамеренного повторного выполнения операций.

При отключении HTTP Resilience стандартная инфраструктура HttpClient остаётся доступной.

---

## Observability

Шаблон предоставляет инструменты наблюдаемости за состоянием приложения.

### Structured Logging

Для логирования используется Serilog.

Поддерживаются:

- Структурированные сообщения.
- Уровни логирования.
- Логирование HTTP-запросов.
- Логирование исключений.
- Корреляция логов по Trace ID при наличии активной трассировки.

### Distributed Tracing

OpenTelemetry используется для сбора распределённых трассировок.

Инструментирование включает:

- ASP.NET Core.
- Исходящие HTTP-запросы.
- Операции PostgreSQL через Npgsql.
- Пользовательские Activity Sources.

### Metrics

Поддерживается сбор метрик:

- HTTP-запросов.
- Времени выполнения операций.
- Ошибок.
- Runtime .NET.
- Операций базы данных.

### Aspire Dashboard

Для локального просмотра телеметрии используется Aspire Dashboard.

При стандартной конфигурации:

```text
http://localhost:18888
```

Телеметрия передаётся через OTLP.

### Конфигурация

```json
{
  "Telemetry": {
    "Enabled": true,
    "ServiceName": "microservice-template",
    "ServiceVersion": "0.0.1",
    "Endpoint": "http://localhost:4317",
    "SamplingRatio": 1.0
  }
}
```

| Параметр | Назначение |
|---|---|
| `Enabled` | Включение телеметрии |
| `ServiceName` | Имя сервиса |
| `ServiceVersion` | Версия сервиса |
| `Endpoint` | Адрес OTLP Receiver |
| `SamplingRatio` | Доля записываемых трассировок |

Aspire Dashboard предназначен прежде всего для локальной разработки.

В production-окружении телеметрия может направляться во внешнюю систему наблюдаемости через совместимый OTLP endpoint.

---

## Health Checks

Шаблон содержит два стандартных endpoint для проверки состояния приложения.

| Endpoint | Назначение |
|---|---|
| `/health/live` | Проверка работоспособности процесса |
| `/health/ready` | Проверка готовности приложения |

### Liveness

Проверяет доступность процесса приложения без обращения к внешней инфраструктуре.

### Readiness

Проверяет доступность зарегистрированных инфраструктурных компонентов:

- PostgreSQL.
- Redis, если включён.
- Kafka, если включена.

При отключении компонента соответствующая проверка исключается.

Health Checks могут использоваться системами мониторинга, балансировщиками нагрузки и оркестраторами контейнеров.

Пример проверки:

```bash
curl http://localhost:8080/health/live

curl http://localhost:8080/health/ready
```

---

## Обработка исключений

Шаблон содержит централизованный механизм обработки исключений на базе ASP.NET Core Exception Handler и Problem Details.

Поддерживаются типовые категории ошибок:

| HTTP Status | Назначение |
|---|---|
| 400 Bad Request | Некорректный запрос |
| 404 Not Found | Запрашиваемый ресурс не найден |
| 409 Conflict | Конфликт состояния ресурса |
| 500 Internal Server Error | Необработанная ошибка приложения |

Механизм позволяет централизованно преобразовывать исключения в HTTP-ответы и уменьшает необходимость дублирования обработки ошибок в отдельных Endpoint.

---

## Authentication и Authorization

Шаблон содержит базовую инфраструктуру ASP.NET Core Authentication и Authorization.

Конкретный Authentication Provider определяется непосредственно в создаваемом микросервисе.

Возможные варианты интеграции:

- JWT Bearer Authentication.
- OAuth 2.0.
- OpenID Connect.
- Внешний Identity Provider.
- Собственный Authentication Service.

Для публичных Endpoint необходимо явно разрешать анонимный доступ.

Шаблон не предоставляет готовый Identity Provider и не выполняет самостоятельную выдачу токенов.

Для защищённых Endpoint необходимо дополнительно настроить схему аутентификации и политики авторизации.

---

## Docker

Шаблон поддерживает контейнеризацию приложения и локальной инфраструктуры.

### Dockerfile

Используется multi-stage build.

```mermaid
flowchart TD
    SDK[.NET SDK Image] --> Restore[Restore Dependencies]
    Restore --> Publish[Publish Application]
    Publish --> Runtime[ASP.NET Runtime Image]
    Runtime --> Container[Application Container]
```

Базовые образы:

```text
mcr.microsoft.com/dotnet/sdk:10.0
mcr.microsoft.com/dotnet/aspnet:10.0
```

Приложение запускается от непривилегированного пользователя.

### Docker Compose

Docker Compose предназначен для запуска локального окружения разработки.

В зависимости от выбранной конфигурации могут быть доступны следующие сервисы:

| Сервис | Образ | Внутренний порт |
|---|---|---|
| API | Собственный Docker-образ | 8080 |
| PostgreSQL | postgres:17 | 5432 |
| Redis | redis:7.4-alpine | 6379 |
| Kafka | apache/kafka:4.1.0 | 29092 / 9092 |
| Dashboard | aspire-dashboard:9.0 | 18888 |
| OTLP Receiver | Aspire Dashboard | 18889 |

### Контейнерная инфраструктура

```mermaid
flowchart TD
    Host[Host Machine] --> API[API Container]
    Host --> Dashboard[Aspire Dashboard]

    subgraph Network[Docker Network]
        API --> PostgreSQL[(PostgreSQL)]
        API --> Redis[(Redis)]
        API --> Kafka[Kafka Broker]
        API -.-> Dashboard
    end

    PostgreSQL --> PGVolume[(postgres-data)]
    Redis --> RedisVolume[(redis-data)]
    Kafka --> KafkaVolume[(kafka-data)]
```

Для хранения данных используются Docker Volumes.

### Подготовка окружения

Создайте файл `.env` на основе `.env.example`.

Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

Linux / macOS:

```bash
cp .env.example .env
```

Пример содержимого:

```dotenv
COMPOSE_PROJECT_NAME=microservice-template

API_PORT=8080

POSTGRES_DB=microservice_db
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_PORT=5432

REDIS_PORT=6379
KAFKA_PORT=9092

DASHBOARD_PORT=18888
OTLP_PORT=4317
```

Фактический набор переменных зависит от параметров генерации.

Файл `.env` исключён из системы контроля версий.

### Запуск только инфраструктуры

```bash
docker compose up -d
```

Приложение можно запускать отдельно через IDE или командную строку:

```bash
dotnet run --project src/DailyMesh.Shopping.Api
```

При локальном запуске необходимо предварительно настроить подключения к инфраструктуре.

### Запуск полного окружения

```bash
docker compose --profile full up -d --build
```

### Основные команды Docker Compose

| Команда | Назначение |
|---|---|
| `docker compose up -d` | Запуск инфраструктуры |
| `docker compose --profile full up -d --build` | Запуск полного окружения |
| `docker compose --profile full config` | Проверка конфигурации |
| `docker compose ps` | Просмотр запущенных контейнеров |
| `docker compose logs -f` | Просмотр логов |
| `docker compose logs -f api` | Просмотр логов приложения |
| `docker compose restart api` | Перезапуск приложения |
| `docker compose --profile full down` | Остановка окружения |

Пересборка только приложения:

```bash
docker compose up -d --no-deps --build api
```

Пересоздание контейнера после изменения конфигурации:

```bash
docker compose up -d --no-deps --force-recreate api
```

Полное удаление окружения вместе с данными:

```bash
docker compose --profile full down -v
```

> **Warning:** параметр `-v` удаляет связанные Docker Volumes, включая данные PostgreSQL, Redis и Kafka.

### Адреса сервисов

| Сервис | Адрес на хосте | Адрес внутри Docker Network |
|---|---|---|
| API | localhost:8080 | api:8080 |
| PostgreSQL | localhost:5432 | postgres:5432 |
| Redis | localhost:6379 | redis:6379 |
| Kafka | localhost:9092 | kafka:29092 |
| Dashboard | localhost:18888 | dashboard:18888 |
| OTLP | localhost:4317 | dashboard:18889 |

Внешние порты могут изменяться через параметры генерации или файл `.env`.

Swagger доступен при соответствующей конфигурации окружения приложения.

---

## CI/CD

[![CI/CD](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/actions/workflows/ci.yml/badge.svg)](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/actions/workflows/ci.yml)

Шаблон содержит готовый GitHub Actions workflow.

Расположение:

```text
.github/workflows/ci.yml
```

Workflow выполняется при:

- Push в ветку `main`.
- Push в ветку `dev`.
- Pull Request в ветку `main`.
- Pull Request в ветку `dev`.
- Ручном запуске через Workflow Dispatch.

### Continuous Integration

```mermaid
flowchart TD
    Trigger[Push / Pull Request / Manual] --> Checkout[Checkout Repository]
    Checkout --> SDK[Setup .NET SDK]
    SDK --> Restore[Restore Dependencies]
    Restore --> Build[Build Solution]
    Build --> Tests[Run Tests]
    Tests --> Result{Success?}
    Result -->|No| Failed[Pipeline Failed]
    Result -->|Yes| Docker[Docker Build]
```

При возникновении ошибки сборки или тестирования последующий этап сборки Docker-образа не выполняется.

### Continuous Delivery

После успешной сборки и тестирования выполняется сборка Docker-образа.

```mermaid
flowchart TD
    CI[Build and Test] --> Docker[Docker Build]
    Docker --> Branch{Push to main?}
    Branch -->|Yes| GHCR[Publish to GHCR]
    Branch -->|No| Finish[Build Verification Only]
```

Публикация выполняется только при push в ветку `main`.

В качестве Container Registry используется GitHub Container Registry.

Адрес образа исходного шаблона:

```text
ghcr.io/amadeeeus/dailymesh-microservice-template
```

Формируемые теги:

- `latest`.
- `sha-<commit-sha>`.

Для сгенерированных микросервисов имя Docker-образа определяется автоматически на основе имени GitHub-репозитория.

### Получение Docker-образа

Если образ опубликован и доступен публично:

```bash
docker pull ghcr.io/amadeeeus/dailymesh-microservice-template:latest
```

Для получения приватного образа необходимо предварительно авторизоваться в GHCR с соответствующими разрешениями.

### Continuous Deployment

Автоматическое развёртывание приложения на целевом сервере не входит в базовый шаблон.

Deployment определяется отдельно для каждого микросервиса или продукта.

Возможные варианты:

- Docker Compose.
- Kubernetes.
- Облачные платформы.
- Выделенные серверы.
- Другие системы оркестрации.

При отключении Dockerfile этап Docker Build and Publish исключается из workflow.

При отключении GitHub Actions workflow полностью исключается из проекта.

---

## Тестирование

Для модульного тестирования используются xUnit и Moq.

Запуск всех тестов:

```bash
dotnet test
```

Запуск тестов в Release-конфигурации:

```bash
dotnet test --configuration Release
```

Запуск тестов без повторной сборки:

```bash
dotnet test --no-build
```

Сборка приложения:

```bash
dotnet build --configuration Release
```

Рекомендуется группировать тесты в соответствии с функциональными модулями приложения.

Интеграционные тесты, требующие PostgreSQL, Kafka или Redis, могут добавляться непосредственно в создаваемый микросервис.

---

## Механизм генерации шаблона

Конфигурация шаблона располагается в файле:

```text
.template.config/template.json
```

Для генерации используется стандартный .NET Template Engine.

### Symbols

Определяют параметры генерации, значения по умолчанию и правила замены содержимого.

### Sources

Определяют набор файлов, участвующих в генерации проекта.

### Modifiers

Используются для условного исключения файлов и директорий в зависимости от выбранных параметров.

### Conditional Directives

Используются для условной обработки содержимого исходных файлов, NuGet-зависимостей, JSON и YAML-конфигураций.

Пример:

```csharp
//#if (useKafka)
services.AddKafka(configuration);
//#endif
```

### Special Custom Operations

Определяют дополнительные правила обработки нестандартных форматов файлов, включая `.env.example`.

### Source Name

Используется для автоматического переименования проекта, пространств имён и связанных файлов.

Исходное имя:

```text
DailyMesh.ServiceTemplate
```

Пример генерации:

```bash
dotnet new dailymesh-service -n DailyMesh.Shopping
```

Результат:

```text
DailyMesh.Shopping
DailyMesh.Shopping.Api
```

Сгенерированный проект является самостоятельным приложением и не требует наличия исходного шаблона для дальнейшей разработки.

---

## Обновление и удаление шаблона

### Обновление исходного репозитория

```bash
git pull
```

### Переустановка шаблона

Из корневой директории репозитория:

```bash
dotnet new install . --force
```

Обновление установленного шаблона не изменяет ранее сгенерированные проекты.

### Просмотр установленных шаблонов

```bash
dotnet new list
```

### Просмотр параметров

```bash
dotnet new dailymesh-service --help
```

### Предварительный просмотр генерации

```bash
dotnet new dailymesh-service -n DailyMesh.Example --dry-run
```

### Просмотр установленных пакетов шаблонов

```bash
dotnet new uninstall
```

### Удаление шаблона

Используйте идентификатор пакета или путь установки, указанный в выводе команды `dotnet new uninstall`.

```bash
dotnet new uninstall <template-package-or-path>
```

---

## Ограничения и рекомендации

DailyMesh Microservice Template предоставляет инфраструктурную основу, но не является готовым production-приложением.

Перед развёртыванием необходимо учитывать следующие особенности:

- Каждый микросервис самостоятельно управляет миграциями базы данных.
- Outbox необходимо активировать после создания соответствующих таблиц.
- Обработка сообщений предполагает возможность повторной доставки.
- Transactional Inbox не гарантирует идемпотентность операций за пределами транзакции базы данных.
- При совместном использовании EF Core и Dapper необходимо явно обеспечивать общую транзакцию для атомарных операций.
- Текущая реализация Outbox требует дополнительной координации при одновременной работе нескольких экземпляров фонового обработчика.
- Локальные экземпляры HybridCache могут временно содержать устаревшие данные.
- Kafka в Docker Compose использует один брокер и предназначена для локальной разработки.
- Конфигурация Docker Compose не предназначена для непосредственного использования в production.
- Секреты и учётные данные должны передаваться через защищённые Configuration Providers.
- Authentication Provider и политики авторизации определяются конкретным микросервисом.
- Распределённая трассировка Kafka-сообщений требует дополнительной настройки.
- CI/CD не включает автоматическое развёртывание на целевой сервер.
- Не все возможные комбинации параметров генерации покрыты автоматизированными тестами.

Требования к безопасности, отказоустойчивости, масштабированию и резервному копированию определяются непосредственно при разработке конкретного микросервиса.

---

## Roadmap

### Core Infrastructure

- [x] .NET 10.
- [x] Vertical Slice Architecture.
- [x] FastEndpoints.
- [x] Swagger и OpenAPI.
- [x] PostgreSQL.
- [x] Entity Framework Core.
- [x] Dapper.
- [x] FluentValidation.
- [x] AutoMapper.
- [x] Global Exception Handling.

### Messaging

- [x] Kafka Producer.
- [x] Generic Kafka Consumer.
- [x] Retry Policy.
- [x] Dead Letter Topic.
- [x] Transactional Outbox.
- [x] Transactional Inbox.
- [ ] Конкурентная обработка Outbox несколькими экземплярами.
- [ ] Очистка обработанных Outbox и Inbox сообщений.
- [ ] Распределённая трассировка Kafka-сообщений.

### Infrastructure

- [x] Redis.
- [x] HybridCache.
- [x] HTTP Resilience.
- [x] Serilog.
- [x] OpenTelemetry.
- [x] Aspire Dashboard.
- [x] Health Checks.

### DevOps

- [x] Dockerfile.
- [x] Docker Compose.
- [x] GitHub Actions.
- [x] GitHub Container Registry.

### Template Engine

- [x] .NET Template Engine.
- [x] Параметризация имён.
- [x] Параметризация сетевых портов.
- [x] Условная генерация инфраструктуры.
- [x] Условное исключение NuGet-зависимостей.
- [x] Условная генерация Docker-конфигурации.
- [x] Условная генерация CI/CD.
- [ ] Автоматизированное тестирование комбинаций параметров.
- [ ] Публикация шаблона в NuGet.
- [ ] Расширение набора интеграционных тестов.
- [ ] Дополнительные примеры использования.

---

## Contributing

Предложения по улучшению проекта, сообщения об ошибках и Pull Requests приветствуются.

### Сообщение об ошибке

Создайте [GitHub Issue](https://github.com/Amadeeeus/DailyMesh-Microservice-Template/issues).

При описании ошибки рекомендуется указать:

- Версию .NET SDK.
- Операционную систему.
- Команду генерации проекта.
- Использованные параметры шаблона.
- Ожидаемое поведение.
- Фактическое поведение.
- Сообщения об ошибках.

### Внесение изменений

1. Создайте Fork репозитория.
2. Создайте отдельную ветку.
3. Внесите необходимые изменения.
4. Проверьте сборку и тесты.
5. Проверьте генерацию проекта.
6. Создайте Pull Request.

При добавлении инфраструктурного компонента необходимо учитывать его совместимость с существующей архитектурой, условной генерацией, контейнерной инфраструктурой и другими параметрами шаблона.

---

## License

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

Проект распространяется под лицензией **MIT License**.

Лицензия разрешает:

- Коммерческое использование.
- Использование в личных проектах.
- Модификацию исходного кода.
- Распространение.
- Создание закрытых производных продуктов.

При распространении копий или существенных частей исходного программного обеспечения необходимо сохранять уведомление об авторских правах и текст лицензии.

Использование шаблона не требует публикации исходного кода собственной бизнес-логики.

Полный текст лицензии доступен в файле [LICENSE](LICENSE).

Copyright © 2026 Pavel Kravchenko.

---

## Author

**Pavel Kravchenko**

.NET Backend Developer

[![GitHub](https://img.shields.io/badge/GitHub-Amadeeeus-181717?logo=github)](https://github.com/Amadeeeus)

**Project:** [DailyMesh Microservice Template](https://github.com/Amadeeeus/DailyMesh-Microservice-Template)

---

If you find this project useful, consider giving it a star on GitHub.

**DailyMesh Microservice Template**

*Reusable infrastructure for modern .NET microservices.*

*Build services, not boilerplate.*