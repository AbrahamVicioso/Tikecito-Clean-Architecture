using FluentValidation;
using FluentValidation.Results;
using Tikecito.Application.Exceptions;

namespace Tikecito.Application.Utilities.Mediator
{
    public class MediatorSimple : IMediator
    {
        private readonly IServiceProvider serviceProvider;

        public MediatorSimple(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var typeValidator = typeof(IValidator<>)
                .MakeGenericType(request.GetType());

            var validator = serviceProvider.GetService(typeValidator);

            if (validator is not null)
            {
                var validatorMethod = typeValidator.GetMethod("ValidateAsync")!;

                var validateTask = (Task)validatorMethod!
                    .Invoke(validator, new Object[] {request, CancellationToken.None })!;

                await validateTask.ConfigureAwait(false);

                var result = validateTask.GetType().GetProperty("Result");

                var validationResult = (ValidationResult)result!.GetValue(validateTask)!;

                if (!validationResult.IsValid)
                {
                    throw new Exceptions.ValidationException(validationResult);
                }
            }

            var useCaseType = typeof(IRequestHandler<,>)
                .MakeGenericType(request.GetType(), typeof(TResponse));

            var useCase = serviceProvider.GetService(useCaseType);

            if (useCase is null)
            {
                throw new MediatorException($"No handler registered for {useCaseType.Name}");
            }

            var method = useCaseType.GetMethod("Handle")!;
            return await (Task<TResponse>)method.Invoke(useCase, new object[] {request})!;

        }
    }
}
