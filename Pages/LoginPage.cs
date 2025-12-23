using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        private const string LoginUrl =
            "https://opensource-demo.orangehrmlive.com/web/index.php/auth/login";

        public LoginPage(IPage page) => _page = page;

        public async Task GoToAsync()
        {
            await _page.GotoAsync(LoginUrl, new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            });
        }

        public async Task LoginAsync(string username, string password)
        {
            await GoToAsync();

            // Updated selectors for new OrangeHRM UI
            await _page.FillAsync("input[placeholder='Username']", username);
            await _page.FillAsync("input[placeholder='Password']", password);

            await _page.ClickAsync("button[type='submit']");

            // Wait for dashboard to load correctly
            await _page.WaitForSelectorAsync("h6.oxd-text--h6:has-text('Dashboard')");
        }

        // Updated Locator
        public ILocator LoginButton =>
            _page.Locator("button[type='submit']");

        public async Task<string?> GetErrorMessageAsync()
        {
            // Captures ALL updated error selectors
            var error = _page.Locator(
                "p.oxd-text--p.oxd-alert-content-text, p.oxd-input-field-error-message"
            );

            if (await error.IsVisibleAsync())
                return await error.TextContentAsync();

            return null;
        }
    }
}
