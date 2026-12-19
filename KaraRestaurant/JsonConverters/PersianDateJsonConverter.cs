using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KaraRestaurant.JsonConverters
{
	public class PersianDateJsonConverter : JsonConverter<DateTime?>
	{
		private readonly PersianCalendar _pc = new PersianCalendar();

		public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (reader.TokenType == JsonTokenType.Null) return null;

			var str = reader.GetString()?.Trim();
			if (string.IsNullOrEmpty(str)) return null;

			// پشتیبانی از فرمت میلادی ISO: yyyy-MM-dd
			if (str.Contains("-"))
			{
				if (DateTime.TryParseExact(str, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gDate))
					return DateTime.SpecifyKind(gDate, DateTimeKind.Local);

				throw new JsonException($"فرمت تاریخ میلادی نامعتبر: {str}");
			}

			// پشتیبانی از فرمت شمسی: yyyy/MM/dd
			var parts = str.Split('/');
			if (parts.Length != 3)
				throw new JsonException("فرمت تاریخ باید yyyy/MM/dd یا yyyy-MM-dd باشد");

			if (!int.TryParse(parts[0], out int y) ||
				!int.TryParse(parts[1], out int m) ||
				!int.TryParse(parts[2], out int d))
				throw new JsonException("فرمت تاریخ باید yyyy/MM/dd باشد");

			try
			{
				var dt = _pc.ToDateTime(y, m, d, 0, 0, 0, 0);
				return DateTime.SpecifyKind(dt, DateTimeKind.Local); // مشخص کردن منطقه محلی
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new JsonException("تاریخ وارد شده معتبر نیست (مانند ماه یا روز نامعتبر)");
			}
			catch
			{
				throw new JsonException("فرمت تاریخ باید yyyy/MM/dd باشد");
			}
		}

		public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
		{
			if (value.HasValue)
			{
				// اینجا بستگی داره خروجی رو همیشه شمسی بدی یا میلادی
				var pc = new PersianCalendar();
				var date = value.Value;

				// خروجی به فرمت شمسی
				var persianDate = $"{pc.GetYear(date)}/{pc.GetMonth(date):00}/{pc.GetDayOfMonth(date):00}";
				writer.WriteStringValue(persianDate);
			}
			else
			{
				writer.WriteNullValue();
			}
		}
	}
}
