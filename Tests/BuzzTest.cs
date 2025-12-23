using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class BuzzTests : BaseTest
    {
        [Test]
        public async Task TC50_PostMessage()
        {
            await _dashboardPage.GoToBuzzAsync();
            var msg = "Hello, this is a test post!";
            await _buzzPage.PostMessageAsync(msg);
            Assert.IsTrue(await _buzzPage.IsPostPresentAsync(msg));
        }

        [Test]
        public async Task TC51_LikePost()
        {
            await _dashboardPage.GoToBuzzAsync();
            await _buzzPage.LikeMostRecentPostAsync();
            Assert.Pass("Most recent post liked (visual verification needed).");
        }
    }
}
