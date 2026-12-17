using PaymentProviders.Api.Braintree.Services;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree;

public sealed partial class BraintreeApiClient
{
	/// <summary>Transaction operations.</summary>
	public TransactionsService Transactions { get; private set; } = null!;

	/// <summary>PayPal operations.</summary>
	public PayPalService PayPal { get; private set; } = null!;

	/// <summary>Venmo operations.</summary>
	public VenmoService Venmo { get; private set; } = null!;

	/// <summary>US bank account operations.</summary>
	public UsBankAccountsService UsBankAccounts { get; private set; } = null!;

	/// <summary>Payment method operations.</summary>
	public PaymentMethodsService PaymentMethods { get; private set; } = null!;

	/// <summary>Apple Pay operations.</summary>
	public ApplePayService ApplePay { get; private set; } = null!;

	/// <summary>Local payment operations.</summary>
	public LocalPaymentsService LocalPayments { get; private set; } = null!;

	/// <summary>Customer operations.</summary>
	public CustomersService Customers { get; private set; } = null!;

	/// <summary>Client token operations.</summary>
	public ClientTokensService ClientTokens { get; private set; } = null!;

	/// <summary>OAuth client secret operations.</summary>
	public OAuthClientSecretsService OAuthClientSecrets { get; private set; } = null!;

	/// <summary>Dispute operations.</summary>
	public DisputesService Disputes { get; private set; } = null!;

	/// <summary>Recurring billing operations.</summary>
	public RecurringBillingService RecurringBilling { get; private set; } = null!;

	/// <summary>In-store reader and location operations.</summary>
	public InStoreService InStore { get; private set; } = null!;

	/// <summary>Account operations.</summary>
	public AccountService Account { get; private set; } = null!;

	/// <summary>Exchange rate operations.</summary>
	public ExchangeRatesService ExchangeRates { get; private set; } = null!;

	private void CreateServices(BraintreeTransport transport)
	{
		Transactions = new TransactionsService(transport);
		PayPal = new PayPalService(transport);
		Venmo = new VenmoService(transport);
		UsBankAccounts = new UsBankAccountsService(transport);
		PaymentMethods = new PaymentMethodsService(transport);
		ApplePay = new ApplePayService(transport);
		LocalPayments = new LocalPaymentsService(transport);
		Customers = new CustomersService(transport);
		ClientTokens = new ClientTokensService(transport);
		OAuthClientSecrets = new OAuthClientSecretsService(transport);
		Disputes = new DisputesService(transport);
		RecurringBilling = new RecurringBillingService(transport);
		InStore = new InStoreService(transport);
		Account = new AccountService(transport);
		ExchangeRates = new ExchangeRatesService(transport);
	}
}
