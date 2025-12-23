using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class PimPage
    {
        private readonly IPage _page;
        public PimPage(IPage page) => _page = page;

        public async Task AddEmployeeAsync(string firstName, string middleName, string lastName)
        {
            await _page.ClickAsync("button:has-text('Add')");
            await _page.FillAsync("input[name='firstName']", firstName);
            if (!string.IsNullOrEmpty(middleName))
                await _page.FillAsync("input[name='middleName']", middleName);
            await _page.FillAsync("input[name='lastName']", lastName);
            await _page.ClickAsync("button:has-text('Save')");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<bool> IsEmployeePresentAsync(string firstName, string lastName)
        {
            var locator = _page.Locator($"xpath=//div[contains(text(),'{firstName}') and contains(text(),'{lastName}')]");
            return await locator.CountAsync() > 0 && await locator.IsVisibleAsync();
        }
    }
}
