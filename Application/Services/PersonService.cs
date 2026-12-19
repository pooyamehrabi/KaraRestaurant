using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using Application.Organizations.Services;
using Application.Security.Repositories;
using AutoMapper;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUserRepository _userRepository;

		public PersonService(IPersonRepository personRepository, IUserRepository userRepository)
        {
            _personRepository = personRepository;
            _userRepository = userRepository;
        }
        public async Task<OperationResult<Guid>> AddNewPerson(PersonDto person)
        {
            return await _personRepository.AddNewPerson(person);
        }

        public async Task<OperationResult<Guid>> DeletePerson(Guid personId)
        {
            return await _personRepository.DeletePerson(personId);
        }

        public async Task<List<PersonDto>> GetAllPerson()
        {
            return await _personRepository.GetAllPerson();
        }

        public async Task<List<PersonDto>> GetPersonByFilter(PersonFilterDto filter)
        {
            return await _personRepository.GetPersonByFilter(filter);
        }

		public async Task<PersonDto?> GetPersonById(Guid personId)
		{
            return await _personRepository.GetPersonById(personId);
		}

		public async Task<OperationResult<Guid>> UpdatePerson(PersonDto person)
		{
			return await _personRepository.UpdatePerson(person);
		}


		public async Task<List<PersonDto>> GetPersonsByUserIdsAsync(List<Guid> userIds)
		{
			return await _personRepository.GetPersonsByUserIdsAsync(userIds);
		}
	}
}
