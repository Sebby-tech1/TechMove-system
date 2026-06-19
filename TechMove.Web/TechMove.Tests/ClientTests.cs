using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
using System.Threading.Tasks;
using TechMove.Web.Data;
using TechMove.Web.Models;


namespace TechMove.Tests
{
    [TestFixture]
    public class ClientTests
    {
        private ApplicationDbContext _context;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid()).Options;
            _context = new ApplicationDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateContract_ShouldSaveToDatabase()
        {
            var client = new Client
            {
                Name = "Test Client",
               // ContractDetails = "0812345678",
                Region = "South Africa North"
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var contract = new Contract
            {
                ClientId = client.Id,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(6),
                Status = ContractStatus.Active,
                ServiceLevel = ServiceLevelType.Basic,
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            var saved = await _context.Contracts.FirstOrDefaultAsync();
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved.ServiceLevel, Is.EqualTo(ServiceLevelType.Basic));
        }

        [Test]
        public async Task ExpiredContract_ShouldHaveExpiredStatus()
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

            var saved = await _context.Contracts.FirstOrDefaultAsync();
            Assert.That(saved.Status, Is.EqualTo(ContractStatus.Expired));
        }
        [Test]
        public async Task FilterContracts_ByStatus_ShouldReturnCorrectResults()
        {
            //Arrange
            _context.Contracts.AddRange(
                new Contract
                {
                    ClientId = 1,
                    StartDate = DateTime.Now.AddMonths(-6),
                    EndDate = DateTime.Now.AddMonths(6),
                    Status = ContractStatus.Active,
                    ServiceLevel = ServiceLevelType.Basic
                },
                new Contract
                {
                    ClientId = 1,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3),
                    Status = ContractStatus.Expired,
                    ServiceLevel = ServiceLevelType.Basic
                }
                );
            await _context.SaveChangesAsync();
            //Act - filter by Active status
            var activeContracts = await _context.Contracts
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            //Assert
            Assert.That(activeContracts.Count, Is.EqualTo(1));
            Assert.That(activeContracts[0].Status, Is.EqualTo(ContractStatus.Active));

        }

        [Test]
        public async Task FilterContracts_ByDateRange_ShouldReturnCorrectResults()
        {
            //Arrange
            _context.Contracts.AddRange(
                new Contract
                {
                    ClientId = 1,
                    StartDate = new DateTime(2026, 1, 1),
                    EndDate = new DateTime(2026, 6, 30),
                    Status = ContractStatus.Active,
                    ServiceLevel = ServiceLevelType.Basic
                },
                new Contract
                {
                    ClientId = 1,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 6, 30),
                    Status = ContractStatus.Expired,
                    ServiceLevel = ServiceLevelType.Basic
                }
                );
            await _context.SaveChangesAsync();

            //Act - filter by date range AND status
            var filtered = await _context.Contracts
    .Where(c => c.StartDate >= new DateTime(2026, 1, 1) &&
                c.StartDate < new DateTime(2027, 1, 1))
    .ToListAsync();

            //Assert
            Assert.That(filtered.Count, Is.EqualTo(1));
            Assert.That(filtered[0].StartDate.Year, Is.EqualTo(2026));
        }
    }
}

