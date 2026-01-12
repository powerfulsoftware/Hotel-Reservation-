using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Otel.Models.Messages
{
    public enum ErrorMessageCode
    {
        KullaniciNotFound = 101,
        KullaniciCouldNotUpdated = 102,
        KullaniciAdiVeyaSifreHatali = 103,
        KullaniciAtifDegil = 104,
        KimlikNotUpdated = 105,
       
    }
}
