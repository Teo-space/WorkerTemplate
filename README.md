### Шаблон для создания решения Visual Studio по чистой архитектуре.

***

### Описание проектов и слоев

### WorkerTemplate.Worker - основное приложение

### Core - ядро приложения
* WorkerTemplate.Core.Domain - Домен приложения. Содержит: Models, Enums, Consts, Rules, ErrorMessages
* WorkerTemplate.Core.Interfaces - Содержит: Интерфейсы (сервисов, репозиториев, внешних сервисов), настройки, паттерн ParameterObject, внутренние модели
* WorkerTemplate.Core.Services - Содержит сервисы с бизнес-логикой, расширения, мапперы, хелперы.
* WorkerTemplate.Core.BackgroundServices - фоновые сервисы

### Infrastructure - слой для взаимодействия с внешними зависимостями (такими как БД)
* WorkerTemplate.Infrastructure.Persistence - слой взаимодействия с базами данных
* WorkerTemplate.Infrastructure.Services - слой для взаимодействия с внешними сервисами (HTTP, GRPS, PUSH, EMAIL, Brokers)

### Tests - различные тесты
* WorkerTemplate.Tests.Unit - юнит тесты сервисов
* WorkerTemplate.Tests.Integration - интеграционные тесты. Например проверка что конфигурация EF Core корректна к реальной БД
* WorkerTemplate.Tests.Infrastructure.Persistence тесты слоя доступа к БД

