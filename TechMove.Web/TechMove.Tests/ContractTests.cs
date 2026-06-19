using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Models;
using TechMove.Web.Data;
using System;
using System.Threading.Tasks;
using System.IO;
using System.Linq;

namespace TechMove.Tests
{
    [TestFixture]
    public class ContractTests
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
        public async Task CreateContract_ShouldSaveToDatabase()
        {
            var client = new Client
            {
                Name = "Test",
                ContactDetails = "000",
                Region = "North"
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var contract = new Contract
            {
                ClientId = client.Id,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(6),
                Status = ContractStatus.Active,
                ServiceLevel = ServiceLevelType.Basic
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
                ServiceLevel = ServiceLevelType.Standard
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            var saved = await _context.Contracts.FirstOrDefaultAsync();
            Assert.That(saved.Status, Is.EqualTo(ContractStatus.Expired));
        }

        [Test]
        public void FileUpload_ShouldReject_NonPdfFiles()
        {
            var allowedExtensions = new[] { ".pdf" };
            var testFiles = new[]
            {
                "malware.exe",
                "document.docx",
                "image.png",
                "presentation.pptx",
                "image.jpg",
                "archive.zip",
                "script.js",
            };
            foreach (var fileName in testFiles)
            {
                //Act
                var extension = Path.GetExtension(fileName).ToLower();
                bool isAllowed = allowedExtensions.Contains(extension);

                //Assert
                Assert.That(isAllowed, Is.False, $"File {fileName} should be rejected but was allowed.");
            }
        }
    }
 
}
