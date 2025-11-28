using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace WebApplication1.UiTests.Tests
{
    public class ManufacturersUiTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "http://localhost:5000";

        public ManufacturersUiTests()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            _driver = new ChromeDriver(options);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        // --------------------------------
        // 1. Позитивний: сторінка списку виробників вантажиться
        // --------------------------------
        [Fact]
        public void Manufacturers_Index_PageLoads()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");
            Assert.Contains("Manufacturer", _driver.Title, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 2. Позитивний: створення валідного виробника → редірект на Index
        // --------------------------------
        [Fact]
        public void Manufacturers_Create_Valid_RedirectsToIndex()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers/Create");

            _driver.FindElement(By.Id("Name")).SendKeys("Test Manufacturer");
            _driver.FindElement(By.Id("Country")).SendKeys("TestCountry");
            _driver.FindElement(By.Id("YearFounded")).Clear();
            _driver.FindElement(By.Id("YearFounded")).SendKeys("2000");

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            Assert.Contains("/Manufacturers", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 3. Негативний: порожня назва → помилка валідації
        // --------------------------------
        [Fact]
        public void Manufacturers_Create_EmptyName_ShowsValidationError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers/Create");

            _driver.FindElement(By.Id("Country")).SendKeys("Ukraine");
            _driver.FindElement(By.Id("YearFounded")).Clear();
            _driver.FindElement(By.Id("YearFounded")).SendKeys("1991");

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));

            var errorSpan = wait.Until(d =>
            {
                var el = d.FindElement(By.CssSelector("span[data-valmsg-for='Name']"));
                return !string.IsNullOrWhiteSpace(el.Text) ? el : null;
            });

            Assert.True(errorSpan.Displayed);
        }

        // --------------------------------
        // 4. Негативний: рік заснування поза діапазоном → помилка валідації
        // --------------------------------
        [Fact]
        public void Manufacturers_Create_InvalidYear_ShowsValidationError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers/Create");

            _driver.FindElement(By.Id("Name")).SendKeys("Bad year manufacturer");
            _driver.FindElement(By.Id("Country")).SendKeys("UK");
            _driver.FindElement(By.Id("YearFounded")).Clear();
            _driver.FindElement(By.Id("YearFounded")).SendKeys("1500"); // невалідно

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));

            var errorSpan = wait.Until(d =>
            {
                var el = d.FindElement(By.CssSelector("span[data-valmsg-for='YearFounded']"));
                return !string.IsNullOrWhiteSpace(el.Text) ? el : null;
            });

            Assert.True(errorSpan.Displayed);
        }

        // --------------------------------
       // --------------------------------
// 5. Позитивний: редагування виробника змінює дані
// --------------------------------
[Fact]
public void Manufacturers_Edit_ChangesData()
{
    const string editedName = "Edited Manufacturer 777";

    // 1. Спочатку створюємо виробника, якого потім відредагуємо
    _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers/Create");

    _driver.FindElement(By.Id("Name")).SendKeys("Temp Manufacturer For Edit");
    _driver.FindElement(By.Id("Country")).SendKeys("Germany");
    _driver.FindElement(By.Id("YearFounded")).Clear();
    _driver.FindElement(By.Id("YearFounded")).SendKeys("1980");
    _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

    // 2. Переходимо на список виробників
    _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");

    // 3. Беремо просто ПЕРШЕ посилання "Edit" у таблиці
    var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));

    var editLink = wait.Until(d =>
        d.FindElement(By.XPath("//table//a[contains(text(),'Edit')]"))
    );

    // клікаємо через JS, щоб не було ElementClickInterceptedException
    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", editLink);

    // 4. Міняємо Name
    var nameBox = wait.Until(d => d.FindElement(By.Id("Name")));
    nameBox.Clear();
    nameBox.SendKeys(editedName);

    _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

    // 5. Повертаємось на список і перевіряємо наявність нового імені
    _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");
    Assert.Contains(editedName, _driver.PageSource, StringComparison.OrdinalIgnoreCase);
}

        // --------------------------------
        // 6. Позитивний: видалення виробника прибирає його зі списку
        // --------------------------------
        [Fact]
        public void Manufacturers_Delete_RemovesManufacturer()
        {
            const string manufacturerName = "DeleteMe Manufacturer";

            // 1. Гарантуємо, що такий виробник існує
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");
            if (!_driver.PageSource.Contains(manufacturerName, StringComparison.OrdinalIgnoreCase))
            {
                _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers/Create");
                _driver.FindElement(By.Id("Name")).SendKeys(manufacturerName);
                _driver.FindElement(By.Id("Country")).SendKeys("France");
                _driver.FindElement(By.Id("YearFounded")).Clear();
                _driver.FindElement(By.Id("YearFounded")).SendKeys("1970");
                _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();
            }

            // 2. Переходимо на список і шукаємо Delete біля цього виробника
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");

            var deleteLink = _driver.FindElement(
                By.XPath("//tr[td[contains(text(),'" + manufacturerName + "')]]//a[contains(text(),'Delete')]"));

            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", deleteLink);

            // 3. Якщо є сторінка підтвердження — підтверджуємо
            if (_driver.Url.Contains("/Manufacturers/Delete", StringComparison.OrdinalIgnoreCase))
            {
                var deleteButton = _driver.FindElement(
                    By.CssSelector("form button[type='submit'], form input[type='submit']"));
                deleteButton.Click();
            }

            // 4. Повертаємося на список і перевіряємо, що виробника більше немає
            _driver.Navigate().GoToUrl($"{_baseUrl}/Manufacturers");
            Assert.DoesNotContain(manufacturerName, _driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }
    }
}
