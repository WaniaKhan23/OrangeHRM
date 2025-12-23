using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class LeavePage
    {
        private readonly IPage _page;
        public LeavePage(IPage page) => _page = page;

        private ILocator MenuLeave => _page.Locator("a[href*='viewLeaveList'], a:has-text('Leave')");
        private ILocator MenuApply => _page.Locator("a[href*='applyLeave'], a:has-text('Apply')");
        private ILocator MenuLeaveList => _page.Locator("a[href*='viewLeaveList'], a:has-text('Leave List')");

        public async Task NavigateToAsync()
        {
            await MenuLeave.First.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task OpenApplyLeaveAsync()
        {
            await MenuApply.First.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task OpenLeaveListAsync()
        {
            await MenuLeaveList.First.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task ApplyLeaveAsync(
            string employeeName,
            string leaveType,
            string fromDate,
            string toDate,
            string comment)
        {
            // Employee input
            var empInput = _page.Locator("input[placeholder='Type for hints...']");
            await empInput.FillAsync(employeeName);
            await _page.Keyboard.PressAsync("Enter");

            // Leave type dropdown
            await _page.Locator("div.oxd-select-text-input").First.ClickAsync();
            await _page.Locator($"div[role='option']:has-text('{leaveType}')").ClickAsync();

            // Dates
            await _page.FillAsync("input[placeholder='yyyy-mm-dd']:nth-of-type(1)", fromDate);
            await _page.FillAsync("input[placeholder='yyyy-mm-dd']:nth-of-type(2)", toDate);

            // Comment
            var commentBox = _page.Locator("textarea");
            if (await commentBox.CountAsync() > 0)
                await commentBox.FillAsync(comment);

            // Submit
            await _page.Locator("button:has-text('Apply'), button:has-text('Save')").ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<bool> IsLeaveInListAsync(string employeeName, string leaveType)
        {
            var row = _page.Locator(
                $"xpath=//div[contains(@class,'oxd-table-cell') and contains(text(),'{employeeName}')]" +
                $"/following::div[contains(@class,'oxd-table-cell') and contains(text(),'{leaveType}')][1]"
            );

            return await row.CountAsync() > 0 && await row.IsVisibleAsync();
        }

        public async Task CancelLeaveAsync(string employeeName, string leaveType)
        {
            var row = _page.Locator(
                $"xpath=//div[contains(@class,'oxd-table-cell') and contains(text(),'{employeeName}')]" +
                $"/following::div[contains(@class,'oxd-table-cell') and contains(text(),'{leaveType}')]" +
                "/ancestor::div[contains(@class,'oxd-table-card')]"
            );

            if (await row.CountAsync() == 0)
                return;

            var cancelBtn = row.Locator("button:has-text('Cancel')");
            if (await cancelBtn.CountAsync() > 0)
            {
                await cancelBtn.ClickAsync();
                var confirm = _page.Locator("button:has-text('Yes'), button:has-text('Yes, Cancel')");
                if (await confirm.CountAsync() > 0)
                    await confirm.ClickAsync();
            }

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<bool> IsLeaveCancelledAsync(string employeeName, string leaveType)
        {
            return !await IsLeaveInListAsync(employeeName, leaveType);
        }
    }
}
