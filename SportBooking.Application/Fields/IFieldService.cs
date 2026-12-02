using SportBooking.Application.FieldPrices.Dtos;
using SportBooking.Application.Fields.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.Fields
{
    public interface IFieldService
    {
        Task<IReadOnlyList<FieldDto>> GetAllFieldsAsync(CancellationToken ct = default);
        Task<FieldDto?> GetFieldsByIdAsync(int id, CancellationToken ct = default);
        Task<FieldDetailDto?> GetAllAsync(int id, CancellationToken ct = default);
        Task<FieldDto> CreateFieldAsync(int id,CreateFieldDto dto, CancellationToken ct = default);
        Task<FieldDto> EditFieldAsync(int id, CancellationToken ct = default);
        Task<FieldDto> DeleteFieldAsync(int id, CancellationToken ct = default);
        Task<FieldDto> ToggleFieldActiveStatusAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<FieldPriceDto>> GetFieldPricesAsync(int fieldId, CancellationToken ct = default);

    }
}
