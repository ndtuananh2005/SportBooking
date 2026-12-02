using Microsoft.EntityFrameworkCore;
using SportBooking.Application.Bookings.Dtos;
using SportBooking.Application.Common.Interfaces;
using SportBooking.Application.PaymentAccounts.Dtos;
using SportBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using SportBooking.Application.Common.Exceptions;

namespace SportBooking.Application.PaymentAccounts
{
    public class PaymentAccountService : IPaymentAccountService
    {
        public IApplicationDbContext _db;

        public PaymentAccountService(IApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<PaymentAccountDto> CretePayAccAsync(CreatePaymentAccDto dto, CancellationToken ct = default)
        {
            var item = await _db.VenuePayment.FirstOrDefaultAsync(x => x.VenueId == dto.venueId);
            throw new NotFoundException("K tin thay");
        }
        private PaymentAccountDto ToDto(VenuePaymentAccount acc) => new PaymentAccountDto(acc.Id, acc.VenueId, acc.Venue.Owner.FullName, acc.BankBin, acc.BankName,acc.AccountNumber, acc.AccountName,
            acc.QrImageUrl, acc.IsDefault, acc.IsActive, acc.CreatedAt);
    }
}
