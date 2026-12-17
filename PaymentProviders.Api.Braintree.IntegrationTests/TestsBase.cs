using System.Text.RegularExpressions;
using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public abstract class TestsBase
{
	private static BraintreeApiClient? _client;

	/// <summary>A sandbox client with the configured keys.</summary>
	protected internal static BraintreeApiClient Client
	{
		get
		{
			if (!BraintreeTestConfig.IsComplete)
				Assert.Ignore("Set BRAINTREE_PUBLIC_KEY and BRAINTREE_PRIVATE_KEY (or BRAINTREE_KEY_FILE) to sandbox API keys to run the integration tests.");
			return _client ??= new BraintreeApiClient(
				new BraintreeApiSettings { PublicKey = BraintreeTestConfig.PublicKey!, PrivateKey = BraintreeTestConfig.PrivateKey!, Environment = BraintreeEnvironment.Sandbox },
				innerHandler: new EndpointRecorder());
		}
	}

	protected internal static T Ok<T>(T response) where T : BraintreeResponse
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		return response;
	}

	/// <summary>Fails the test unless Braintree refused the call.</summary>
	protected internal static void Refused(BraintreeResponse response, string? errorClass = null)
	{
		TestContext.Out.WriteLine($"Refused: {Describe(response)}");
		Assert.That(response.IsSuccess, Is.False, "The call was expected to be refused.");
		Assert.That(response.Error, Is.Not.Null);
		if (errorClass != null)
			Assert.That(response.Error!.Is(errorClass), Is.True, Describe(response));
	}

	/// <summary>
	/// For calls whose outcome depends on what the sandbox account has: Braintree carried the request out or refused it
	/// with an error of its own, and the report shows which.
	/// </summary>
	protected internal static void Answered(BraintreeResponse response)
	{
		TestContext.Out.WriteLine(Describe(response));
		if (!response.IsSuccess)
			Assert.That(response.Error, Is.Not.Null);
	}

	protected internal static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid().ToString("N")[..12]}";

	protected internal static string Email() => $"jane.doe+{Guid.NewGuid():N}@example.com";

	protected internal static string Key() => Guid.NewGuid().ToString();

	/// <summary>What Braintree said about a call, for failure messages, without addresses.</summary>
	protected internal static string Describe(BraintreeResponse response)
	{
		if (response.Error == null)
			return $"{(int)response.StatusCode} (no error)";
		var text = Regex.Replace($"{(int)response.StatusCode} {response.Error}", @"https?://\S+|[^\s@]+@[^\s@]+", "***");
		foreach (var secret in new[] { BraintreeTestConfig.MerchantId, BraintreeTestConfig.PublicKey, BraintreeTestConfig.PrivateKey })
			if (!string.IsNullOrEmpty(secret))
				text = text.Replace(secret, "***");
		return text;
	}

	/// <summary>A single-use payment method token for a sandbox test card.</summary>
	protected internal static async Task<string> TokenizeCardAsync(string number = "4111111111111111")
	{
		var response = Ok(await Client.PaymentMethods.TokenizeCreditCardAsync(new TokenizeCreditCardInput
		{
			CreditCard = new CreditCardInput { Number = number, ExpirationMonth = "12", ExpirationYear = "2030", Cvv = "123", CardholderName = "Jane Doe" }
		}));
		Assert.That(response.Value?.PaymentMethod?.Id, Is.Not.Null.And.Not.Empty);
		return response.Value!.PaymentMethod!.Id!;
	}

	protected internal static async Task<string> CreateCustomerAsync()
	{
		var response = Ok(await Client.Customers.CreateCustomerAsync(new CreateCustomerInput
		{
			Customer = new CustomerInput { FirstName = "Jane", LastName = "Doe", Email = Email() }
		}));
		Assert.That(response.Value?.Customer?.Id, Is.Not.Null.And.Not.Empty);
		return response.Value!.Customer!.Id!;
	}

	protected internal static async Task DeleteCustomerAsync(string id) =>
		Ok(await Client.Customers.DeleteCustomerAsync(new DeleteCustomerInput { CustomerId = id }));

	protected internal static async Task<string> ChargeAsync(string amount = "10.00")
	{
		var response = Ok(await Client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput
		{
			PaymentMethodId = await TokenizeCardAsync(),
			Transaction = new TransactionInput { Amount = amount }
		}));
		return response.Value!.Transaction!.Id!;
	}

	/// <summary>Test card whose charge raises an open dispute at once.</summary>
	protected internal const string DisputeCard = "4023898493988028";

	/// <summary>Moves a sandbox transaction to settled; false when Braintree did not let it move.</summary>
	protected internal static async Task<bool> TrySettleAsync(string transactionId)
	{
		for (var attempt = 0; attempt < 6; attempt++)
		{
			if ((await Client.Transactions.SandboxSettleTransactionAsync(new SandboxSettleTransactionInput { TransactionId = transactionId, SettlementState = SandboxSettlementState.Settled })).IsSuccess)
				return true;
			await Task.Delay(3000);
		}
		return false;
	}

	/// <summary>A customer with vaulted cards; removes the cards and then the customer when disposed.</summary>
	protected internal sealed class CustomerScope : IAsyncDisposable
	{
		private readonly List<string> _methods = new();

		private CustomerScope(string id) => Id = id;

		public string Id { get; }

		public static async Task<CustomerScope> CreateAsync() => new(await CreateCustomerAsync());

		public async Task<string> VaultCardAsync(string number = "4111111111111111")
		{
			var response = Ok(await Client.PaymentMethods.VaultPaymentMethodAsync(new VaultPaymentMethodInput { PaymentMethodId = await TokenizeCardAsync(number), CustomerId = Id }));
			var id = response.Value!.PaymentMethod!.Id!;
			_methods.Add(id);
			return id;
		}

		/// <summary>Vaults a payment method nonce or token for the customer and returns the token of the vaulted method.</summary>
		public async Task<string> VaultAsync(string paymentMethodId)
		{
			var response = Ok(await Client.PaymentMethods.VaultPaymentMethodAsync(new VaultPaymentMethodInput { PaymentMethodId = paymentMethodId, CustomerId = Id }));
			var id = response.Value!.PaymentMethod!.Id!;
			_methods.Add(id);
			return id;
		}

		public async ValueTask DisposeAsync()
		{
			foreach (var method in _methods)
				await Client.PaymentMethods.DeletePaymentMethodFromVaultAsync(new DeletePaymentMethodFromVaultInput { PaymentMethodId = method });
			await Client.Customers.DeleteCustomerAsync(new DeleteCustomerInput { CustomerId = Id });
		}
	}

	/// <summary>Charges the dispute card and waits for the open dispute the sandbox raises for it, settling the charge if none appears.</summary>
	protected internal static async Task<(string TransactionId, string DisputeId)> OpenDisputeAsync(CustomerScope customer)
	{
		var method = await customer.VaultCardAsync(DisputeCard);
		var transaction = Ok(await Client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput { PaymentMethodId = method, Transaction = new TransactionInput { Amount = $"{Random.Shared.Next(11, 99)}.{Random.Shared.Next(10, 99)}" } })).Value!.Transaction!.Id!;
		for (var attempt = 0; attempt < 10; attempt++)
		{
			var found = Ok(await Client.Disputes.SearchAsync(new DisputeSearchInput { Transaction = new DisputeTransactionSearchInput { TransactionId = new SearchValueInput { Is = transaction } } }, first: 5));
			var dispute = found.Value?.Edges?.FirstOrDefault()?.Node?.Id;
			if (dispute != null)
				return (transaction, dispute);
			if (attempt == 2)
				await TrySettleAsync(transaction);
			await Task.Delay(3000);
		}
		throw new InvalidOperationException("The sandbox raised no dispute for the transaction.");
	}
}
