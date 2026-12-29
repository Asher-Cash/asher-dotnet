using System.Net;
using Asher.Models;
using Xunit;

namespace Asher.Tests;

public class UpdateTests
{
    [Fact]
    public async Task CustomerUpdate_SendsOnlyGivenFields()
    {
        var api = new FakeApi("""{"status":true,"customer":{"id":7,"email":"ada@example.com"}}""");

        var customer = await api.Client.Customers.UpdateAsync(
            7, new CustomerUpdateOptions { Email = "ada@example.com", Phone = "2348012345678" });

        Assert.Equal(7, customer.Id);
        Assert.Equal("PUT /v1/customers/7", api.Request);
        Assert.False(api.HadIdempotencyKey);
        Assert.Equal("""{"email":"ada@example.com","phone":"2348012345678"}""", api.Body);
    }

    [Fact]
    public async Task PaymentLinkUpdate_SendsOnlyGivenFields()
    {
        var api = new FakeApi("""{"status":true,"payment_link":{"id":9,"title":"Hoodie"}}""");

        var link = await api.Client.PaymentLinks.UpdateAsync(
            9, new PaymentLinkUpdateOptions { Title = "Hoodie", ProductId = 0 });

        Assert.Equal(9, link.Id);
        Assert.Equal("PUT /v1/payment-links/9", api.Request);
        Assert.False(api.HadIdempotencyKey);
        Assert.Equal("""{"title":"Hoodie","product_id":0}""", api.Body);
    }

    /// <summary>Answers every request with one body and records the last request.</summary>
    private sealed class FakeApi : HttpMessageHandler
    {
        private readonly string _reply;

        public FakeApi(string reply)
        {
            _reply = reply;
            Client = new AsherClient("sk_test_x", new AsherClientOptions { HttpClient = new HttpClient(this) });
        }

        public AsherClient Client { get; }

        public string? Request { get; private set; }

        public string? Body { get; private set; }

        public bool HadIdempotencyKey { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = $"{request.Method} {request.RequestUri!.AbsolutePath}";
            HadIdempotencyKey = request.Headers.Contains("Idempotency-Key");
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_reply) };
        }
    }
}
