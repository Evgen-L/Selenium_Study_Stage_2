# Yandex Disk API (Задача № 14927)

Проект автоматизированного тестирования ресурса Yandex Disk и Yandex Disk API.

## Описание

## Тесты покрывают ключевые сценарии при работе с disk.yandex.ru:

- Загрузка новых файлов(с возможностью перезаписи)
- Изменение расширения
- Отправление файлов в корзину посредтсвом UI и API
- Восстановление файлов из корзины посредством API
- Безвозвратное удаление файлов

## Используемые технологии:

- NUnit
- Aquality.Selenium
- RestSharp

## Структура проекта
/YandexApiTestProject
├── 📂 Core
│   ├── 📂 Models
│   │   ├── Config.cs
│   │   ├── SessionSettings.cs
│   │   └── TestDataPath.cs
│   ├── 📂 Repositories
│   │   └── BaseApiClient.cs
│   ├── 📂 Tests
│   │   └── BaseTest.cs
│   ├── 📂 Utils
│   │   ├── EndPointsUtility.cs
│   │   ├── JsonHelper.cs
│   │   ├── ProjectPathUtility.cs
│   │   └── RandomUtility.cs
│   ├── ConfigManager.cs
│   └── Singleton.cs
├── 📂 Log <- В эту папку записываются все логи
├── 📂 ProjectYandexApi
│   ├── 📂 Models
│   │   └──  📂 TestData
│   │   │    ├── AppData.cs
│   │   │    ├── ResourceData.cs
│   │   │    ├── TestData.cs
│   │   │    └── UserData.cs
│   │   ├── DownloadUrlResponse.cs
│   │   ├── FileItem.cs
│   │   ├── FilesListResponse.cs
│   │   ├── TrashItemsInfoResponse.cs
│   │   └── UploadUrlResponse.cs
│   ├── 📂 Pages
│   │   ├── DeleteModalForm.cs
│   │   ├── DiskForm.cs
│   │   ├── HomeForm.cs
│   │   ├── ImageViewModal.cs
│   │   ├── LoginForm.cs
│   │   └── TextFileViewForm.cs
│   ├── 📂 Repositories
│   │   └── YandexDiskApiClient.cs
│   ├── 📂 Tests
│   │   └── YandexDiskFileManagerTest.cs
│   ├── TestDataManager.cs
│   └── 📂 Resources
│   │   ├── 📂 Images
│   │   │   └── stambul.jpg
│   │   ├── config.json
│   │   ├── settings.json <- файл с дефолтными значениями для Aquality.Selenium.
│   │   └── testdata.json
└── README.md


## Установка

Клонируйте репозиторий:
git clone https://github.com/tquality-education/e.liakishev.git
Перейдите в ветку "yandex_api"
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

Для работы с Yandex.Disk API необходимо задать конфигурации "login"(UserData) и "token"(AppData).
Для получения токена см. документацию по адресу https://yandex.ru/dev/id/doc/ru/how-to
Пример testdata.json:
{
    "UserData": {
        "login": "testLogin1234567@yandex.ru" <- Ваше значение
    },
    "AppData": {
        "token": "x5__xDFx7r5ARiY9CatsN3nzhSzSobVamfigTeFzY4Lqrl0mY3xuh" <- Ваше значение
    },
    "ResourcesData": {
        "testImagePath": "Images\\stambul.jpg",
        "testTxtUploadPath": "/{0}",
        "testTxtFileName": "test.txt",
        "newFileExtension": ".jpg",
        "diskCore": "disk:/",
        "trashCore": "trash:/",
        "imageContentType": "image/jpeg",
        "textLength": 10
    }
}

## Запустите тесты:

Выберите нужный тест в Test Explorer или Unit Test Sessions

Нажмите ▶ (Play) на верхней панели Rider