# Union Reporting UI + API (Вариант №2)

Проект автоматизированного тестирования развернутого через докер ресурса Union Reporting Web и Union Reporting API.

## Описание

## Тесты покрывают ключевые сценарии при работе с Union Reporting:

- Создание нового проекта через UI
- Получение токена по номеру варианта  
- Отправка токена через куки
- Получение записей тестов проекта из Базы Данных посредством API
- Получение записей тестов из веб приложения
- Создание новоых записей тестов посредством API

## Используемые технологии:

- NUnit
- Aquality.Selenium
- RestSharp

## Структура проекта
/UnionReportingWebTestProject
├── 📂 Core
│   ├── 📂 Models
│   │   ├── Config.cs
│   │   ├── CookiesData.cs
│   │   ├── SessionSettings.cs
│   │   └── TestDataPath.cs
│   ├── 📂 Repositories
│   │   └── BaseApiClient.cs
│   ├── 📂 Tests
│   │   └── BaseTest.cs
│   ├── 📂 Utils
│   │   ├── CookiesUtility.cs
│   │   ├── EndPointsUtility.cs
│   │   ├── HomeLinkUtility.cs
│   │   ├── JsonHelper.cs
│   │   ├── LogsUtility.cs
│   │   ├── ProjectPathUtility.cs
│   │   ├── TestStatusUtility.cs
│   │   └── TimeUtil.cs
│   ├── ConfigManager.cs
│   └── Singleton.cs
├── 📂 Log <- В эту папку записываются все логи
├── 📂 ProjectUnionReportingWeb
│   ├── 📂 Data
│   │   ├── UnionReportingApiHttpConsts.cs
│   ├── 📂 Models
│   │   └──  📂 TestData
│   │   │    ├── CredentionalsData.cs
│   │   │    ├── ProjectData.cs
│   │   │    ├── TestData.cs
│   │   │    └── TestRecordData.cs
│   │   ├── AddTestAttachmentRequest.cs
│   │   ├── AddTestLogRequest.cs
│   │   ├── CreateTestRequest.cs
│   │   ├── TestDetails.cs
│   │   ├── TestResponse.cs
│   │   └── UpdateTestStatusRequest.cs
│   ├── 📂 Pages
│   │   ├── AddProjectForm.cs
│   │   ├── HomeForm.cs
│   │   ├── ProjectDetailsForm.cs
│   │   ├── TestDetailsForm.cs
│   │   └── TestsTableForm.cs
│   ├── 📂 Repositories
│   │   └── UnionReportingApiClient.cs
│   ├── 📂 Tests
│   │   └── UnionReportingTest.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│   │   ├── config.json
│   │   ├── settings.json <- файл с дефолтными значениями для Aquality.Selenium.
│   │   └── testdata.json
└── README.md


## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education/e.liakishev.git
Перейдите в ветку "union_reporting_web"
Откройте проект в JetBrains Rider.
Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

Установите следующие NuGet пакеты при их отсутствии в проекте:
- NUnit 3.14.0
- NUnit.Analyzers 3.9.0
- NUnit3TestAdapter 4.5.0
- Aquality.Selenium 4.26.0
- RestSharp 112.1.0

## Перед запуском тестов в папке Resources
Настройте config.json, setting.json, testdata.json

### testdata.json

Для работы с Union Reporting Web необходимо задать конфигурации "login" и "password"(CredentionalsData).
Пример testdata.json:
{
  "CredentionalsData": {
    "login": "evgeniy", <- Ваше значение
    "password": "VerySecretPassword" <- Ваше значение
  },
  "ProjectData": {
    "name": "Nexage",
    "id": 1
  },
  "TestRecordData": {
    "timeRecordFormat": "yyyy-MM-dd HH:mm:ss.fff",
    "apiTimeRecordFormat": "yyyy/MM/dd HH:mm:ss",
    "durationFormat": "hh\\:mm\\:ss\\.fff",
    "sidRecordFormat": "yyyyMMddHHmmss",
    "imageContentType": "image/png"
  },
  "VariantNumber": 2
}

## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider