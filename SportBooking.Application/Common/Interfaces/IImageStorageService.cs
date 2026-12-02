using System;
using System.Collections.Generic;
using System.Text;

namespace SportBooking.Application.Common.Interfaces
{
    public interface IImageStorageService
    {
        Task<string> UploadImageAsync(
        Stream content,
        string originalFileName,
        string folder,
        CancellationToken ct = default);

        Task DeleteImageAsync(string url, CancellationToken ct = default);
    }
}
