using Application.Security.Dtos;
using Application.Security.Repositories;
using Application.Security.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class FunctionService : IFunctionService
	{
		private readonly IFunctionRepository _functionRepository;
		public FunctionService(IFunctionRepository functionRepository)
		{
			_functionRepository = functionRepository;
		}

		public async Task<OperationResult<int>> AddNewFunction(FunctionDto function)
		{
			return await _functionRepository.AddNewFunction(function);
		}

		public async Task<OperationResult<int>> DeleteFunction(int functionId)
		{
			return await _functionRepository.DeleteFunction(functionId);
		}

		public async Task<List<FunctionDto>> GetAllFunction()
		{
			return await _functionRepository.GetAllFunction();
		}

		public async Task<List<FunctionDto>> GetFunctionByFilter(FunctionFilterDto filter)
		{
			return await _functionRepository.GetFunctionByFilter(filter);
		}

		public async Task<FunctionDto?> GetFunctionById(int functionId)
		{
			return await _functionRepository.GetFunctionById(functionId);
		}

		public async Task<OperationResult<int>> UpdateFunction(FunctionDto function)
		{
			return await _functionRepository.UpdateFunction(function);
		}
	}
}
