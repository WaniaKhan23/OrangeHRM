using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRMTests.Pages
{
    public class BuzzPage
    {
        private readonly IPage _page;
        public BuzzPage(IPage page) => _page = page;

        // Navigate to Buzz tab
        public async Task NavigateToAsync()
        {
            await _page.ClickAsync("a[href='/web/index.php/buzz/viewBuzz']");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Post a text-only message
        public async Task PostMessageAsync(string message)
        {
            var box = _page.Locator("textarea.oxd-buzz-post-input");
            await box.WaitForAsync();

            await box.FillAsync(message);
            await _page.ClickAsync("button:has-text('Post')");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Validate a post exists
        public async Task<bool> IsPostPresentAsync(string message)
        {
            var locator = _page.Locator($"//p[contains(text(),'{message}')]");
            return await locator.CountAsync() > 0 && await locator.IsVisibleAsync();
        }

        // Like the most recent post
        public async Task LikeMostRecentPostAsync()
        {
            var likeButton = _page.Locator("(//button[contains(@class,'like')])[1]");
            if (await likeButton.CountAsync() > 0)
            {
                await likeButton.ClickAsync();
            }
        }

        // Post message with attachment
        public async Task UploadAttachmentInPostAsync(string filePath, string message)
        {
            var box = _page.Locator("textarea.oxd-buzz-post-input");
            await box.WaitForAsync();

            await box.FillAsync(message);

            // File input appears only when clicking upload icon
            var uploadIcon = _page.Locator("button[title='Upload Images'], button[aria-label='Upload']");
            if (await uploadIcon.CountAsync() > 0)
                await uploadIcon.ClickAsync();

            // Attach file
            var fileInput = _page.Locator("input[type='file']");
            await fileInput.SetInputFilesAsync(filePath);

            await _page.ClickAsync("button:has-text('Post')");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}
