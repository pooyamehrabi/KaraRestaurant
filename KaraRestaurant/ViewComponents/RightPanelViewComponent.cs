using Application.Security.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;

namespace KaraRestaurant.ViewComponents
{
	public class RightPanelViewComponent : ViewComponent
	{
		private readonly IFunctionAccessService _functionAccessService;

		public RightPanelViewComponent(IFunctionAccessService functionAccessService)
		{
			_functionAccessService = functionAccessService;
		}

		public async Task<IViewComponentResult> InvokeAsync(Guid userId)
		{
			var menus = await _functionAccessService.GetUserFunctionAsync(userId);
			return View(menus.Data);
		}
	}
}
