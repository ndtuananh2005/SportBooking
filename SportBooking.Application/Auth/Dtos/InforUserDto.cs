using SportBooking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.Auth.Dtos
{
    public record InforUserDto(
         int Id ,
         string Email ,
         string Phone ,
         UserRole Role,
         string CreatedAt );
    
}
