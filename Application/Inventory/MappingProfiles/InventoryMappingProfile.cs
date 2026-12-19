using Application.Inventory.Dtos;
using AutoMapper;
using System;
using System.Collections.Generic;
using Domain.Inventory.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.MappingProfiles
{
	public class InventoryMappingProfile : Profile
	{
		public InventoryMappingProfile()
		{
			CreateMap<Domain.Inventory.Entities.Inventory, InventoryDto>().ReverseMap();
			CreateMap<Item, ItemDto>().ReverseMap();
			CreateMap<Supplier, SupplierDto>().ReverseMap();
			CreateMap<DocumentType, DocumentTypeDto>().ReverseMap();
			CreateMap<Receipt, ReceiptDto>().ReverseMap();
			CreateMap<ReceiptDetail, ReceiptDetailDto>().ReverseMap();
			CreateMap<Receipt, ReceiptWithDetailsDto>()
				.ForMember(dest => dest.receiptDetailDtos, opt => opt.MapFrom(src => src.ReceiptDetails))
				.ReverseMap();
		}
	}
}
