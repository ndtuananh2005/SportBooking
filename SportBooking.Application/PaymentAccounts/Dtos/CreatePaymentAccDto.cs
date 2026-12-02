using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.PaymentAccounts.Dtos
{
    public record CreatePaymentAccDto(
        int venueId,
        string Bankbin,
        string BankName,
        string AccountNumber,
        string AccountName,
        bool isDefault = false
        );
    
}
