using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.Extensions.Caching.Memory;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing; 
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Png;
using System;
using System.IO;

namespace Application.Services
{
	public class CaptchaService : ICaptchaService
	{
		private readonly IMemoryCache _cache;
		private readonly TimeSpan _ttl = TimeSpan.FromMinutes(1);
		private readonly Random _rnd = new Random();

		public CaptchaService(IMemoryCache cache)
		{
			_cache = cache;
		}

		public CaptchaDto GenerateCaptcha()
		{
			var captchaId = Guid.NewGuid().ToString("N");
			var captchaText = GenerateRandomText(4); 
			_cache.Set(captchaId, captchaText, _ttl);

			int width = 220;
			int height = 60;

			var font = SystemFonts.CreateFont("Arial", 28, FontStyle.Bold);

			using var image = new Image<Rgba32>(width, height);

			image.Mutate(ctx =>
			{
				ctx.Fill(new Rgba32(242, 243, 245));
			});

			image.Mutate(ctx =>
			{
				var pen = Pens.Solid(new Rgba32(180, 180, 180), 1);
				for (int i = 0; i < 6; i++)
				{
					var x1 = _rnd.Next(0, width);
					var y1 = _rnd.Next(0, height);
					var x2 = _rnd.Next(0, width);
					var y2 = _rnd.Next(0, height);

					ctx.Draw(pen, new Polygon(new LinearLineSegment(
						new PointF(x1, y1),
						new PointF(x2, y2)
					)));
				}
			});

			var textOptions = new RichTextOptions(font)
			{
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Origin = new PointF(width / 2f, height / 2f),
				WrappingLength = width
			};

			image.Mutate(ctx =>
			{
				ctx.DrawText(textOptions, captchaText, Color.DarkSlateGray);
			});

			image.Mutate(ctx =>
			{
				for (int i = 0; i < 100; i++)
				{
					int x = _rnd.Next(0, width);
					int y = _rnd.Next(0, height);

					image[x, y] = new Rgba32(
						(byte)_rnd.Next(0, 255),
						(byte)_rnd.Next(0, 255),
						(byte)_rnd.Next(0, 255)
					);
				}
			});

			using var ms = new MemoryStream();
			image.Save(ms, new PngEncoder());
			var base64 = Convert.ToBase64String(ms.ToArray());

			return new CaptchaDto
			{
				CaptchaId = captchaId,
				CaptchaBase64 = base64
			};
		}

		public bool ValidateCaptcha(CaptchaValidateRequestDto request)
		{
			if (request == null) return false;
			if (string.IsNullOrWhiteSpace(request.CaptchaId) || string.IsNullOrWhiteSpace(request.CaptchaText))
				return false;

			if (!_cache.TryGetValue(request.CaptchaId, out string originalText))
				return false;

			bool isValid = string.Equals(originalText, request.CaptchaText, StringComparison.OrdinalIgnoreCase);

			if (isValid)
				_cache.Remove(request.CaptchaId);

			return isValid;
		}

		private string GenerateRandomText(int length)
		{
			const string chars = "0123456789";
			var buffer = new char[length];
			for (int i = 0; i < length; i++)
				buffer[i] = chars[_rnd.Next(chars.Length)];
			return new string(buffer);
		}
	}
}
