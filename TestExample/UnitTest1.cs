using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace TestExample
{
    [TestFixture]
    public class Tests
    {
        IWebDriver driver;
        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
        }
        [TestCase]
        public void mainTitle()
        {
            driver.Url = "https://kbkdist.ru/";
            Assert.That(driver.Title.Equals(
                "Образовательная платформа Калининградского бизнес-колледжа"));
           // driver.Close();
        }
        [TearDown]
        public void TestQuit()
        { 
            driver.Quit();
            driver.Dispose();
        }
    }
}
