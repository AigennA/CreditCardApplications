using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardApplications
{
    internal class FrequentFlyerNumberValidationService : IFrequentFlyerNumberValidator
    {
        public bool IsValid(string frequentFlyerNumber)
        {
            throw new NotImplementedException("Simulate this real dependency being hard to test");
        }

        public void IsValidAsync(string frequentFlyerNumber, out bool isValid)
        {
            throw new NotImplementedException("Simulate this real dependency being hard to test");
        }
    }
}
