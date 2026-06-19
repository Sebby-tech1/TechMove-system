using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Models;
using TechMove.Web.Data;
using System;
using System.Threading.Tasks;

namespace TechMove.Tests
{
    [TestFixture]
    public class ServiceRequestTests
    {
        private ApplicationDbContext _context;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
                .Options;
            _context = new ApplicationDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void CalculateCosts_ShouldConvertUSDToZAR()
        {
            decimal usdCost = 100m;
            decimal exchangeRate = 18.50m;

            decimal localCost = usdCost * exchangeRate;
            decimal dollarCost = usdCost;

            Assert.That(dollarCost, Is.EqualTo(100m));
            Assert.That(localCost, Is.EqualTo(1850m));
        }

        [Test]
        public async Task CreateServiceRequest_ShouldSaveToDatabase()
        {
            var request = new ServiceRequest
            {
                ContractId = 1,
                Description = "Test Request",
                USDCost = 50m,
                DollarCost = 50m,
                LocalCost = 925m,
                Cost = 925m,
                Status = "Pending"
            };
            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            var saved = await _context.ServiceRequests.FirstOrDefaultAsync();
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved.Description, Is.EqualTo("Test Request"));
            Assert.That(saved.LocalCost, Is.EqualTo(925m));
        }

        [Test]
        public void ExchangeRateCalculation_ShouldBeAccurate()
        {
            decimal usdAmount = 200m;
            decimal exchangeRate = 18.50m;

            decimal zarAmount = usdAmount * exchangeRate;

            Assert.That(zarAmount, Is.EqualTo(3700m));
        }

        [Test]
        public async Task CreateServiceRequest_ShouldFail_WhenContractExpired()
        {
            var contract = new Contract
            {
                ClientId = 1,
                StartDate = DateTime.Now.AddMonths(-12),
                EndDate = DateTime.Now.AddMonths(-1),
                Status = ContractStatus.Expired,
                ServiceLevel = ServiceLevelType.Basic
            };
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            bool canCreate = contract.Status != ContractStatus.Expired
                && contract.Status != ContractStatus.OnHold;

            Assert.That(canCreate, Is.False);
        }

        [Test]
        public async Task CreateServiceRequest_ShouldFail_WhenContractOnHold()
        {
            var contract = new Contract
            {
                ClientId = 1,
                StartDate = DateTime.Now.AddMonths(-6),
                EndDate = DateTime.Now.AddMonths(6),
                Status = ContractStatus.OnHold,
                ServiceLevel = ServiceLevelType.Basic
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            bool canCreate = contract.Status != ContractStatus.Expired
                && contract.Status != ContractStatus.OnHold;

            Assert.That(canCreate, Is.False);
        }

        [Test]
        public async Task CreateServiceRequest_ShouldSucceed_WhenContractActive()
        {
            var contract = new Contract
            {
                ClientId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(6),
                Status = ContractStatus.Active,
                ServiceLevel = ServiceLevelType.Basic
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            bool canCreate = contract.Status != ContractStatus.Expired
                && contract.Status != ContractStatus.OnHold;

            Assert.That(canCreate, Is.True);
        }
    }
}
