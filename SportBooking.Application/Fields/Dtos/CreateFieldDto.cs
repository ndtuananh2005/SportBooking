using System;
using System.Collections.Generic;
using System.Text;
using SportBooking.Domain.Enums;

namespace SportBooking.Application.Fields.Dtos
{
    public record CreateFieldDto(
        string Name,
        FieldType FieldType,
        Stream? ImageContent = null,
        string? OriginalFileName = null,
        bool IsActive = true
        );
    
}
