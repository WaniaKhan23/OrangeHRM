using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public async Task TC01_ValidLogin()
        {
            await _loginPage.GoToAsync();
            await _loginPage.LoginAsync("Admin", "admin123");
            Assert.IsTrue(await _dashboardPage.IsDashboardVisibleAsync());
        }

        [Test]
        public async Task TC02_InvalidLogin()
        {
            await _loginPage.GoToAsync();
            await _loginPage.LoginAsync("InvalidUser", "WrongPass");
            var error = await _loginPage.GetErrorMessageAsync();
            Assert.IsNotNull(error);
            Assert.IsTrue(error!.Contains("Invalid"));
        }
    }
}
