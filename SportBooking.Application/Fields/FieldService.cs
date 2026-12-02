using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SportBooking.Application.Common.Exceptions;
using SportBooking.Application.Common.Interfaces;
using SportBooking.Application.FieldPrices.Dtos;
using SportBooking.Application.Fields.Dtos;
using SportBooking.Domain.Entities;
using SportBooking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.Fields
{
    public class FieldService : IFieldService
    {
        public readonly IApplicationDbContext _ctx;
        public readonly IImageStorageService _img;

        public FieldService(IApplicationDbContext ctx, IImageStorageService img)
        {
            _ctx = ctx;
            _img = img;
        }
        public async Task<FieldDetailDto?> GetAllAsync(int id, CancellationToken ct = default)
        {
            var field = await _ctx.Fields
             .AsNoTracking()
             .Include(f => f.Venue)
             .Include(f => f.Prices.OrderBy(p => p.DayType).ThenBy(p => p.StartTime))
             .FirstOrDefaultAsync(f => f.Id == id && f.IsActive && f.Venue.IsActive, ct);

            return field is null ? null : ToDto(field);
        }
        private static FieldDetailDto ToDto(Field f) => new(
        f.Id, f.Venue.Name, f.Name, f.FieldType,f.IsActive, f.ImageUrl,
        f.Prices
            .Select(p => new FieldPriceDto(p.Id,p.FieldId, p.StartTime, p.EndTime, p.DayType, p.Price))
            .ToList());

        private static FieldDto ToDto1(Field field) => new
        (
            field.Id,
            field.Venue.Name,
            field.Name,
            field.FieldType,
            field.IsActive,
            field.ImageUrl
        );
        public async Task<FieldDto> CreateFieldAsync(int venueId, CreateFieldDto dto, CancellationToken ct = default)
        {
            var venueexists = await _ctx.Fields
                .FirstOrDefaultAsync(x => x.VenueId == venueId) ?? throw new NotFoundException("Không tìm thấy sân cha");
            
            string? uploadedImageUrl = null;
            if (dto.ImageContent != null && !string.IsNullOrWhiteSpace(dto.OriginalFileName))
            {
                uploadedImageUrl = await _img.UploadImageAsync(
                    dto.ImageContent,
                    dto.OriginalFileName,
                    "fields",
                    ct);
            }
            var model = new Field
            {
                VenueId = venueId,
                Name = dto.Name.Trim(),
                FieldType = dto.FieldType,
                IsActive = dto.IsActive,
                ImageUrl = uploadedImageUrl
            };

            _ctx.Fields.Add(model);

            await _ctx.SaveChangesAsync();

            return ToDto1(model);
        }

        public async Task<FieldDto> EditFieldAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<FieldDto> DeleteFieldAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<FieldDto>> GetAllFieldsAsync(CancellationToken ct = default)
        {
            return await _ctx.Fields
                        .AsNoTracking()
                        .Select(f => new FieldDto(
                            f.Id,
                            f.Venue.Name,
                            f.Name,
                            f.FieldType,
                            f.IsActive,
                            f.ImageUrl))
        .ToListAsync(ct);
        }

        public async Task<FieldDto> ToggleFieldActiveStatusAsync(int id, CancellationToken ct = default)
        {
            var field = await _ctx.Fields
                .FirstOrDefaultAsync(f => f.Id == id, ct)
                ?? throw new NotFoundException("Không tìm thấy sân");
            field.IsActive = !field.IsActive;
            await _ctx.SaveChangesAsync(ct);
            return ToDto1(field);
        }

        public async Task<FieldDto?> GetFieldsByIdAsync(int id, CancellationToken ct = default)
        {
            var field = await _ctx.Fields
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id, ct);
            return field is null ? null : ToDto1(field);
        }

        public async Task<IReadOnlyList<FieldPriceDto>> GetFieldPricesAsync(int fieldId, CancellationToken ct = default)
        {
            var prices = await _ctx.FieldPrices
                .AsNoTracking()
                .Where(p => p.FieldId == fieldId)
                .OrderBy(p => p.DayType)
                .ThenBy(p => p.StartTime)
                .Select(p => new FieldPriceDto(
                    p.Id,
                    p.FieldId,
                    p.StartTime,
                    p.EndTime,
                    p.DayType,
                    p.Price))
                .ToListAsync(ct);

            return prices;
        }
    }
}
