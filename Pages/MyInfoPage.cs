using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class MyInfoPage
    {
        private readonly IPage _page;
        public MyInfoPage(IPage page) => _page = page;

        private ILocator MenuMyInfo => _page.Locator("a[href*='viewMyDetails'], a:has-text('My Info')");

        public async Task NavigateToAsync()
        {
            await MenuMyInfo.First.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // --------------------------
        // PERSONAL DETAILS
        // --------------------------
        public async Task UpdateFirstNameAsync(string firstName)
        {
            await NavigateToAsync();

            var firstNameInput = _page.Locator("input[name='firstName']");
            await firstNameInput.FillAsync(firstName);

            var saveButton = _page.Locator("form button:has-text('Save')");
            await saveButton.ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<string?> GetFirstNameAsync()
        {
            await NavigateToAsync();
            return await _page.Locator("input[name='firstName']").InputValueAsync();
        }

        // --------------------------
        // DEPENDENTS
        // --------------------------
        public async Task AddDependentAsync(string name, string relationship, string dob)
        {
            await NavigateToAsync();

            await _page.ClickAsync("a:has-text('Dependents'), a[href*='dependents']");

            await _page.ClickAsync("button:has-text('Add')");
            await _page.WaitForSelectorAsync("input[name='name']");

            // Name
            await _page.FillAsync("input[name='name']", name);

            // Relationship dropdown
            await _page.Locator("div.oxd-select-text").First.ClickAsync();
            await _page.Locator($"div[role='option']:has-text('{relationship}')").ClickAsync();

            // DOB
            if (!string.IsNullOrWhiteSpace(dob))
            {
                var dobInput = _page.Locator("input[placeholder='yyyy-mm-dd']");
                if (await dobInput.CountAsync() > 0)
                    await dobInput.FillAsync(dob);
            }

            // Save
            await _page.Locator("button:has-text('Save')").ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<bool> IsDependentPresentAsync(string name)
        {
            var locator = _page.Locator(
                $"xpath=//div[contains(@class,'oxd-table-card')]//div[contains(text(),'{name}')]"
            );

            return await locator.CountAsync() > 0 && await locator.IsVisibleAsync();
        }

        // --------------------------
        // PHOTO UPLOAD
        // --------------------------
        public async Task UploadPhotoAsync(string filePath)
        {
            await NavigateToAsync();

            await _page.ClickAsync("a:has-text('Photograph'), a[href*='photograph']");

            var input = _page.Locator("input[type='file']");
            if (await input.CountAsync() == 0)
                return;

            await input.SetInputFilesAsync(filePath);

            var uploadBtn = _page.Locator("button:has-text('Upload')");
            if (await uploadBtn.CountAsync() > 0)
            {
                await uploadBtn.ClickAsync();
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }
        }

        public async Task<bool> IsPhotoUploadedAsync()
        {
            var img = _page.Locator("img.oxd-user-photo, img[src*='profile'], img.oxd-userphoto");
            return await img.CountAsync() > 0 && await img.IsVisibleAsync();
        }
    }
}
