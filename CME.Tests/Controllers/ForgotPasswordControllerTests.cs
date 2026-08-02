using CME.Controllers;
using CME.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using MongoDB.Driver;
using Xunit;

namespace CME.Tests.Controllers
{
    public class ForgotPasswordControllerTests
    {
        private readonly ForgotPasswordController _controller;

        public ForgotPasswordControllerTests()
        {
            var clientMock = new Mock<IMongoClient>();
            var dbMock = new Mock<IMongoDatabase>();
            var collectionMock = new Mock<IMongoCollection<CME.Model.User>>();

            clientMock.Setup(c => c.GetDatabase(It.IsAny<string>(), null)).Returns(dbMock.Object);
            dbMock.Setup(d => d.GetCollection<CME.Model.User>(It.IsAny<string>(), null)).Returns(collectionMock.Object);

            var configMock = new Mock<IConfiguration>();
            var sectionMock = new Mock<IConfigurationSection>();
            sectionMock.Setup(s => s.Value).Returns("CME");
            configMock.Setup(c => c.GetSection("MongoDb:DatabaseName")).Returns(sectionMock.Object);

            var service = new ForgotPasswordService(clientMock.Object, configMock.Object);
            _controller = new ForgotPasswordController(service);
        }

        [Fact]
        public void Controller_Instantiates_Successfully()
        {
            Assert.NotNull(_controller);
        }
    }
}
