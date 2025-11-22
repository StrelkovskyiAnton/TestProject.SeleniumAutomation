using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System.Globalization;


namespace TestProject.SeleniumAutomation
{
    public class UiTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [TearDown]
        public void Teardown()
        {
            driver.Dispose();
        }

        [Test]
        public void ForgotPasswordTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/forgot_password");

            var emailInput = driver.FindElement(By.Id("email"));
            Assert.IsTrue(emailInput.Displayed && emailInput.Enabled);
            emailInput.SendKeys("test@example.com");

            var submitBtn = driver.FindElement(By.Id("form_submit"));
            Assert.IsTrue(submitBtn.Displayed && submitBtn.Enabled);
            submitBtn.Click();
            Thread.SpinWait(100);
            try
            {
                emailInput = driver.FindElement(By.Id("email"));
            }
            catch
            {
                emailInput = null;
            }
            Assert.IsNull(emailInput);
        }

        [Test]
        public void HorizontalSliderTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/horizontal_slider");

            var slider = driver.FindElement(By.CssSelector("input[type='range']"));
            var valueSpan = driver.FindElement(By.Id("range"));
            Assert.IsTrue(slider.Displayed && slider.Enabled);
            Assert.IsTrue(valueSpan.Displayed && valueSpan.Enabled);
            double target = 3.5;
            double min = double.Parse(slider.GetAttribute("min"), CultureInfo.InvariantCulture);
            double max = double.Parse(slider.GetAttribute("max"), CultureInfo.InvariantCulture);

            // Знаходження величини, на яку необхідно пересунути повзунок для досягнення потрібної відмітки (3,5)
            int width = slider.Size.Width;
            double proportion = (target - min) / (max - min);
            int xOffset = (int)(width * proportion);

            // Пересунення повзунка
            Actions action = new Actions(driver);
            action.ClickAndHold(slider)
                  .MoveByOffset(xOffset - width / 2, 0)
                  .Release()
                  .Perform();

            Assert.AreEqual("3.5", valueSpan.Text);
        }

        [Test]
        public void DropdownTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");

            var dropdown = driver.FindElement(By.Id("dropdown"));

            Assert.IsTrue(dropdown.Displayed && dropdown.Enabled);
            var select = new SelectElement(dropdown);

            // Перевірка, що є три опції: перша (початковий текст) не доступна, а дві інші доступні
            Assert.AreEqual(3, select.Options.Count);
            Assert.IsFalse(select.Options[0].Enabled);
            Assert.IsTrue(select.Options[1].Enabled && select.Options[2].Enabled);

            // Вибір Option 2
            select.SelectByValue("2");

            // Перевірка вибраного значення
            Assert.AreEqual("2", select.SelectedOption.GetAttribute("value"));

            // Додаткова перевірка: для Option 2 значення атрибуту Selected рівне true
            var selectedOption = driver.FindElement(By.CssSelector("#dropdown option[value='2']"));
            Assert.IsTrue(selectedOption.Selected);
        }

        [Test]
        public void TyposTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/typos");
            var description = driver.FindElement(By.CssSelector("#content p:nth-of-type(1)"));
            var paragraph = driver.FindElement(By.CssSelector("#content p:nth-of-type(2)"));
            Assert.IsTrue(description.Displayed);
            Assert.IsTrue(paragraph.Displayed);
            string firstText = paragraph.Text.Trim();
            string newText = null;

            // Виконуємо кілька перезавантажень сторінки
            for (int i = 0; i < 10; i++)
            {
                driver.Navigate().Refresh();

                paragraph = driver.FindElement(By.CssSelector("#content p:nth-of-type(2)"));
                newText = paragraph.Text.Trim();
                if (newText != firstText)
                    break;
            }

            Assert.IsTrue(newText != firstText);
        }

        [Test]
        public void EntryAdTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/entry_ad");

            // Перевірка, що модальне вікно з’являється
            var modal = wait.Until(driver =>
            {
                var m = driver.FindElement(By.Id("modal"));
                return m.Displayed ? m : null;
            });

            Assert.IsTrue(modal.Displayed);

            // Закриття модального вікна
            var closeButton = driver.FindElement(By.CssSelector("#modal .modal-footer p"));
            closeButton.Click();
            Assert.IsFalse(driver.FindElement(By.Id("modal")).Displayed);

            // Перевірка, що після перезавантаження модальне вікно не з'являється
            driver.Navigate().Refresh();
            modal = driver.FindElement(By.Id("modal"));
            Assert.IsFalse(modal.Displayed);

            // Перевірка, що після натискання кнопки restart-ad і перезавантаження сторінки модальне вікно знову з'являється
            var restartLink = driver.FindElement(By.Id("restart-ad"));
            restartLink.Click();
            driver.Navigate().Refresh();
            modal = wait.Until(driver =>
            {
                var m = driver.FindElement(By.Id("modal"));
                return m.Displayed ? m : null;
            });

            Assert.IsTrue(modal.Displayed);
        }

        [Test]
        public void FileDownloadTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/download");

            Thread.SpinWait(100);
            
            var links = driver.FindElements(By.CssSelector(".example a"));

            Assert.IsTrue(links.Count > 0);

            foreach (var link in links)
            {
                Assert.IsTrue(link.Displayed && link.Enabled);
                Assert.IsFalse(string.IsNullOrWhiteSpace(link.Text));
                Assert.IsNotNull(link.GetAttribute("href"));
            }
        }

        [Test]
        public void BasicAuthTest()
        {
            // Вхід на сторінку з неправильними логіном і паролем
            driver.Navigate().GoToUrl("https://test:test@the-internet.herokuapp.com/basic_auth");
            var pageSource = driver.PageSource;

            Assert.IsFalse(pageSource.Contains("Congratulations"));

            // Вхід на сторінку з правильними логіном і паролем
            driver.Navigate().GoToUrl("https://admin:admin@the-internet.herokuapp.com/basic_auth");

            // Перевірка, що сторінка завантажена та містить потрібний текст
            var header = driver.FindElement(By.TagName("h3"));
            Assert.AreEqual("Basic Auth", header.Text);
            pageSource = driver.PageSource;
            Assert.IsTrue(pageSource.Contains("Congratulations"));
        }

        [Test]
        public void DynamicLoadingTest()
        {
            // 1) Головна сторінка
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading");
            
            // Перевірка посилань
            var linkExample1 = driver.FindElement(By.LinkText("Example 1: Element on page that is hidden"));
            var linkExample2 = driver.FindElement(By.LinkText("Example 2: Element rendered after the fact"));

            Assert.IsTrue(linkExample1.Displayed && linkExample1.Enabled);
            Assert.IsTrue(linkExample2.Displayed && linkExample2.Enabled);

            // 2) Example 1
            linkExample1.Click();
            Assert.IsTrue(driver.Url.EndsWith("/dynamic_loading/1"));

            // Перевірка, що елемент finish є ще до натискання кнопки, але не відображається
            var finish1 = driver.FindElement(By.Id("finish"));
            Assert.IsFalse(finish1.Displayed);

            var startBtn1 = driver.FindElement(By.XPath("//button[text()='Start']"));
            Assert.IsTrue(startBtn1.Displayed && startBtn1.Enabled);

            startBtn1.Click();

            // Перевірка, що завантаження відображається
            var loader1 = driver.FindElement(By.Id("loading"));
            Assert.IsTrue(loader1.Displayed);

            // Очікування завершення завантаження
            finish1 = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("finish"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            // Перевірка, що елемент finish тепер відображається та містить текст "Hello World!"
            Assert.IsTrue(finish1.Displayed);
            Assert.AreEqual("Hello World!", finish1.Text);

            // Повернення назад на головну
            driver.Navigate().Back();

            // 3) Example 2
            linkExample2 = driver.FindElement(By.LinkText("Example 2: Element rendered after the fact"));
            linkExample2.Click();
            Assert.IsTrue(driver.Url.EndsWith("/dynamic_loading/2"));

            // Перевірка, що до натискання кнопки елементу finish не існує
            Assert.IsTrue(driver.FindElements(By.Id("finish")).Count == 0);

            var startBtn2 = driver.FindElement(By.XPath("//button[text()='Start']"));
            Assert.IsTrue(startBtn2.Displayed && startBtn2.Enabled);

            startBtn2.Click();

            // Очікування появи елементу finish
            var finish2 = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("finish"));
                    return el.Displayed ? el : null;
                }
                catch { return null; }
            });

            Assert.AreEqual("Hello World!", finish2.Text);
        }

        [Test]
        public void ContextMenuTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/context_menu");

            var box = driver.FindElement(By.Id("hot-spot"));

            // Правий клік
            var actions = new Actions(driver);
            actions.ContextClick(box).Perform();

            // Перевірка alert
            IAlert alert = wait.Until(d =>
            {
                try { return d.SwitchTo().Alert(); }
                catch { return null; }
            });

            Assert.AreEqual("You selected a context menu", alert.Text);

            alert.Accept();

            // Перевірка, що alert вже немає
            bool alertIsClosed = false;
            try
            {
                driver.SwitchTo().Alert();
            }
            catch (NoAlertPresentException)
            {
                alertIsClosed = true;
            }

            Assert.IsTrue(alertIsClosed);
        }

        [Test]
        public void RedirectLinkTest()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/redirector");

            // Перевірка посилання, яке тригерить переадресацію
            var link = driver.FindElement(By.Id("redirect"));
            Assert.IsTrue(link.Displayed && link.Enabled);

            link.Click();
            wait.Until(d => d.Url.Contains("/status_codes"));

            // Перевірка, що відбулася переадресація на потрібну сторінку
            Assert.IsTrue(driver.Url.Contains("status_codes"));
            var header = driver.FindElement(By.TagName("h3")).Text;
            Assert.AreEqual("Status Codes", header);
        }
    }
}