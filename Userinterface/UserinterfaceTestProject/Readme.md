# Userinterface. Corporate Framework. (Задача № 14719)

Проект автоматизированного тестирования интерфейса Userinyerface с использованием фреймворка Aquality.Selenium.

## Описание

## Тесты покрывают ключевые сценарии на сайте Userinyerface:

- Работа с таймером
- Навигация по карточкам
- Принятие куков
- Работа с Формой Помощи
- Формы ввода данных (логинация пользователя, выбор интересов, загрузка аватарки)

## Структура проекта
/UserinterfaceTestProject
├── 📂 Core
│   ├── 📂 Models
│   │   ├── Config.cs
│   │   ├── SessionSettings.cs
│   ├── 📂 Tests
│   │   └── BaseUserinyerfaceTest.cs
│   ├── 📂 Utils
│   │   ├── JsonHelper.cs
│   │   ├── ProjectPathsUtility.cs
│   │   ├── RandomUtility.cs
│   ├── ConfigManager.cs
│   ├── Singleton.cs
├── 📂 Log
├── 📂 ProjectUserinyerface
│   ├── 📂 Models
│   │   │    📂 TestData
│   │   │    ├── InterestFormSettings.cs
│   │   │    ├── LoginFormSettings.cs
│   │   │    ├── TestData.cs
│   │   │    └── TimerSettings.cs
│   ├── 📂 Pages
│   │   ├── CookiesForm.cs
│   │   ├── HelpForm.cs
│   │   ├── HomeForm.cs
│   │   ├── InterestForm.cs
│   │   ├── LoginForm.cs
│   │   ├── NavigationButtonsForm.cs
│   │   ├── PersonalDetailsForm.cs
│   │   ├── TimerForm.cs
│   ├── 📂 Tests
│   │   ├── CardsTest.cs
│   │   ├── CloseHelpFormTest.cs
│   │   ├── CookiesAcceptTest.cs
│   │   └── TimerTest.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│       ├── 📂 Images
│       │   ├── stambul.png
│       ├── config.json
│       ├── settings.json <- Взят из фреймворка Aquality.Selenium. Можно задавать свои параметры
│       └── testdata.json
└── README.md    

## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education/e.liakishev.git
Откройте проект в JetBrains Rider.

Установите NuGet пакеты:
- Aquality.Selenium
- H.InputSimulator

Откройте верхнюю панель Tools → NuGet → Show NuGet Tool Window

## Перед запуском тестов
Настройте config.json, settings.json, testdata.json

## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider

При необходимости можно изменить настройки браузера и таймаутов через конфиг config.json.