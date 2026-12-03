using Microsoft.EntityFrameworkCore;
using SportBooking.Application.Common.Exceptions;
using SportBooking.Application.Common.Interfaces;
using SportBooking.Application.Fields.Dtos;
using SportBooking.Application.Venues.Dtos;
using SportBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.Venues
{
    public class VenueService : IVenueService
    {
        public readonly IApplicationDbContext _ctx;
        public readonly IImageStorageService _img;

        public VenueService(IApplicationDbContext ctx, IImageStorageService img)
        {
            _ctx = ctx;
            _img = img;
        }

        public async Task<VenueDto> CreateVenueAsync(int OwnerId, CreateVenueDto dto, CancellationToken ct = default)
        {
            var venue = new Venue
            {
                OwnerId = OwnerId,
                Name = dto.Name,
                Address = dto.Address,
                Phone = dto.Phone,
                OpenTime = dto.OpenTime,
                CloseTime = dto.CloseTime,
                IsActive = true
            };
            await _ctx.Venues.AddAsync(venue, ct);
            await _ctx.SaveChangesAsync(ct);

            return new VenueDto(
                venue.Id,
                venue.Name,
                venue.Address,
                venue.Phone,
                venue.OpenTime,
                venue.CloseTime,
                0,
                null,
                null);
        }

        public async Task<VenueDto> EditVenueAsync(int id, UpdateVenueDto dto, CancellationToken ct = default)
        {
            var venue = await _ctx.Venues
                            .Include(v => v.Fields)
                                .ThenInclude(f => f.Prices)
                            .FirstOrDefaultAsync(v => v.Id == id && v.IsActive, ct) ?? throw new NotFoundException("Không tìm thấy sân");

            venue.Name = dto.Name;
            venue.Address = dto.Address;
            venue.Phone = dto.Phone;
            venue.OpenTime = dto.OpenTime;
            venue.CloseTime = dto.CloseTime;

            try
            {
                await _ctx.SaveChangesAsync(ct);

            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Cập nhật cụm sân thất bại do xung đột đồng thời.");
            }

             var activeFields = venue.Fields.Where(f => f.IsActive).ToList();

            return new VenueDto(
                    venue.Id,
                    venue.Name,
                    venue.Address,
                    venue.Phone,
                    venue.OpenTime,
                    venue.CloseTime,
                    activeFields.Count,
                    activeFields.SelectMany(f => f.Prices).Min(p => (decimal?)p.Price),
                    activeFields
                        .Where(f => f.ImageUrl != null)
                        .OrderBy(f => f.Id)
                        .Select(f => f.ImageUrl)
                        .FirstOrDefault());
        }
        

        public async Task<IReadOnlyList<VenueDto>> GetAllAsync(CancellationToken ct = default)
        {
            var query = _ctx.Venues
           .AsNoTracking()
           .Where(v => v.IsActive);

            return await query
                .OrderBy(v => v.Name)
                .ThenBy(v => v.Id)
                .Select(v => new VenueDto(
                    v.Id,
                    v.Name,
                    v.Address,
                    v.Phone,
                    v.OpenTime,
                    v.CloseTime,
                    v.Fields.Count(f => f.IsActive),
                    v.Fields
                        .Where(f => f.IsActive)
                        .SelectMany(f => f.Prices)
                        .Min(p => (decimal?)p.Price),
                    v.Fields
                        .Where(f => f.IsActive && f.ImageUrl != null)
                        .OrderBy(f => f.Id)
                        .Select(f => f.ImageUrl)
                        .FirstOrDefault()))
                .ToListAsync(ct);
        }


        public async Task<VenueDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
        {
            var venue = await _ctx.Venues
                                    .AsNoTracking()
                                    .Include(v => v.Fields.Where(f => f.IsActive).OrderBy(f => f.Name))
                                    .FirstOrDefaultAsync(v => v.Id == id && v.IsActive, ct);

            return venue is null ? null : ToDto(venue);
        }
        private static VenueDetailDto ToDto(Venue v) => new(
            v.Id, v.Name, v.Address, v.Phone, v.OpenTime, v.CloseTime,
            v.Fields
                .Select(f => new FieldDto(f.Id, v.Name, f.Name, f.FieldType,f.IsActive ,f.ImageUrl))
                .ToList());

        public async Task<VenueDto> DeleteVenueAsync(int id, CancellationToken ct = default)
        {
            var venue = await _ctx.Venues
                .Include(v => v.Fields)
                .FirstOrDefaultAsync(v => v.Id == id, ct) ?? throw new InvalidOperationException("Không tìm thấy sân");
            _ctx.Venues.Remove(venue);
            await _ctx.SaveChangesAsync(ct);
            return new VenueDto(venue.Id, venue.Name, venue.Address, venue.Phone, venue.OpenTime, venue.CloseTime, 0, null, null);
        }
    }
}
