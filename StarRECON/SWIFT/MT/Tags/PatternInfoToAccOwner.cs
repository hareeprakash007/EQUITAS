using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessagingStandards.SWIFT;

namespace MessagingStandards.Entities.SWIFT.MT.Tags
{
    public class PatternInfoToAccOwner : Tag, ITag
    {
        public ITag GetTagValues(string resultText)
        {
            // :6*65
            base.GetTagName(resultText);

            if (resultText.Contains("::"))
            {
                this.Value = resultText.ToEndOfString(this.TagName + "::").Replace("\r\n", ";").Trim();
            }
            else
            {
                this.Value = resultText.ToEndOfString(this.TagName + ":").Replace("\r\n", ";").Trim();
            }
            return this;
        }
    }
}
