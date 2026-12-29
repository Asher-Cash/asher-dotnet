using System.Text.Json;
using Asher.Models;
using Xunit;

namespace Asher.Tests;

public class ModelTests
{
    private const string Fees = """
        {"fee_bearer":"merchant","base_amount":2000,"platform_fee":30,"vat_amount":2.25,"vat_percent":7.5,"processing_fee":0,"total_charged":2000,"merchant_settlement":1967.75}
        """;

    [Fact]
    public void Transaction_ReadsReceivedConversionAndFees()
    {
        var tx = JsonSerializer.Deserialize<Transaction>(
            $$"""{"id":1,"amount":1.5,"received_amount":1.6,"conversion_rate":1460,"conversion_ngn":2190,"fees":{{Fees}}}""")!;

        Assert.Equal(1.6, tx.ReceivedAmount);
        Assert.Equal(1460, tx.ConversionRate);
        Assert.Equal(2190, tx.ConversionNgn);
        Assert.Equal("merchant", tx.Fees!.FeeBearer);
        Assert.Equal(2.25, tx.Fees.VatAmount);
        Assert.Equal(1967.75, tx.Fees.MerchantSettlement);
    }

    [Fact]
    public void Transaction_NullFees_StaysNull()
    {
        var tx = JsonSerializer.Deserialize<Transaction>("""{"id":1,"amount":1.5,"fees":null}""")!;

        Assert.Null(tx.Fees);
        Assert.Null(tx.ReceivedAmount);
    }

    [Fact]
    public void Event_ReadsLivemodeAndPaymentData()
    {
        var evt = JsonSerializer.Deserialize<Event>(
            $$"""{"id":"evt_1","type":"payment.succeeded","created":1,"livemode":true,"data":{"amount":1.5,"received_amount":1.6,"surplus_amount":0.1,"fees":{{Fees}} } }""")!;
        var data = evt.GetData<EventData>()!;

        Assert.True(evt.Livemode);
        Assert.Equal(1.6, data.ReceivedAmount);
        Assert.Equal(0.1, data.SurplusAmount);
        Assert.Equal(30, data.Fees!.PlatformFee);
    }

    [Fact]
    public void InvoiceAndPaymentLink_ReadProduct()
    {
        var invoice = JsonSerializer.Deserialize<Invoice>("""{"id":1,"product_id":7,"product_name":"Shoes"}""")!;
        var link = JsonSerializer.Deserialize<PaymentLink>("""{"id":1,"product_id":7,"product_name":"Shoes"}""")!;

        Assert.Equal((7L, "Shoes"), (invoice.ProductId!.Value, invoice.ProductName));
        Assert.Equal((7L, "Shoes"), (link.ProductId!.Value, link.ProductName));
    }

    [Fact]
    public void Customer_ReadsLocalTotal()
    {
        var customer = JsonSerializer.Deserialize<Customer>("""{"id":1,"total_spent_local":2190.5}""")!;

        Assert.Equal(2190.5, customer.TotalSpentLocal);
    }
}
