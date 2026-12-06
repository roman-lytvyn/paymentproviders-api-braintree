namespace PaymentProviders.Api.Braintree.Documents;

internal static class PayPalDocuments
{
	public const string AuthorizePayPalAccount = "mutation AuthorizePayPalAccount($input: AuthorizePayPalAccountInput!) { authorizePayPalAccount(input: $input)";

	public const string AuthorizePayPalAccountSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
  paymentMethodSnapshot {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  billingAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}
billingAgreementWithPurchasePaymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}";

	public const string ChargePayPalAccount = "mutation ChargePayPalAccount($input: ChargePayPalAccountInput!) { chargePayPalAccount(input: $input)";

	public const string ChargePayPalAccountSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
  paymentMethodSnapshot {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  billingAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}
billingAgreementWithPurchasePaymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}";

	public const string TokenizePayPalOneTimePayment = "mutation TokenizePayPalOneTimePayment($input: TokenizePayPalOneTimePaymentInput!) { tokenizePayPalOneTimePayment(input: $input)";

	public const string TokenizePayPalOneTimePaymentSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}";

	public const string CreatePayPalOneTimePayment = "mutation CreatePayPalOneTimePayment($input: CreatePayPalOneTimePaymentInput!) { createPayPalOneTimePayment(input: $input)";

	public const string CreatePayPalOneTimePaymentSelection =
		@"clientMutationId
approvalUrl
paymentId
launchPayPalApp";

	public const string UpdatePayPalOneTimePayment = "mutation UpdatePayPalOneTimePayment($input: UpdatePayPalOneTimePaymentInput!) { updatePayPalOneTimePayment(input: $input)";

	public const string UpdatePayPalOneTimePaymentSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}";

	public const string TokenizePayPalBillingAgreement = "mutation TokenizePayPalBillingAgreement($input: TokenizePayPalBillingAgreementInput!) { tokenizePayPalBillingAgreement(input: $input)";

	public const string TokenizePayPalBillingAgreementSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}
returnUrl";

	public const string CreatePayPalBillingAgreement = "mutation CreatePayPalBillingAgreement($input: CreatePayPalBillingAgreementInput!) { createPayPalBillingAgreement(input: $input)";

	public const string CreatePayPalBillingAgreementSelection =
		@"clientMutationId
billingAgreementToken
approvalUrl
launchPayPalApp";

	public const string VaultPayPalBillingAgreement = "mutation VaultPayPalBillingAgreement($input: VaultPayPalBillingAgreementInput!) { vaultPayPalBillingAgreement(input: $input)";

	public const string VaultPayPalBillingAgreementSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}";

	public const string CreateBillingAgreementJwt = "mutation CreateBillingAgreementJwt($input: CreateBillingAgreementJwtInput!) { createBillingAgreementJwt(input: $input)";

	public const string CreateBillingAgreementJwtSelection =
		@"clientMutationId
jwt";

	public const string GenerateEditFundingInstrumentUrl = "mutation GenerateEditFundingInstrumentUrl($input: GenerateEditFundingInstrumentUrlInput!) { generateEditFundingInstrumentUrl(input: $input)";

	public const string GenerateEditFundingInstrumentUrlSelection =
		@"clientMutationId
billingAgreementToken
approvalUrl";

	public const string PaypalBillingAgreementDetails = "query PaypalBillingAgreementDetails($input: PayPalBillingAgreementDetailsInput!) { paypalBillingAgreementDetails(input: $input)";

	public const string PaypalBillingAgreementDetailsSelection =
		@"billingAgreementToken
status
experienceStatus
customFields {
  name
  value
}";

	public const string PaypalOrderDetails = "query PaypalOrderDetails($input: PayPalOrderDetailsInput!) { paypalOrderDetails(input: $input)";

	public const string PaypalOrderDetailsSelection =
		@"status
payerId
experienceStatus";
}
