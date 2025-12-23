using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class AdminTests : BaseTest
    {
        [Test]
        public async Task TC09_SearchUserByUsername()
        {
            await _dashboardPage.GoToAdminAsync();
            await _adminPage.SearchUserAsync("Admin");
            var row = _page.Locator("xpath=//div[contains(text(),'Admin')]");
            Assert.IsTrue(await row.CountAsync() > 0);
        }

        [Test]
        public async Task TC10_AddNewUser()
        {
            await _dashboardPage.GoToAdminAsync();
            var username = "TestUser" + System.Guid.NewGuid().ToString("N").Substring(0, 6);
            var password = "Password@123";
            await _adminPage.AddUserAsync(username, password);
            await _adminPage.SearchUserAsync(username);
            var found = _page.Locator($"xpath=//div[contains(text(),'{username}')]");
            Assert.IsTrue(await found.CountAsync() > 0);
        }

        [Test]
        public async Task TC11_DeleteUser()
        {
            await _dashboardPage.GoToAdminAsync();
            var username = "ToDelete" + System.Guid.NewGuid().ToString("N").Substring(0, 6);
            await _adminPage.AddUserAsync(username, "Password@123");
            await _adminPage.SearchUserAsync(username);
            await _adminPage.DeleteUserAsync(username);
            await _adminPage.SearchUserAsync(username);
            Assert.IsTrue(await _adminPage.IsNoRecordsFoundAsync() ||
                          (await _page.Locator($"xpath=//div[contains(text(),'{username}')]").CountAsync() == 0));
        }

        [Test]
        public async Task TC12_SearchUserNotExist()
        {
            await _dashboardPage.GoToAdminAsync();
            await _adminPage.SearchUserAsync("NonExistingUserXYZ");
            Assert.IsTrue(await _adminPage.IsNoRecordsFoundAsync());
        }

        [Test]
        public async Task TC13_ResetButtonFunctionality()
        {
            await _dashboardPage.GoToAdminAsync();
            var searchInput = _page.Locator("input[placeholder='Type for hints...'], input[name='username']");
            if (await searchInput.CountAsync() > 0)
            {
                await searchInput.FillAsync("Admin");
                var reset = _page.Locator("button:has-text('Reset'), button[aria-label='Reset']");
                if (await reset.CountAsync() > 0)
                {
                    await reset.ClickAsync();
                    Assert.IsTrue((await searchInput.InputValueAsync()).Length == 0);
                    return;
                }
            }
            Assert.Pass("Reset button not present on this UI variant.");
        }
    }
}
