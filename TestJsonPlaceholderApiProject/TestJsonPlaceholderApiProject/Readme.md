# REST API (GET/POST) (Задача № 14727)

Проект автоматизированного тестирования JSONPlaceholder API с использованием библиотеки RestSharp.

## Описание

## Тесты покрывают ключевые сценарии JSONPlaceholder API:

- Получения списка постов
- Получение поста с определенным id
- Создание нового поста
- Получения списка пользователей
- Получение пользователя с определенным id

## Структура проекта
/TestjsonPlaceholderApiProject
├── 📂 Core
│   ├── 📂 Models
│   │   ├── Config.cs
│   │   ├── SessionSettings.cs
│   ├── 📂 Repositories
│   │   └── BaseApiClient.cs
│   ├── 📂 Tests
│   │   └── BaseApiTest.cs
│   ├── 📂 Utils
│   │   ├── JsonHelper.cs
│   │   ├── ProjectPathsUtility.cs
│   │   ├── RandomUtility.cs
│   ├── ConfigManager.cs
│   ├── Singleton.cs
├── 📂 Log
├── 📂 ProjectJsonPlaceholder
│   ├── 📂 Models
│   │   │    📂 TestData
│   │   │    ├── PostData.cs
│   │   │    ├── TestData.cs
│   │   │    ├── UserData.cs
│   │   │    └── TimerSettings.cs
│   │   ├── Address.cs
│   │   ├── Company.cs
│   │   ├── Geo.cs
│   │   ├── Post.cs
│   │   ├── User.cs
│   ├── 📂 Repositories
│   │   ├── JsonPlaceholderApiClient.cs
│   ├── 📂 Tests
│   │   ├── JsonPlaceholderApiClient.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│       ├── config.json
│       └── testdata.json
└── README.md    

## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education/e.liakishev.git
Откройте проект в JetBrains Rider.

Установите NuGet пакеты:
- RestSharp
- Aquality.Selenium

Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

## Перед запуском тестов
Настройте config.json, testdata.json

## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider