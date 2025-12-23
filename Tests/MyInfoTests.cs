using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class MyInfoTests : BaseTest
    {
        [Test]
        public async Task TC40_UpdateFirstName()
        {
            await _dashboardPage.GoToMyInfoAsync();
            await _myInfoPage.UpdateFirstNameAsync("Jane");
            Assert.AreEqual("Jane", await _myInfoPage.GetFirstNameAsync());
        }

        [Test]
        public async Task TC41_AddDependent()
        {
            await _dashboardPage.GoToMyInfoAsync();
            await _myInfoPage.AddDependentAsync("Dependent1", "Child", "2010-01-01");
            Assert.IsTrue(await _myInfoPage.IsDependentPresentAsync("Dependent1"));
        }
    }
}
