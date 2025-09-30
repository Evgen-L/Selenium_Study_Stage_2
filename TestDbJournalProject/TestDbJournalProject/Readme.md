# База данных (Задача № 14775)

Проект автоматизированного тестирования работы с MySQL БД(union_reporting) с использованием библиотеки MySql.Data.

## Описание

## Тесты покрывают ключевые сценарии при работе с union_reporting и её таблицами test, session, project, author:

- Запись новых данных  
- Обновление данных
- Удаление данных
- Чтение данны

## Структура проекта
/TestDbJournalProject
├── 📂 Core
│   ├── 📂 Models
│   │   ├── AuthorInfo.cs
│   │   ├── Config.cs
│   │   ├── DatabaseInfo.cs
│   │   ├── DatabaseInfoProjectInfo.cs
│   │   ├── SessionSettings.cs
│   │   ├── TestDataPath.cs
│   ├── 📂 Tests
│   │   └── BaseTest.cs
│   ├── 📂 Utils
│   │   ├── MockTestRunner.cs
│   │   ├── TestRecorder.cs
│   ├── ConfigManager.cs
│   ├── DatabaseProvider.cs
│   ├── GenericDbRepository.cs
├── 📂 Log
├── 📂 ProjectUnionReporting
│   ├── 📂 Models
│   │   │    📂 TestData
│   │   │    ├── DbTestData.cs
│   │   │    └── StatusIds.cs
│   │   ├── Author.cs
│   │   ├── Project.cs
│   │   ├── Session.cs
│   │   └── Test.cs
│   ├── 📂 Repositories
│   │   ├── AuthorRepository.cs
│   │   ├── ProjectRepository.cs
│   │   ├── SessionRepository.cs
│   │   └── TestRepository.cs
│   ├── 📂 Tests
│   │   ├── JsonPlaceholderApiClient.cs
│   │   └── MockRunnerTest.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│   │   ├── config.json
│   │   ├── jsonPlaceholder-testdata.json
│   │   └── db-testdata.json
│   └── 📂 References
│       └── TestCommon.dll
└── README.md    

## TestCommon.dll
- Содержит в себе классы для выполнения тестов из Задания Rest API, которое можно посмотреть перейдя на ветку "rest_api" в репозитории по ссылке: https://github.com/tquality-education/e.liakishev.git
/TestCommon
├── 📂 Core
│   ├── 📂 Repositories
│   │   └── BaseApiClient.cs
│   ├── 📂 Tests
│   │   └── BaseApiTest.cs
│   ├── 📂 Utils
│   │   ├── EndPointsUtility.cs
│   │   ├── JsonHelper.cs
│   │   ├── ProjectPathsUtility.cs
│   │   └── RandomUtility.cs
│   └── Singleton.cs
├── 📂 ProjectJsonPlaceholder
│   ├── 📂 Models
│   │   │    📂 TestData
│   │   │    ├── PostData.cs
│   │   │    ├── TestData.cs
│   │   │    ├── UserData.cs
│   │   │    └── JsonResponseDefaults.cs
│   │   ├── Address.cs
│   │   ├── Company.cs
│   │   ├── Geo.cs
│   │   ├── Post.cs
│   │   ├── User.cs
│   ├── 📂 Repositories
│   │   └── JsonPlaceholderApiClient.cs


## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education/e.liakishev.git
Перейдите в ветку **"db_journal"**
Откройте проект в JetBrains Rider.

Установите NuGet пакеты:
- RestSharp
- Aquality.Selenium
- MySQL.Data

Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

## Перед запуском тестов
Настройте config.json, db-testdata.json, jsonPlaceholder-testdata.json

### config.json

#### Подключение к БД
Для работы с Базой Данных union-reporting необходимо задать конфигурацию подключения для ключа "connection" в DataBaseInfo сессионных настроек.
Пример для локального взаимодействия с БД: 
"connection": "Server=localhost;Database=union_reporting;Uid=root;Pwd=MySQL;"
Вместо **localhost**, **union_reporting**, **root**, **MySQL** можно подставить свои параметры.

#### Пользователь системы
Также в разделе AuthorInfo необходимо указать свои данные(см. ключи name, login, email) пользователя данной системой.

Обратите внимание на то, что при клонировании репозитория по умолчанию для этих ключей заданы пустые строки и для работы необходимо **самостоятельно** поставить значения. Без них проведение тестов будет невозможным. 

## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider