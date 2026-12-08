using NUnit.Framework;
using Unit3TestCases.Pages;
using UnitExams.Pages;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;

namespace Unit3TestCases.Tests
{
    internal class DropdownTest : BaseTest
    {
        [Test]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureLink("https://the-internet.herokuapp.com/dropdown")]
        [AllureSuite("Browser Tests")]
        public void DropdownField()
        {
            MainPage mainPage = new MainPage();
            DropdownPage dropdownPage = null!;

            // STEP: a named action shown in the report
            AllureApi.Step("Open dropdown page", () =>
            {
                dropdownPage = mainPage.OpenDropdown();
            });

            AllureApi.Step("Choose option and check it", () =>
            {
                Assert.That(
                    dropdownPage.ChooseFromDropdownField(),
                    Does.Contain("Option 2"));
            });

            // ATTACHMENT: a file added to the report
            File.WriteAllText("note.txt", "Option 2 was selected");
            AllureApi.AddAttachment("My note", "text/plain", "note.txt");
             throw new Exception("Something broke");
        }
    }
}
