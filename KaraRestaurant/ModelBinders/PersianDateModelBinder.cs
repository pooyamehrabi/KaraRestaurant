using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace KaraRestaurant.ModelBinders
{
	public class PersianDateModelBinder : IModelBinder
	{
		private const string Pattern = "yyyy/MM/dd";

		public Task BindModelAsync(ModelBindingContext bindingContext)
		{
			var valResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			if (valResult == ValueProviderResult.None)
				return Task.CompletedTask;

			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valResult);

			var value = valResult.FirstValue?.Trim();
			if (string.IsNullOrEmpty(value))
			{
				bindingContext.Result = ModelBindingResult.Success(null);
				return Task.CompletedTask;
			}

			try
			{
				var parts = value.Split('/');
				if (parts.Length != 3)
					throw new FormatException();

				int year = int.Parse(parts[0]);
				int month = int.Parse(parts[1]);
				int day = int.Parse(parts[2]);

				var pc = new PersianCalendar();
				DateTime dt = pc.ToDateTime(year, month, day, 0, 0, 0, 0);

				bindingContext.Result = ModelBindingResult.Success(dt);
			}
			catch
			{
				bindingContext.ModelState
					.TryAddModelError(bindingContext.ModelName,
					  "فرمت تاریخ باید yyyy/MM/dd باشد");
				bindingContext.Result = ModelBindingResult.Failed();
			}

			return Task.CompletedTask;
		}
	}
}
