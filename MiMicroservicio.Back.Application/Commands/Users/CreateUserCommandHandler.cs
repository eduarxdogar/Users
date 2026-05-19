using MediatR;
using Microservicio.Back.Domain.Entities;
using Microservicio.Back.Domain.Repositories;

namespace MiMicroservicio.Back.Application.Commands.Users;

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;

    

    public CreateUserCommandHandler(IUserRepository userRepository)
        {

        _userRepository = userRepository;

        }

    public async Task<Guid> Handle(CreateUserCommand resquest, CancellationToken cancellationToken)
    {
        var paramnetros = new User.ParameterCreate(Guid.NewGuid(), resquest.Name, resquest.Email);
        var nuevoUsuario = User.Create(paramnetros);

        await _userRepository.CreateAsync(nuevoUsuario);

        return nuevoUsuario.id;

    }


    }

