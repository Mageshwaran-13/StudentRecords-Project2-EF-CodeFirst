using System.Globalization;
using System.Linq;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace StudentRecords.API.SeleniumTests;

public class MeridianEndToEndTests
{
    private const string AppUrl = "http://localhost:5173/";
    private const string TestPassword = "MeridianTest123!";
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(30);

    private static IWebDriver CreateDriver()
    {
        var options = new ChromeOptions();
        options.AcceptInsecureCertificates = true;
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--no-first-run");
        options.AddArgument("--no-default-browser-check");
        options.AddArgument("--disable-popup-blocking");

        // Selenium Manager resolves a ChromeDriver compatible with the installed Chrome.
        return new ChromeDriver(options);
    }

    private static WebDriverWait CreateWait(IWebDriver driver) =>
        new(driver, WaitTimeout);

    private static string NewEmail(string role) =>
        $"meridian.e2e.{role}.{Guid.NewGuid():N}@example.com";

    private static IWebElement Visible(IWebDriver driver, By selector)
    {
        return CreateWait(driver).Until(d =>
            d.FindElements(selector).FirstOrDefault(element => element.Displayed))!;
    }

    private static void Click(IWebDriver driver, By selector)
    {
        var element = CreateWait(driver).Until(d =>
            d.FindElements(selector).FirstOrDefault(
                candidate => candidate.Displayed && candidate.Enabled));

        element!.Click();
    }

    private static string AuthNotice(IWebDriver driver)
    {
        var notice = driver.FindElements(By.CssSelector(".auth-form [role='alert']"))
            .FirstOrDefault(element => element.Displayed);

        return notice?.Text.Trim() ?? string.Empty;
    }

    private static string BrowserDiagnostics(IWebDriver driver)
    {
        try
        {
            var messages = driver.Manage().Logs.GetLog(LogType.Browser)
                .Select(entry => $"{entry.Level}: {entry.Message}")
                .TakeLast(8);

            var text = string.Join(Environment.NewLine, messages);
            return string.IsNullOrWhiteSpace(text) ? "No browser console messages." : text;
        }
        catch
        {
            return "Browser console diagnostics were unavailable.";
        }
    }

    private static void SetDateInput(IWebDriver driver, string date)
    {
        var input = driver.FindElement(By.Name("dob"));

        // Use the native input value setter so React receives the input event
        // with a valid yyyy-MM-dd value for type="date".
        ((IJavaScriptExecutor)driver).ExecuteScript(
            """
            const input = arguments[0];
            const value = arguments[1];
            const setter = Object.getOwnPropertyDescriptor(
                HTMLInputElement.prototype, 'value').set;
            setter.call(input, value);
            input.dispatchEvent(new Event('input', { bubbles: true }));
            input.dispatchEvent(new Event('change', { bubbles: true }));
            """,
            input,
            date);

        var actualValue = input.GetAttribute("value");
        if (actualValue != date)
        {
            throw new InvalidOperationException(
                $"Could not set the date-of-birth field. Expected '{date}', got '{actualValue}'.");
        }
    }

    private static void RegisterAndLogin(IWebDriver driver, string designation, string email)
    {
        driver.Navigate().GoToUrl(AppUrl);

        Visible(driver, By.Name("email"));
        Click(driver, By.XPath("//div[contains(@class,'auth-switch')]//button[normalize-space()='Create account']"));

        Visible(driver, By.Name("name"));

        driver.FindElement(By.Name("name")).SendKeys("Meridian Selenium User");
        SetDateInput(driver, "1999-01-01");

        new SelectElement(driver.FindElement(By.Name("designation")))
            .SelectByText(designation);

        driver.FindElement(By.Name("email")).SendKeys(email);
        driver.FindElement(By.Name("password")).SendKeys(TestPassword);

        Click(driver, By.CssSelector("form.auth-form button.btn-primary"));

        CreateWait(driver).Until(d =>
            !string.IsNullOrWhiteSpace(AuthNotice(d)) ||
            d.FindElements(By.CssSelector(".welcome-row h1")).Any(e => e.Displayed));

        var registrationNotice = AuthNotice(driver);
        if (!registrationNotice.Contains(
                "Account created successfully",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Registration did not succeed for {designation} '{email}'. " +
                $"The application displayed: '{registrationNotice}'. " +
                $"Current URL: {driver.Url}.{Environment.NewLine}" +
                $"Browser diagnostics:{Environment.NewLine}{BrowserDiagnostics(driver)}");
        }

        // Registration switches the same screen back to Sign in mode.
        Visible(driver, By.Name("email"));
        var emailInput = driver.FindElement(By.Name("email"));
        emailInput.Clear();
        emailInput.SendKeys(email);

        var passwordInput = driver.FindElement(By.Name("password"));
        passwordInput.Clear();
        passwordInput.SendKeys(TestPassword);

        Click(driver, By.CssSelector("form.auth-form button.btn-primary"));

        CreateWait(driver).Until(d =>
            d.FindElements(By.CssSelector(".welcome-row h1")).Any(e => e.Displayed) ||
            (!string.IsNullOrWhiteSpace(AuthNotice(d)) &&
             !AuthNotice(d).Contains("Account created successfully", StringComparison.OrdinalIgnoreCase)));

        var dashboardHeading = driver.FindElements(By.CssSelector(".welcome-row h1"))
            .FirstOrDefault(element => element.Displayed);

        if (dashboardHeading is null)
        {
            var loginNotice = AuthNotice(driver);
            throw new InvalidOperationException(
                $"Login failed for {designation} '{email}'. " +
                $"The application displayed: '{loginNotice}'. " +
                $"Current URL: {driver.Url}.{Environment.NewLine}" +
                $"Browser diagnostics:{Environment.NewLine}{BrowserDiagnostics(driver)}");
        }

        var roleHeading = Visible(driver, By.CssSelector(".welcome-row .eyebrow")).Text;
        var expectedRoleHeading = $"{designation.ToUpperInvariant()} WORKSPACE";

        Assert.Contains(expectedRoleHeading, roleHeading, StringComparison.OrdinalIgnoreCase);
    }

    private static int GetLoggedInUserId(IWebDriver driver)
    {
        var userJson = ((IJavaScriptExecutor)driver)
            .ExecuteScript("return window.localStorage.getItem('sr_user');")?
            .ToString();

        if (string.IsNullOrWhiteSpace(userJson))
            throw new InvalidOperationException("The application did not store the authenticated user profile.");

        using var document = JsonDocument.Parse(userJson);
        if (!document.RootElement.TryGetProperty("userId", out var userId))
            throw new InvalidOperationException("The authenticated profile does not contain userId.");

        return userId.GetInt32();
    }

    [Fact]
    public void Teacher_Can_Register_And_Login()
    {
        using var driver = CreateDriver();

        RegisterAndLogin(driver, "Teacher", NewEmail("teacher"));

        Assert.Contains("TEACHER WORKSPACE", driver.PageSource);
        Assert.NotEmpty(driver.FindElements(
            By.XPath("//button[contains(normalize-space(.), 'Add record')]")));
    }

    [Fact]
    public void Student_Can_Register_And_Login()
    {
        using var driver = CreateDriver();

        RegisterAndLogin(driver, "Student", NewEmail("student"));

        Assert.Contains("STUDENT WORKSPACE", driver.PageSource);
        Assert.Empty(driver.FindElements(
            By.XPath("//button[contains(normalize-space(.), 'Add record')]")));
    }

    [Fact]
    public void Teacher_Can_Create_Update_And_Delete_Academic_Record()
    {
        int studentId;

        // Create a Student through the UI. This avoids relying on a fixed ID
        // or on data left behind by manual testing.
        using (var studentDriver = CreateDriver())
        {
            RegisterAndLogin(studentDriver, "Student", NewEmail("crudstudent"));
            studentId = GetLoggedInUserId(studentDriver);
        }

        using var teacherDriver = CreateDriver();
        RegisterAndLogin(teacherDriver, "Teacher", NewEmail("crudteacher"));

        var subject = $"Selenium {Guid.NewGuid().ToString("N")[..8]}";
        var updatedSubject = subject + " Updated";

        Click(teacherDriver,
            By.XPath("//button[contains(normalize-space(.), 'Add record')]"));

        Visible(teacherDriver, By.Name("studentId"));
        teacherDriver.FindElement(By.Name("studentId")).SendKeys(
            studentId.ToString(CultureInfo.InvariantCulture));
        teacherDriver.FindElement(By.Name("subject")).SendKeys(subject);
        teacherDriver.FindElement(By.Name("marks")).SendKeys("81");
        teacherDriver.FindElement(By.Name("grade")).SendKeys("A");
        teacherDriver.FindElement(By.Name("remarks")).SendKeys("Created by Selenium E2E test");

        Click(teacherDriver,
            By.XPath("//button[normalize-space()='Add academic record']"));

        Visible(teacherDriver,
            By.XPath($"//td//strong[normalize-space()='{subject}']"));

        Click(teacherDriver,
            By.CssSelector($"button[aria-label='Edit {subject}']"));

        Visible(teacherDriver, By.Id("modal-title"));

        var subjectInput = teacherDriver.FindElement(By.Name("subject"));
        subjectInput.Clear();
        subjectInput.SendKeys(updatedSubject);

        var marksInput = teacherDriver.FindElement(By.Name("marks"));
        marksInput.Clear();
        marksInput.SendKeys("91");

        Click(teacherDriver,
            By.XPath("//button[normalize-space()='Save changes']"));

        Visible(teacherDriver,
            By.XPath($"//td//strong[normalize-space()='{updatedSubject}']"));

        Click(teacherDriver,
            By.CssSelector($"button[aria-label='Delete {updatedSubject}']"));

        var alert = CreateWait(teacherDriver).Until(d =>
        {
            try
            {
                return d.SwitchTo().Alert();
            }
            catch (NoAlertPresentException)
            {
                return null;
            }
        });

        alert!.Accept();

        CreateWait(teacherDriver).Until(d =>
            d.FindElements(By.XPath(
                $"//td//strong[normalize-space()='{updatedSubject}']")).Count == 0);

        Assert.DoesNotContain(updatedSubject, teacherDriver.PageSource);
    }

    [Fact]
    public void Student_Has_ReadOnly_Access_And_Can_Logout()
    {
        using var driver = CreateDriver();

        RegisterAndLogin(driver, "Student", NewEmail("readonly"));

        Assert.Empty(driver.FindElements(
            By.XPath("//button[contains(normalize-space(.), 'Add record')]")));
        Assert.Empty(driver.FindElements(By.CssSelector(".row-actions")));

        Click(driver, By.CssSelector("button[aria-label='Sign out']"));

        Visible(driver, By.Name("email"));
        Assert.Contains("Sign in to Meridian", driver.PageSource);
    }
}
