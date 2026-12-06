using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.UnitTests;

public class RequestTests
{
	private static JObject Body(StubHandler stub) => JObject.Parse(stub.Bodies.Single());

	[Test]
	public async Task SendsTheInputAsVariablesWithoutUnsetMembers()
	{
		var stub = new StubHandler();

		await TestClient.Create(stub).Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
		{
			PaymentMethodId = "payment-method",
			Transaction = new TransactionInput { Amount = "10.00", OrderId = "order-1" }
		});

		var variables = (JObject)Body(stub)["variables"]!;
		Assert.That(variables.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo(
			"{\"input\":{\"paymentMethodId\":\"payment-method\",\"transaction\":{\"amount\":\"10.00\",\"orderId\":\"order-1\"}}}"));
	}

	[Test]
	public async Task LeavesOutOptionalVariables()
	{
		var stub = new StubHandler();

		await TestClient.Create(stub).Transactions.SearchAsync(new TransactionSearchInput(), first: 10);

		var variables = (JObject)Body(stub)["variables"]!;
		Assert.That(variables.Properties().Select(property => property.Name), Is.EqualTo(new[] { "input", "first" }));
	}

	[Test]
	public async Task ReplacesTheDefaultSelection()
	{
		var stub = new StubHandler();

		await TestClient.Create(stub).Customers.CreateCustomerAsync(
			requestOptions: new BraintreeRequestOptions { Selection = "customer { id }" });

		Assert.That((string)Body(stub)["query"]!, Is.EqualTo(
			"mutation CreateCustomer($input: CreateCustomerInput) { createCustomer(input: $input) {\ncustomer { id }\n} }"));
	}

	[Test]
	public async Task SendsAWrittenDocumentAndReadsTheData()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "{\"data\":{\"node\":{\"id\":\"abc\"}}}"));

		var response = await TestClient.Create(stub).GraphQL.SendAsync<JObject>(
			"query($id: ID!) { node(id: $id) { id } }", new { id = "abc" });

		Assert.Multiple(() =>
		{
			Assert.That((string)Body(stub)["variables"]!["id"]!, Is.EqualTo("abc"));
			Assert.That((string)response.Value!["node"]!["id"]!, Is.EqualTo("abc"));
		});
	}

	[Test]
	public async Task AsksForTheFeeReport()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"{\"data\":{\"report\":{\"paymentLevelFees\":{\"url\":\"https://example.com/report\"}}}}"));

		var response = await TestClient.Create(stub).Reports.GetPaymentLevelFeesAsync("2026-01-31");

		Assert.Multiple(() =>
		{
			Assert.That((string)Body(stub)["query"]!, Does.EndWith("{\nurl\n} } }"));
			Assert.That((string)Body(stub)["variables"]!["date"]!, Is.EqualTo("2026-01-31"));
			Assert.That(response.Value!.Url, Is.EqualTo("https://example.com/report"));
		});
	}

	[Test]
	public async Task UploadsDisputeEvidenceAsAForm()
	{
		var stub = new StubHandler();

		await TestClient.Create(stub).Disputes.CreateDisputeFileEvidenceAsync(
			new CreateDisputeFileEvidenceInput { DisputeId = "dispute-1" },
			new BraintreeFile(new MemoryStream(new byte[] { 1, 2, 3 }), "receipt.pdf"));

		var body = stub.Bodies.Single();
		Assert.Multiple(() =>
		{
			Assert.That(stub.ContentTypes.Single(), Does.StartWith("multipart/form-data"));
			Assert.That(body, Does.Contain("name=operations"));
			Assert.That(body, Does.Contain("\"variables\":{\"input\":{\"disputeId\":\"dispute-1\"},\"file\":null}"));
			Assert.That(body, Does.Contain("{\"file_to_upload\":\"variables.file\"}"));
			Assert.That(body, Does.Contain("name=file_to_upload; filename=receipt.pdf"));
			Assert.That(body, Does.Contain("Content-Type: application/pdf"));
		});
	}
}
