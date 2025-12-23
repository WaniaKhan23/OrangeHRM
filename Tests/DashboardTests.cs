using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    [TestFixture]
    public class DashboardTests : BaseTest
    {
        [Test]
        public async Task TC06_VerifyQuickLaunchItems()
        {
            var quickLaunch = _dashboardPage.QuickLaunchItems;
            Assert.IsTrue(await quickLaunch.CountAsync() > 0, "Quick Launch items are not visible on the dashboard.");
        }

        [Test]
        public async Task TC07_NavigateToMyInfoFromDashboard()
        {
            await _dashboardPage.GoToMyInfoAsync();

            // Wait a bit to ensure navigation
            await _page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);

            var url = _page.Url ?? string.Empty;
            Assert.IsTrue(url.Contains("/viewPersonalDetails") || url.Contains("myInfo"), $"Navigation to My Info failed. Current URL: {url}");
        }

        [Test]
        public async Task TC08_TimeAtWorkWidgetVisible()
        {
            var widgets = _dashboardPage.Widgets;
            Assert.IsTrue(await widgets.CountAsync() > 0, "No widgets are visible on the dashboard.");
        }
    }
}
