using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServiceBackend.Core.Attributes;

namespace WebServiceBackend.Core.Helpers
{
    public static class DataMaskingHelper
    {
        public static void MaskPersonalData(object obj)
        { 
            if (obj == null) return;

            var type = obj.GetType();
            foreach (var prop in type.GetProperties())
            {
                if(prop.PropertyType != typeof(string)) continue;

                if (prop.GetCustomAttributes(typeof(PersonalDataAttribute), true).Any() || prop.GetCustomAttributes(typeof(SensitiveDataAttribute), true).Any())
                {
                    var value = (string?)prop.GetValue(obj, null);
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        var masked = MaskValue(prop.Name.ToLower(), value);
                        prop.SetValue(obj, masked);
                    }
                    
                }
            }
        }
        private static string MaskValue(string key, string value)
        {
            if (key.Contains("email"))
                return MaskEmail(value);

            if (key.Contains("phone"))
                return value[..3] + new string('*', value.Length - 5) + value[^2..];

            if (key.Contains("address"))
                return value[..1] + new string('*', value.Length - 1);

            return new string('*', value.Length);
        }

        private static string MaskEmail(string email)
        {
            var atIndex = email.IndexOf("@");
            if (atIndex <= 1) return "****@****";

            return email[0] + new string('*', atIndex - 1) + email[atIndex..];
        }
    }
}
