using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Tikecito.Application.Contracts.Repositories;
using Tikecito.Application.Exceptions;
using Tikecito.Application.UseCases.Desks.Queries.GetDetailDesk;
using Tikecito.Domain.Entities;

namespace Tikecito.Tests.Application.UseCases.Desk
{
    [TestClass]
    public class UseCaseGetDetailDeskTest
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IRepositoryDesk repository;
        private UseCaseGetDetailDesk useCase;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IRepositoryDesk>();
            useCase = new UseCaseGetDetailDesk(repository);
        }

        [TestMethod]
        public async Task Handle_DeskExists_ReturnsDeskDetailDTO()
        {
            var desk = new Tikecito.Domain.Entities.Desk("Desk A");
            var id = desk.Id;

            var query = new QueryGetDetailDesk { Id = id };

            repository.GetByIdAsync(id).Returns(desk);

            var result = await useCase.Handle(query);

            Assert.IsNotNull(result);
            Assert.AreEqual(desk.Id, result.Id);
            Assert.AreEqual(desk.Name, result.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_DeskDoesNotExist_ThrowsNotFoundException()
        {
            var id = Guid.NewGuid();
            var query = new QueryGetDetailDesk { Id = id };
            repository.GetByIdAsync(id).ReturnsNull();
            await useCase.Handle(query);
        }
    }
}
