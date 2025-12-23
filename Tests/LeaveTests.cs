using NUnit.Framework;
using System.Threading.Tasks;

namespace OrangeHRMTests.Tests
{
    public class LeaveTests : BaseTest
    {
        [Test]
        public async Task TC30_ApplyLeave()
        {
            await _dashboardPage.GoToLeaveAsync();
            await _leavePage.OpenApplyLeaveAsync();
            await _leavePage.ApplyLeaveAsync("John Smith", "Annual Leave", "2025-12-20", "2025-12-25", "Vacation");
            await _leavePage.OpenLeaveListAsync();
            Assert.IsTrue(await _leavePage.IsLeaveInListAsync("John Smith", "Annual Leave"));
        }

        [Test]
        public async Task TC31_CancelLeave()
        {
            await _dashboardPage.GoToLeaveAsync();
            await _leavePage.CancelLeaveAsync("John Smith", "Annual Leave");
            Assert.IsTrue(await _leavePage.IsLeaveCancelledAsync("John Smith", "Annual Leave"));
        }
    }
}
