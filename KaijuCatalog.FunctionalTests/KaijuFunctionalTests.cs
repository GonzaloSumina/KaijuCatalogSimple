using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace KaijuCatalog.FunctionalTests;

public class KaijuFunctionalTests : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private const string BaseUrl = "http://localhost:5085";

    public KaijuFunctionalTests()
{
    var options = new ChromeOptions();

    options.AddArgument("--headless=new");
    options.AddArgument("--no-sandbox");
    options.AddArgument("--disable-dev-shm-usage");
    options.AddArgument("--window-size=1920,1080");

    if (OperatingSystem.IsLinux() &&
        File.Exists("/usr/bin/chromium"))
    {
        options.BinaryLocation = "/usr/bin/chromium";

        var service = ChromeDriverService.CreateDefaultService(
            "/usr/bin",
            "chromedriver"
        );

        _driver = new ChromeDriver(service, options);
    }
    else
    {
        _driver = new ChromeDriver(options);
    }

    _wait = new WebDriverWait(
        _driver,
        TimeSpan.FromSeconds(15)
    );
}

    [Fact]
    public void RegistrarKaiju_DebeAparecerEnCatalogo()
    {
        string name = "Kaiju Selenium " +
            Guid.NewGuid().ToString("N")[..8];

        RegistrarKaiju(name);

        Assert.Contains(name, _driver.PageSource);
    }

    [Fact]
    public void EditarKaiju_DebeActualizarNombre()
    {
        string originalName = "Kaiju Original " +
            Guid.NewGuid().ToString("N")[..8];

        string updatedName = "Kaiju Editado " +
            Guid.NewGuid().ToString("N")[..8];

        RegistrarKaiju(originalName);

        IWebElement row = BuscarFila(originalName);

        row.FindElement(By.LinkText("Editar")).Click();

        var nameInput = _wait.Until(d =>
            d.FindElement(By.CssSelector(
                "input[name='Name'], input[name='name']"
            ))
        );

        nameInput.Clear();
        nameInput.SendKeys(updatedName);

        _driver.FindElement(
            By.CssSelector("button[type='submit']")
        ).Click();

        EsperarFila(updatedName);

        Assert.Contains(updatedName, _driver.PageSource);
        Assert.DoesNotContain(originalName, _driver.PageSource);
    }

    [Fact]
    public void EliminarKaiju_DebeDesaparecerDelCatalogo()
    {
        string name = "Kaiju Eliminar " +
            Guid.NewGuid().ToString("N")[..8];

        RegistrarKaiju(name);

        IWebElement row = BuscarFila(name);

        IWebElement deleteButton = row.FindElement(
            By.CssSelector("button[type='submit']")
        );

        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].onclick = null;",
            deleteButton
        );

        deleteButton.Click();

        _wait.Until(d =>
            d.FindElements(By.XPath(
                $"//tr[.//td[normalize-space()='{name}']]"
            )).Count == 0
        );

        Assert.DoesNotContain(name, _driver.PageSource);
    }

    private void RegistrarKaiju(string name)
    {
        int id = Random.Shared.Next(100000, 999999);

        _driver.Navigate().GoToUrl(
            $"{BaseUrl}/Kaiju/Create"
        );

        var idInput = _wait.Until(d =>
            d.FindElement(By.Name("id"))
        );

        var nameInput = _driver.FindElement(By.Name("name"));
        var heightInput = _driver.FindElement(By.Name("height"));
        var weightInput = _driver.FindElement(By.Name("weight"));

        // Limpiar los valores predeterminados del formulario.
        idInput.Clear();
        idInput.SendKeys(id.ToString());

        nameInput.Clear();
        nameInput.SendKeys(name);

        heightInput.Clear();
        heightInput.SendKeys("50");

        weightInput.Clear();
        weightInput.SendKeys("100");

        new SelectElement(
            _driver.FindElement(By.Name("threatLevel"))
        ).SelectByValue("Medio");

        _driver.FindElement(
            By.CssSelector("button[type='submit']")
        ).Click();

        EsperarFila(name);
    }

    private IWebElement BuscarFila(string name)
    {
        return _wait.Until(d =>
            d.FindElement(By.XPath(
                $"//tr[.//td[normalize-space()='{name}']]"
            ))
        );
    }

    private void EsperarFila(string name)
    {
        _wait.Until(d =>
            d.FindElements(By.XPath(
                $"//tr[.//td[normalize-space()='{name}']]"
            )).Count > 0
        );
    }

    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}