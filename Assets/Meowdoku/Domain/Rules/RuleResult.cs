using System;
using System.Collections.Generic;

namespace Meowdoku.Domain.Rules
{
    public sealed class RuleResult
    {
        public string RuleId { get; }
        public IReadOnlyList<RuleViolation> Violations { get; }

        public RuleResult(string ruleId, IReadOnlyList<RuleViolation> violations)
        {
            // RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
            // Violations = violations ?? throw new ArgumentNullException(nameof(violations));
            RuleId = ruleId;
            Violations = violations;
        }

        public bool HasErrors
        {
            get
            {
                if (Violations == null) return false;
                
                for (var i = 0; i < Violations.Count; i++)
                {
                    if (Violations[i].Severity == ViolationSeverity.Error)
                        return true;
                }

                return false;
            }
        }

        public bool IsComplete
        {
            get
            {
                for (var i = 0; i < Violations.Count; i++)
                {
                    if (Violations[i].Severity == ViolationSeverity.Incomplete)
                        return false;
                }

                return true;
            }
        }
    }

}

