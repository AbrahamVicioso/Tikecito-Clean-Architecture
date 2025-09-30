using FluentValidation;
using Microsoft.Testing.Platform.Requests;
using NSubstitute;
using NSubstitute.ReceivedExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Exceptions;
using Tikecito.Application.Utilities.Mediator;

namespace Tikecito.Tests.Application.Util.Mediator
{
    [TestClass]
    public class MediatorSimpleTest
    {
        public class RequestDummy : IRequest<string> {
            public required string Name { get; set; }
        }

        public class HandlerDummy : IRequestHandler<RequestDummy, string>
        {
            public Task<string> Handle(RequestDummy request)
            {
                return Task.FromResult("Correct Response");
            }
        }

        public class ValidatorDummy : AbstractValidator<RequestDummy>
        {
            public ValidatorDummy()
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage("{Name} cannot be empty")
                    .NotNull().WithMessage("{Name} cannot be null");
            }
        }

        [TestMethod]
        public async Task Send_CallHandlerMethod()
        {
            var request = new RequestDummy{ Name = "Desk 1"};

            var useCaseMock = Substitute.For<IRequestHandler<RequestDummy, string>>();

            var serviceProviderMock = Substitute.For<IServiceProvider>();

            serviceProviderMock
                .GetService(typeof(IRequestHandler<RequestDummy, string>))
                .Returns(useCaseMock);

            var mediator = new MediatorSimple(serviceProviderMock);

            var result = await mediator.Send(request);

            await useCaseMock.Received(1).Handle(request);

        }

        [TestMethod]
        [ExpectedException(typeof(MediatorException))]
        public async Task Send_CallHandlerMethod_ThrowException()
        {
            var request = new RequestDummy { Name = "Desk 1" };

            var useCaseMock = Substitute.For<IRequestHandler<RequestDummy, string>>();

            var serviceProviderMock = Substitute.For<IServiceProvider>();

            var mediator = new MediatorSimple(serviceProviderMock);

            var result = await mediator.Send(request);

        }

        [TestMethod]
        public async Task Send_CommandNotValid_ThrowsException()
        {
            var request = new RequestDummy { Name = "" };
            var serviceProviderMock = Substitute.For<IServiceProvider>();
            var validator = new ValidatorDummy();
            var useCaseMock = Substitute.For<IRequestHandler<RequestDummy, string>>();

            serviceProviderMock
                .GetService(typeof(IValidator<RequestDummy>))
                    .Returns(validator);

            serviceProviderMock
                .GetService(typeof(IRequestHandler<RequestDummy, string>))
                .Returns(useCaseMock);

            var mediator = new MediatorSimple(serviceProviderMock);

            await Assert.ThrowsExceptionAsync<Tikecito.Application.Exceptions.ValidationException>
            (async () => {
                    await mediator.Send(request);
            });
        }
    }
}
