using Application.Organizations.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Repositories
{
    public interface IPersonRepository
    {
        Task<OperationResult<Guid>> AddNewPerson(PersonDto person);
        Task<OperationResult<Guid>> UpdatePerson(PersonDto person);
        Task<OperationResult<Guid>> DeletePerson(Guid PersonId);
        Task<List<PersonDto>> GetAllPerson();
        Task<List<PersonDto>> GetPersonByFilter(PersonFilterDto filter);
		Task<PersonDto?> GetPersonById(Guid personId);
		Task<List<PersonDto>> GetPersonsByUserIdsAsync(List<Guid> userIds);
	}
}
