using Gims.Api.Policy;
using Gims.App.Policy;
using Gims.App.Policy.Mappers;
using Gims.Contracts.Policy;
using Microsoft.AspNetCore.Mvc;

namespace Gims.Api.Controllers.Policy
{
    [ApiController]
    [Route("api/policies")]
    public class PolicyController : ControllerBase
    {
        private readonly GetPoliciesHandler _getPolicies;
        private readonly GetPolicySummaryHandler _getSummary;
        private readonly CreatePolicyHandler _createPolicy;
        private readonly PolicyService _policyService;
        private readonly CreateEndorsementHandler _createEndorsement;
        private readonly ApproveEndorsementHandler _approveEndorsement;
        private readonly ApplyEndorsementHandler _applyEndorsement;
        private readonly GetPolicyEndorsementsHandler _getEndorsements;
        private readonly GetPolicyRisksHandler _getRisks;
        // ✅ Constructor
        public PolicyController(
      GetPoliciesHandler getPolicies,
      GetPolicySummaryHandler getSummary,
      CreatePolicyHandler createPolicy,
      CreateEndorsementHandler createEndorsement,
      ApproveEndorsementHandler approveEndorsement,
      ApplyEndorsementHandler applyEndorsement,
      GetPolicyEndorsementsHandler getEndorsements,
      GetPolicyRisksHandler getRisks)
        {
            _getPolicies = getPolicies;
            _getSummary = getSummary;
            _createPolicy = createPolicy;
            _createEndorsement = createEndorsement;
            _approveEndorsement = approveEndorsement;
            _applyEndorsement = applyEndorsement;
            _getEndorsements = getEndorsements;
            _getRisks = getRisks;
        }

        // ✅ GET /api/policies
        [HttpGet]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await _getPolicies.Handle();
            return Ok(policies);
        }

        // ✅ GET /api/policies/{id}/summary
        [HttpGet("{id:guid}/summary")]
        public async Task<IActionResult> GetSummary(Guid id)
        {
            var summary = await _getSummary.Handle(id);

            if (summary == null)
                return NotFound();

            return Ok(summary);
        }

        // ✅ POST /api/policies
        [HttpPost]
        public async Task<IActionResult> CreatePolicy(CreatePolicyRequest request)
        {
            var id = await _createPolicy.Handle(request);

            return CreatedAtAction(
                nameof(GetSummary),
                new { id },
                new { PolicyId = id });
        }

        // ✅ GET /api/endorsements/{id}/endorsements
        [HttpGet("{id:guid}/endorsements")]
        public async Task<IActionResult> GetEndorsements(Guid id)
        {
            var result = await _getEndorsements.Handle(id);

            return Ok(result);
        }

        [HttpPost("{policyId:guid}/endorsements")]
        public async Task<IActionResult> CreateEndorsement(
           Guid policyId,
           [FromBody] CreateEndorsementRequest request)
        {
            var category = EndorsementCategoryMapper.ToDomain(request.Category);
            var type = EndorsementTypeMapper.ToDomain(request.Type);

            var id = await _createEndorsement.Handle(
                new CreateEndorsementCommand(
                    policyId,
                    category,
                    type,
                    request.EffectiveDate,
                    request.Reason,
                    request.Risks
                )
            );

            return Ok(new CreateEndorsementResponse
            {
                EndorsementId = id
            });
        }

        [HttpPost("{policyId:guid}/endorsements/{endorsementId:guid}/approve")]
        public async Task<IActionResult> ApproveEndorsement(Guid policyId, Guid endorsementId)
        {
            await _approveEndorsement.Handle(
            new ApproveEndorsementCommand(policyId, endorsementId)
            );
            return Ok();
        }
   
        [HttpPost("{policyId:guid}/endorsements/{endorsementId:guid}/make-effective")]
        public async Task<IActionResult> MakeEffective(Guid policyId, Guid endorsementId)
        {
            await _applyEndorsement.Handle(
                new ApplyEndorsementCommand(policyId, endorsementId)
            );

            return Ok();
        }

        [HttpGet("{id:guid}/risks")]
        public async Task<IActionResult> GetRisks(Guid id)
        {
            var result = await _getRisks.Handle(id);

            return Ok(result);
        }
    }
}