using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Repositories;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Commands.Classes
{
    internal sealed class UpdateClassPriceCommandHandler : IRequestHandler<UpdateClassPriceCommand, Result<Guid, AppError>>
    {
        private readonly ISurfClassRepository _surfClassRepository;

        public UpdateClassPriceCommandHandler(ISurfClassRepository surfClassRepository)
        {
            _surfClassRepository = surfClassRepository;
        }

        public async ValueTask<Result<Guid, AppError>> Handle(UpdateClassPriceCommand request, CancellationToken cancellationToken)
        {
            var surfClass = await _surfClassRepository.GetByIdAsync(request.ClassId, cancellationToken);
            if (surfClass is null)
                return Result.Failure<Guid, AppError>(AppError.NotFound("Class not found."));

            surfClass.UpdatePrice(request.Price);
            await _surfClassRepository.Update(surfClass);

            return Result.Success<Guid, AppError>(surfClass.Id);
        }
    }
}
