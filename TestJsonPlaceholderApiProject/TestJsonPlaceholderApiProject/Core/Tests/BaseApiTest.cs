using Aquality.Selenium.Core.Logging;

namespace TestJsonPlaceholderApiProject.Core.Tests;

public class BaseApiTest
{
    [SetUp]
    public void SetUp()
    {
        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
    }

    [TearDown]
    public void TearDown()
    {
        Logger.Instance.Info($"[END TEST] {TestContext.CurrentContext.Test.Name}{Environment.NewLine}");
    }
}