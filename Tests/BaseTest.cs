using NUnit.Framework;
using Microsoft.Playwright;
using OrangeHRMTests.Pages;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    [TestFixture]
    public abstract class BaseTest
    {
        protected IPlaywright _playwright = null!;
        protected IBrowser _browser = null!;
        protected IBrowserContext _context = null!;
        protected IPage _page = null!;

        protected LoginPage _loginPage = null!;
        protected DashboardPage _dashboardPage = null!;
        protected AdminPage _adminPage = null!;
        protected PimPage _pimPage = null!;
        protected MyInfoPage _myInfoPage = null!;
        protected LeavePage _leavePage = null!;
        protected BuzzPage _buzzPage = null!;

        [OneTimeSetUp]
        public async Task OneTimeSetupAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });
        }

        [SetUp]
        public async Task SetupAsync()
        {
            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();

            _loginPage = new LoginPage(_page);
            _dashboardPage = new DashboardPage(_page);
            _adminPage = new AdminPage(_page);
            _pimPage = new PimPage(_page);
            _myInfoPage = new MyInfoPage(_page);
            _leavePage = new LeavePage(_page);
            _buzzPage = new BuzzPage(_page);

            await _loginPage.LoginAsync("Admin", "admin123");
        }

        [TearDown]
        public async Task TearDownAsync()
        {
            if (_context != null) await _context.CloseAsync();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDownAsync()
        {
            if (_browser != null) await _browser.CloseAsync();
            _playwright?.Dispose();
        }
    }
}
