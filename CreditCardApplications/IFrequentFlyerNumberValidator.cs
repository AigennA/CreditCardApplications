using System;
using System.Collections.Generic;
using System.Text;

namespace CreditCardApplications
{
    public interface IFrequentFlyerNumberValidator
    {
        bool IsValid(string frequentFlyerNumber);

        void IsValidAsync(string frequentFlyerNumber, out bool isValid);
    }
}
