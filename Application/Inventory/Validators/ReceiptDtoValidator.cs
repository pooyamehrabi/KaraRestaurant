using Application.Inventory.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Validators
{
	public class ReceiptDtoValidator : AbstractValidator<ReceiptWithDetailsDto>
	{
		public ReceiptDtoValidator()
		{
			RuleFor(r => r.ReceiptNo)
				.NotEmpty()
				.WithMessage("وارد کردن شماره رسید الزامی است")
				.GreaterThan(0).WithMessage("شماره رسید باید بزرگتر از صفر باشد.");

			RuleFor(r => r.InventoryId)
				.NotEmpty()
				.WithMessage("انتخاب انبار الزامی است");

			RuleFor(r => r.DocumentTypeId)
				.NotEmpty()
				.WithMessage("انتخاب نوع رسید الزامی است");

			RuleFor(r => r.SupplierId)
				.NotEmpty()
				.WithMessage("انتخاب تامین کننده الزامی است");

			RuleFor(r => r.ReceiptDate)
				.NotNull()
				.WithMessage("وارد کردن تاریخ رسید الزامی است")
				.Must(date => date.GetValueOrDefault().Date <= DateTime.Now.Date)
				.WithMessage("تاریخ رسید نمی‌تواند بعد از امروز باشد");

			// ------- ReceiptDetail rules ------
			RuleFor(r => r.receiptDetailDtos)
				.NotEmpty().WithMessage("جزئیات رسید اجباری است.");

			RuleForEach(r => r.receiptDetailDtos).SetValidator(new ReceiptDetailDtoValidator());
		}
	}

	// Validator for ReceiptDetailDto
	public class ReceiptDetailDtoValidator : AbstractValidator<ReceiptDetailDto>
	{
		public ReceiptDetailDtoValidator()
		{
			RuleFor(d => d.ItemId)
				.NotEmpty().WithMessage("انتخاب کالا الزامی است");

			RuleFor(d => d.Amount)
				.NotEmpty().WithMessage("وارد کردن مقدار کالا الزامی است")
				.GreaterThan(0).WithMessage("مقدار کالا باید بزرگتر از صفر باشد.");

			RuleFor(d => d.Unit)
				.NotEmpty().WithMessage("انتخاب واحد اندازه گیری کالا الزامی است");
		}
	}

}
