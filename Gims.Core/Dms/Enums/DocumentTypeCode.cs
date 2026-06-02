namespace Gims.Core.Dms.Enums;

public enum DocumentTypeCode
{

    // --------------------------------------------------
    // PRE-CONTRACT (Quotation / Proposal)
    // --------------------------------------------------
    ProposalSchedule = 1,
    QuotationSummary = 2,

    // --------------------------------------------------
    // CONTRACT (Policy Legal Documents)
    // --------------------------------------------------
    PolicySchedule = 10,
    CertificateOfInsurance = 11,
    EndorsementSchedule = 12,

    CancellationNotice = 13,
    RenewalNotice = 14,

    // --------------------------------------------------
    // FINANCIAL
    // --------------------------------------------------
    Receipt = 20,
    Invoice = 21,
    CreditNote = 22,
    DebitNote = 23,

    // --------------------------------------------------
    // CLAIMS (Operational + Legal)
    // --------------------------------------------------
    ClaimForm = 30,
    ClaimReport = 31,
    ClaimSettlement = 32,
    ClaimRejection = 33,

    AccidentReport = 34,             // Police accident report ✅
    InvestigatorReport = 35,         // Adjuster / investigator report ✅

    // --------------------------------------------------
    // RISK / UNDERWRITING / INSPECTION
    // --------------------------------------------------
    InspectionReport = 40,           // Risk inspection
    SurveyReport = 41,               // Surveyor report
    RiskDeclaration = 42,            // Customer declaration

    // --------------------------------------------------
    // REINSURANCE (Future / Pro Tier)
    // --------------------------------------------------
    ReinsuranceSlip = 50,
    ReinsuranceStatement = 51,

    // --------------------------------------------------
    // BROKER / INTERMEDIARY DOCUMENTS
    // --------------------------------------------------
    BrokerSubmission = 60,           // Broker submits risk
    BrokerCorrespondence = 61,       // Emails / letters from broker
    BrokerInvoice = 62,              // Broker commissions (future)

    // --------------------------------------------------
    // CUSTOMER / KYC / SUPPORTING
    // --------------------------------------------------
    Identification = 100,
    SupportingDocument = 101,
    Photo = 102,
    ClaimEvidence = 103,

    // --------------------------------------------------
    // INTERNAL / SYSTEM
    // --------------------------------------------------
    InternalMemo = 900,
    AuditRecord = 901
}