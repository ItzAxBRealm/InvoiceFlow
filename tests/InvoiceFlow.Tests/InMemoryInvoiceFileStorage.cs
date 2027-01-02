using System.Collections.Concurrent;
using InvoiceFlow.Application.Invoices;

namespace InvoiceFlow.Tests;

public class InMemoryInvoiceFileStorage : IInvoiceFileStorage
{
    public ConcurrentDictionary<string, byte[]> Files { get; } = new();

    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        using var copy = new MemoryStream();
        await content.CopyToAsync(copy, cancellationToken);
        Files[path] = copy.ToArray();
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        Files.TryRemove(path, out _);
        return Task.CompletedTask;
    }
}
