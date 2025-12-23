using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class DashboardPage
    {
        private readonly IPage _page;
        public DashboardPage(IPage page) => _page = page;

        public ILocator QuickLaunchItems => _page.Locator("div.oxd-quick-launch");
        public ILocator Widgets => _page.Locator("div.oxd-dashboard-widget");
        public ILocator ProfileDropdown => _page.Locator("span.oxd-userdropdown-tab");
        public ILocator LogoutButton => _page.Locator("a:has-text('Logout'), button:has-text('Logout')");

        // Navigation methods
        public async Task GoToAdminAsync() => await _page.ClickAsync("a:has-text('Admin')");
        public async Task GoToPIMAsync() => await _page.ClickAsync("a:has-text('PIM')");
        public async Task GoToLeaveAsync() => await _page.ClickAsync("a:has-text('Leave')");
        public async Task GoToMyInfoAsync() => await _page.ClickAsync("a:has-text('My Info')");
        public async Task GoToBuzzAsync() => await _page.ClickAsync("a:has-text('Buzz')");

        // Profile actions
        public async Task OpenProfileMenuAsync() => await ProfileDropdown.ClickAsync();
        public async Task LogoutAsync()
        {
            await OpenProfileMenuAsync();
            await LogoutButton.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Verify dashboard
        public async Task<bool> IsDashboardVisibleAsync()
        {
            return await QuickLaunchItems.CountAsync() > 0;
        }
    }
}
