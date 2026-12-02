using SportBooking.Application.Bookings.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using SportBooking.Application.PaymentAccounts.Dtos;

namespace SportBooking.Application.PaymentAccounts
{
    public interface IPaymentAccountService
    {
        Task<PaymentAccountDto> CretePayAccAsync(CreatePaymentAccDto dto, CancellationToken ct = default);

    }
}
