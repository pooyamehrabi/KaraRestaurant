using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace KaraRestaurant.ModelBinders
{
	public class PersianDateModelBinderProvider : IModelBinderProvider
	{
		public IModelBinder? GetBinder(ModelBinderProviderContext context)
		{
			if (context == null)
				throw new ArgumentNullException(nameof(context));

			var type = context.Metadata.ModelType;
			if (type == typeof(DateTime) || type == typeof(DateTime?))
			{
				return new BinderTypeModelBinder(typeof(PersianDateModelBinder));
			}

			return null;
		}
	}
}
