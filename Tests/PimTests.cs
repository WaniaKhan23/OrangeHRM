using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class PimTests : BaseTest
    {
        [Test]
        public async Task TC01_AddEmployee()
        {
            await _dashboardPage.GoToPIMAsync();
            string first = "John";
            string middle = "A";
            string last = "Doe";

            await _pimPage.AddEmployeeAsync(first, middle, last);
            Assert.IsTrue(await _pimPage.IsEmployeePresentAsync(first, last));
        }
    }
}
