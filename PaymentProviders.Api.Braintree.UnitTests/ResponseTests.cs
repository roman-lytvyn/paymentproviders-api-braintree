using System.Net;

namespace PaymentProviders.Api.Braintree.UnitTests;

public class ResponseTests
{
	private static BraintreeApiClient Answering(string json, HttpStatusCode status = HttpStatusCode.OK) =>
		TestClient.Create(new StubHandler(_ => StubHandler.Json(status, json)));

	[Test]
	public async Task ReadsTheValueAndTheRequestId()
	{
		var response = await Answering("{\"data\":{\"ping\":\"pong\"},\"extensions\":{\"requestId\":\"request-1\"}}")
			.Account.PingAsync();

		Assert.Multiple(() =>
		{
			Assert.That(response.IsSuccess, Is.True);
			Assert.That(response.Value, Is.EqualTo("pong"));
			Assert.That(response.RequestId, Is.EqualTo("request-1"));
		});
	}

	[Test]
	public async Task ReportsGraphQLErrorsSentWithStatus200()
	{
		var response = await Answering("{\"data\":{\"chargePaymentMethod\":null},\"errors\":[{\"message\":\"Unknown payment method.\"," +
			"\"extensions\":{\"errorClass\":\"VALIDATION\",\"legacyCode\":\"91518\",\"inputPath\":[\"input\",\"paymentMethodId\"]}}]}")
			.Transactions.ChargePaymentMethodAsync(new Models.ChargePaymentMethodInput());

		Assert.Multiple(() =>
		{
			Assert.That(response.IsSuccess, Is.False);
			Assert.That(response.Value, Is.Null);
			Assert.That(response.Error!.Is(BraintreeErrorClasses.Validation), Is.True);
			Assert.That(response.Error.Errors.Single().Extensions!.LegacyCode, Is.EqualTo("91518"));
			Assert.That(response.Error.ToString(), Is.EqualTo("VALIDATION: Unknown payment method."));
		});
	}

	[Test]
	public async Task KeepsPartialData()
	{
		var response = await Answering("{\"data\":{\"viewer\":{\"merchant\":{\"id\":\"merchant-1\"}}},\"errors\":[{\"message\":\"Part is missing.\"}]}")
			.Account.GetViewerAsync();

		Assert.Multiple(() =>
		{
			Assert.That(response.IsSuccess, Is.False);
			Assert.That(response.Value!.Merchant!.Id, Is.EqualTo("merchant-1"));
		});
	}

	[Test]
	public async Task RestoresTheNamesOfRenamedUnionFields()
	{
		var response = await Answering("{\"data\":{\"chargePaymentMethod\":{\"transaction\":{\"id\":\"t\",\"paymentMethodSnapshot\":" +
			"{\"__typename\":\"UsBankAccountDetails\",\"accountType_as_UsBankAccountDetails\":\"CHECKING\",\"last4\":\"1234\"}}}}}")
			.Transactions.ChargePaymentMethodAsync(new Models.ChargePaymentMethodInput());

		var snapshot = response.Value!.Transaction!.PaymentMethodSnapshot!;
		Assert.Multiple(() =>
		{
			Assert.That(snapshot.TypeName, Is.EqualTo("UsBankAccountDetails"));
			Assert.That(snapshot.AccountType?.ToString(), Is.EqualTo("CHECKING"));
			Assert.That(snapshot.Last4, Is.EqualTo("1234"));
		});
	}

	[Test]
	public async Task ReadsSearchResults()
	{
		var response = await Answering("{\"data\":{\"transactions\":{\"edges\":[{\"cursor\":\"c1\",\"node\":{\"id\":\"t1\"}}]," +
			"\"pageInfo\":{\"hasNextPage\":true,\"endCursor\":\"c1\"}}}}")
			.Transactions.SearchAsync(new Models.TransactionSearchInput());

		Assert.Multiple(() =>
		{
			Assert.That(response.Value!.Edges!.Single().Node!.Id, Is.EqualTo("t1"));
			Assert.That(response.Value.PageInfo!.HasNextPage, Is.True);
		});
	}

	[Test]
	public async Task ReportsAnAnswerThatIsNotJson()
	{
		var response = await Answering("<html>unavailable</html>", HttpStatusCode.ServiceUnavailable).Account.PingAsync();

		Assert.Multiple(() =>
		{
			Assert.That(response.IsSuccess, Is.False);
			Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
			Assert.That(response.Error!.Message, Is.EqualTo("<html>unavailable</html>"));
			Assert.That(response.Error.Errors, Is.Empty);
		});
	}
}
