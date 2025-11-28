using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace WebApplication1.UiTests
{
    public class SeleniumFixture : IDisposable
    {
        public IWebDriver Driver { get; }

        public SeleniumFixture()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless");          // без UI
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--disable-dev-shm-usage");

            Driver = new ChromeDriver(options);
        }

        public void Dispose()
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }
}
