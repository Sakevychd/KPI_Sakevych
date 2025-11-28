using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace WebApplication1.UiTests.Tests
{
    public class PlanesUiTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "http://localhost:5000";

        public PlanesUiTests()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new"); // щоб не мигало вікно хрому
            _driver = new ChromeDriver(options);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        // --------------------------------
        // 1. Сторінка списку літаків
        // --------------------------------
        [Fact]
        public void Planes_Index_PageLoads()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");

            // Перевіряємо, що на сторінці є заголовок зі списком літаків
            Assert.Contains("Список літаків", _driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 2. Є посилання "створити літак"
        // --------------------------------
        [Fact]
        public void Planes_Create_LinkExists()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");

            // Шукай по href, а не по тексту
            var link = _driver.FindElement(By.CssSelector("a[href='/Planes/Create']"));
            Assert.NotNull(link);
        }

        // --------------------------------
        // 3. Позитивний: валідне створення літака
        // --------------------------------
        [Fact]
        public void Planes_Create_Valid_AddsPlane()
        {
            const string modelName = "Test Plane OK";

            // 1. Відкрити сторінку створення літака
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes/Create");

            // 2. Заповнити форму
            _driver.FindElement(By.Id("Model")).SendKeys(modelName);
            _driver.FindElement(By.Id("Capacity")).SendKeys("150");
            _driver.FindElement(By.Id("Fuel")).SendKeys("500");
            _driver.FindElement(By.Id("Distance")).SendKeys("3000");

            var manufacturer = new SelectElement(_driver.FindElement(By.Id("ManufacturerId")));
            manufacturer.SelectByIndex(0);

            // 3. Натиснути кнопку "Зберегти"
            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            // 4. Піти на список літаків і перевірити, що літак там є
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");
            Assert.Contains(modelName, _driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 4. Позитивний: редагування літака
        // --------------------------------
        [Fact]
        public void Planes_Edit_ChangesData()
        {
            const string originalName = "Editable Plane";
            const string editedName = "Edited Plane 999";

            // Спочатку створюємо літак, який будемо редагувати
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes/Create");

            _driver.FindElement(By.Id("Model")).SendKeys(originalName);
            _driver.FindElement(By.Id("Capacity")).SendKeys("100");
            _driver.FindElement(By.Id("Fuel")).SendKeys("200");
            _driver.FindElement(By.Id("Distance")).SendKeys("1500");

            new SelectElement(_driver.FindElement(By.Id("ManufacturerId"))).SelectByIndex(0);
            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            // Переходимо на список літаків
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");

            // Шукаємо посилання Edit біля нашого літака
            var editLink = _driver.FindElement(
                By.XPath("//tr[td[contains(text(),'" + originalName + "')]]//a[contains(text(),'Edit')]"));

            // клікаємо через JavaScript, щоб обійти ElementClickInterceptedException
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", editLink);

            // Міняємо модель
            var modelBox = _driver.FindElement(By.Id("Model"));
            modelBox.Clear();
            modelBox.SendKeys(editedName);

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            // Повертаємось на список і перевіряємо нову назву
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");
            Assert.Contains(editedName, _driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 5. Позитивний: видалення літака
        // --------------------------------
        [Fact]
        public void Planes_Delete_RemovesPlane()
        {
            const string planeName = "TestDeletePlane";

            // Гарантуємо, що такий літак існує
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");
            if (!_driver.PageSource.Contains(planeName, StringComparison.OrdinalIgnoreCase))
            {
                _driver.Navigate().GoToUrl($"{_baseUrl}/Planes/Create");

                _driver.FindElement(By.Id("Model")).SendKeys(planeName);
                _driver.FindElement(By.Id("Capacity")).SendKeys("120");
                _driver.FindElement(By.Id("Fuel")).SendKeys("300");
                _driver.FindElement(By.Id("Distance")).SendKeys("5000");
                new SelectElement(_driver.FindElement(By.Id("ManufacturerId"))).SelectByIndex(0);

                _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();
            }

            // Ідемо на список і тиснемо Delete саме біля цього літака
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");

            var deleteLink = _driver.FindElement(
                By.XPath("//tr[td[contains(text(),'" + planeName + "')]]//a[contains(text(),'Delete')]"));

            // теж клікаємо через JS
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", deleteLink);

            // Якщо є сторінка підтвердження Delete — підтверджуємо
            if (_driver.Url.Contains("/Planes/Delete", StringComparison.OrdinalIgnoreCase))
            {
                var deleteButton = _driver.FindElement(
                    By.CssSelector("form button[type='submit'], form input[type='submit']"));
                deleteButton.Click();
            }

            // Повертаємося на список і перевіряємо, що літак зник
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes");
            Assert.DoesNotContain(planeName, _driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 6. Негативний: некоректний Fuel
        // --------------------------------
        [Fact]
        public void Plane_Create_InvalidFuel_StaysOnCreate()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes/Create");

            _driver.FindElement(By.Id("Model")).SendKeys("Bad Fuel");
            _driver.FindElement(By.Id("Capacity")).SendKeys("150");
            _driver.FindElement(By.Id("Fuel")).SendKeys("-5"); // невалідно
            _driver.FindElement(By.Id("Distance")).SendKeys("2000");
            new SelectElement(_driver.FindElement(By.Id("ManufacturerId"))).SelectByIndex(0);

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            // Очікуємо, що нас НЕ перекинуло зі сторінки Create
            Assert.Contains("/Planes/Create", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------
        // 7. Негативний: порожня Distance
        // --------------------------------
        [Fact]
        public void Plane_Create_EmptyDistance_StaysOnCreate()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Planes/Create");

            _driver.FindElement(By.Id("Model")).SendKeys("Bad Distance");
            _driver.FindElement(By.Id("Capacity")).SendKeys("100");
            _driver.FindElement(By.Id("Fuel")).SendKeys("200");
            // Distance лишаємо порожнім
            new SelectElement(_driver.FindElement(By.Id("ManufacturerId"))).SelectByIndex(0);

            _driver.FindElement(By.CssSelector("button[type='submit'], input[type='submit']")).Click();

            Assert.Contains("/Planes/Create", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }
    }
}
