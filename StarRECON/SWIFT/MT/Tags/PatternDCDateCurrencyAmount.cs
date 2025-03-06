using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessagingStandards.SWIFT;

namespace MessagingStandards.Entities.SWIFT.MT.Tags
{
    public class PatternDCDateCurrencyAmount : Tag, ITag
    {
        public ITag GetTagValues(string resultText)
        {
            // :1!a6!n3!a15d (D/C Mark)(Date)(Currency)(Amount)

            base.GetTagName(resultText);
            if (resultText.Length > 10)
            {
                string strtext = resultText.ToEndOfString(this.TagName + ":").Trim();
                this.Value = strtext.Substring(0,1)+"^"+ strtext.Substring(1, 6) + "^" + strtext.Substring(7, 3) + "^" + strtext.Substring(10);
            }
            return this;
        }
    }
}
