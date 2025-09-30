using FluentValidation;
using FluentValidation.Results;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Contracts.Persistence;
using Tikecito.Application.Contracts.Repositories;
using Tikecito.Application.UseCases.Desks.Commands.CreateDesk;

namespace Tikecito.Tests.Application.UseCases.Desk
{
    [TestClass]
    public class UseCaseCreateDeskTest
    {
        private IRepositoryDesk repository;
        private IUnitWork unitWork;
        private UseCaseCreateDesk useCase;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IRepositoryDesk>();
            unitWork = Substitute.For<IUnitWork>();
            useCase = new UseCaseCreateDesk(repository, unitWork);
        }

        [TestMethod]
        public async Task Handle_CommandValid_GetIdDesk()
        {
            var command = new CommandCreateDesk { Name = "Desk 1"};

            var deskCreated = new Domain.Entities.Desk(command.Name);
            repository.AddAsync(Arg.Any<Domain.Entities.Desk>()).Returns(deskCreated);

            var result = await useCase.Handle(command);

            await repository.Received(1).AddAsync(Arg.Any<Domain.Entities.Desk>());
            await unitWork.Received(1).Persist();
            Assert.AreNotEqual(Guid.Empty, result);
        }


        [TestMethod]
        public async Task Handle_CommandNotValid_ThrowsException()
        {
            var command =new CommandCreateDesk { Name = "" };

            await repository.DidNotReceive().AddAsync(Arg.Any<Domain.Entities.Desk>());
        }

        [TestMethod]
        public async Task Handle_CommandValid_ThrowsExceptionOnRepository()
        {
            var command = new CommandCreateDesk { Name = "Desk 1" };
            repository.AddAsync(Arg.Any<Domain.Entities.Desk>()).Throws<Exception>();

            await Assert.ThrowsExceptionAsync<Exception>(async () =>
            {
                var result = await useCase.Handle(command);
            });

            await unitWork.Received(1).Reverse(); 
        }
    }
}
