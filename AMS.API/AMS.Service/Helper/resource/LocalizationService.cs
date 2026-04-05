using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;

namespace AMS.Service.Helper.resource
{

    public static class LocalizationService
    {
        private static readonly ResourceManager _resourceManager =
            new ResourceManager("AMS.Service.Helper.resource.AMS", typeof(LocalizationService).Assembly);

        public static string GetLocalizedString(string key, string culture = "en")
        {
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture);
                return _resourceManager.GetString(key, CultureInfo.CurrentCulture) ?? $"[{key} not found]";
            }
            catch (Exception)
            {
                return $"[{key} not found]";
            }
        }
    }

}
