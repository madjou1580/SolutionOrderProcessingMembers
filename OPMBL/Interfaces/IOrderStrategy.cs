using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPMBL.Interfaces {
    public interface IOrderStrategy {

        double CalculatePrice(double basePrice);
        string GetDeliveryType();
        bool HasWelcomePackage();
        bool HasNameTag();
        List<string> GetServices();

    }
}
