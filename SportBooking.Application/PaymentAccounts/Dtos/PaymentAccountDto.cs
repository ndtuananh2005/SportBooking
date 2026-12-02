using SportBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.PaymentAccounts.Dtos
{
    public record PaymentAccountDto(
         int Id,
         int VenueId ,
         string Owner ,
         string BankBin ,
         string BankName ,
         string AccountNumber ,
         string AccountName ,
         string? QrImageUrl ,
         bool IsDefault ,
         bool IsActive ,
         DateTime CreatedAt 
         
        );
    
}
