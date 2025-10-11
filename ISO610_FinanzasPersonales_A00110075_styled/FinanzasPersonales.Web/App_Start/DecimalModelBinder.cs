using System;
using System.Globalization;
using System.Web.Mvc;

namespace FinanzasPersonales.Web.App_Start
{
    public sealed class DecimalModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var vp = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var isNullable = bindingContext.ModelType == typeof(decimal?);

            if (vp == null || string.IsNullOrWhiteSpace(vp.AttemptedValue))
                return isNullable ? (decimal?)null : 0m;

            var raw = vp.AttemptedValue.Trim();
           
            raw = raw.Replace("\u00A0", "").Replace(" ", "");

            
            int lastComma = raw.LastIndexOf(',');
            int lastDot = raw.LastIndexOf('.');
            int decPos = Math.Max(lastComma, lastDot);

            string normalized;
            var culture = System.Threading.Thread.CurrentThread.CurrentCulture;
            var decSep = culture.NumberFormat.NumberDecimalSeparator; 

            if (decPos >= 0)
            {
                
                var intPart = raw.Substring(0, decPos).Replace(".", "").Replace(",", "");
                var fracPart = raw.Substring(decPos + 1);
                normalized = intPart + decSep + fracPart;
            }
            else
            {
                
                normalized = raw.Replace(".", "").Replace(",", "");
            }

            if (decimal.TryParse(normalized, NumberStyles.Number, culture, out var result))
                return result;

            bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Monto inválido.");
            return isNullable ? (decimal?)null : 0m;
        }
    }
}
