namespace Application.Contracts;

public interface IPDFService
{
    Task<byte[]> BuildPdfAsync(Guid id, CancellationToken ct = default);
}
