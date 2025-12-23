using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class AdminPage
    {
        private readonly IPage _page;

        public AdminPage(IPage page) => _page = page;

        // Navigate to Admin section using correct sidebar selector
        public async Task NavigateToAsync()
        {
            await _page.ClickAsync("a.oxd-main-menu-item:has-text('Admin')");
            await _page.WaitForSelectorAsync("h5.oxd-text--h5:has-text('System Users')");
        }

        // Search user using correct OrangeHRM search field
        public async Task SearchUserAsync(string username)
        {
            await _page.FillAsync("input[placeholder='Type for hints...']", username);
            await _page.ClickAsync("button:has-text('Search')");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Add User with correct selectors
        public async Task AddUserAsync(string username, string password)
        {
            // Click Add button
            await _page.ClickAsync("button:has-text('Add')");
            await _page.WaitForSelectorAsync("h6:has-text('Add User')");

            // Role dropdown (Admin/User)
            await _page.ClickAsync("div.oxd-select-text:below(label:has-text('User Role'))");
            await _page.ClickAsync("div[role='option']:has-text('Admin')");

            // Status dropdown (Enabled)
            await _page.ClickAsync("div.oxd-select-text:below(label:has-text('Status'))");
            await _page.ClickAsync("div[role='option']:has-text('Enabled')");

            // Employee Name autocomplete
            await _page.FillAsync("input[placeholder='Type for hints...']", "Admin");
            await _page.ClickAsync("div[role='option']:has-text('Admin')");

            // Username field
            await _page.FillAsync("input[autocomplete='off']:below(label:has-text('Username'))", username);

            // Password fields
            await _page.FillAsync("input[type='password']:below(label:has-text('Password'))", password);
            await _page.FillAsync("input[type='password']:below(label:has-text('Confirm Password'))", password);

            // Save user
            await _page.ClickAsync("button:has-text('Save')");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Edit user correctly
        public async Task EditUserAsync(string username, string newUsername)
        {
            var row = _page.Locator($"div.oxd-table-row:has(div:has-text('{username}'))").First;

            await row.WaitForAsync();
            await row.Locator("button[title='Edit'], i.bi-pencil").ClickAsync();

            await _page.WaitForSelectorAsync("h6:has-text('Edit User')");

            await _page.FillAsync("input[autocomplete='off']:below(label:has-text('Username'))", newUsername);

            await _page.ClickAsync("button:has-text('Save')");
        }

        // Delete user correctly
        public async Task DeleteUserAsync(string username)
        {
            var row = _page.Locator($"div.oxd-table-row:has(div:has-text('{username}'))").First;

            await row.WaitForAsync();
            await row.Locator("button[title='Delete'], i.bi-trash").ClickAsync();

            // Confirm delete popup
            await _page.WaitForSelectorAsync("button:has-text('Yes, Delete')");
            await _page.ClickAsync("button:has-text('Yes, Delete')");
        }

        // Error message helper
        public ILocator ErrorMessage =>
            _page.Locator("p.oxd-text--p.oxd-alert-content-text, div.oxd-alert-content");

        // Check if table has no results
        public async Task<bool> IsNoRecordsFoundAsync()
        {
            return await _page.Locator("span:has-text('No Records Found')").IsVisibleAsync();
        }
    }
}
