using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MessagingStandards.SWIFT;

namespace MessagingStandards.Entities.SWIFT.MT.Tags
{
    public class PatternStatementLine : Tag, ITag
    {
        string TotalAmount;
        string DR_CR, DR_CR_RESULT, DR_CRVALUE;
        string Decimalvalue;
        public ITag GetTagValues(string resultText)
        {
            // :16X
            string StatementLine = string.Empty;

            base.GetTagName(resultText);

            // StatementLine = resultText.ToEndOfString(this.TagName + ":").Trim().Replace(System.Environment.NewLine, "");
            StatementLine = resultText.ToEndOfString(this.TagName + ":").Trim();
            if (Regex.IsMatch(StatementLine.Substring(0, 10), @"^\d+$"))
            {
                this.Value = StatementLine.Substring(0, 6) + "^" + StatementLine.Substring(6, 4);

                int legntht = Convert.ToInt16(StatementLine.Substring(0, 10).Length);
                DR_CRVALUE = StatementLine.Remove(0, legntht);
                DR_CR_RESULT = Regex.Match(DR_CRVALUE, @"^[^0-9]*").Value;
                if (DR_CR_RESULT.Length == 1)
                {
                    this.Value = this.Value + "^" + DR_CR_RESULT + "^" + "";
                }
                else
                {
                    this.Value = this.Value + "^" + DR_CR_RESULT + "^" + DR_CR_RESULT.Substring(0, 1);
                }
                DR_CR = DR_CR_RESULT;
            }
            else if (Regex.IsMatch(StatementLine.Substring(0, 6), @"^\d+$"))
            {
                this.Value = StatementLine.Substring(0, 6) + "^" + "";
                int legntht = Convert.ToInt16(StatementLine.Substring(0, 6).Length);
                DR_CRVALUE = StatementLine.Remove(0, legntht);
                DR_CR_RESULT = Regex.Match(DR_CRVALUE, @"^[^0-9]*").Value;
                if (DR_CR_RESULT.Length == 1)
                {
                    this.Value = this.Value + "^" + DR_CR_RESULT + "^" + "";
                }
                else
                {
                    this.Value = this.Value + "^" + DR_CR_RESULT + "^" + DR_CR_RESULT.Substring(0, 1);
                }
                DR_CR = DR_CR_RESULT;
            }
            //if (StatementLine.Substring(10, 2).StartsWith("CR") || StatementLine.Substring(10, 2).StartsWith("DR") || StatementLine.Substring(10, 2).StartsWith("DD") || StatementLine.Substring(10, 2).StartsWith("CD") || StatementLine.Substring(10, 2).StartsWith("CK") || StatementLine.Substring(10, 2).StartsWith("CS") || StatementLine.Substring(10, 2).StartsWith("DF") || StatementLine.Substring(10, 2).StartsWith("CF") || StatementLine.Substring(10, 2).StartsWith("DK") || StatementLine.Substring(10, 2).StartsWith("CP") || StatementLine.Substring(10, 2).StartsWith("DP") || StatementLine.Substring(10, 2).StartsWith("DY") || StatementLine.Substring(10, 2).StartsWith("CY") || StatementLine.Substring(10, 2).StartsWith("DS"))
            //{
            //    DR_CR = StatementLine.Substring(10, 2);
            //    this.Value = this.Value + "^" + StatementLine.Substring(10, 2) + "^" + StatementLine.Substring(StatementLine.IndexOf(StatementLine.Substring(10, 2)) + 1, 1);
            //}
            //else if (StatementLine.Substring(10, 3).StartsWith("RDR") || StatementLine.Substring(10, 3).StartsWith("RCR"))
            //{
            //    DR_CR = StatementLine.Substring(10, 3);
            //    this.Value = this.Value + StatementLine.Substring(10, 3) + "^" + StatementLine.Substring(StatementLine.IndexOf(StatementLine.Substring(10, 3)) + 1, 1);
            //}
            //else if (StatementLine.Substring(10, 2).StartsWith("RC") || StatementLine.Substring(10, 2).StartsWith("RD"))
            //{
            //    DR_CR = StatementLine.Substring(10, 2);
            //    this.Value = this.Value + StatementLine.Substring(10, 2) + "^" + StatementLine.Substring(StatementLine.IndexOf(StatementLine.Substring(10, 2)) + 1, 1);
            //}
            //else if (StatementLine.Substring(10, 1).StartsWith("C") || StatementLine.Substring(10, 1).StartsWith("D"))
            //{
            //    DR_CR = StatementLine.Substring(10, 1);
            //    this.Value = this.Value + "^" + StatementLine.Substring(10, 1) + "^" + "";
            //}
            //else if (StatementLine.Substring(6, 2).StartsWith("CR") || StatementLine.Substring(6, 2).StartsWith("DR") || StatementLine.Substring(6, 2).StartsWith("DD") || StatementLine.Substring(6, 2).StartsWith("CD") || StatementLine.Substring(6, 2).StartsWith("CK") || StatementLine.Substring(6, 2).StartsWith("CS") || StatementLine.Substring(6, 2).StartsWith("DF") || StatementLine.Substring(10, 2).StartsWith("CF") || StatementLine.Substring(6, 2).StartsWith("DK") || StatementLine.Substring(6, 2).StartsWith("CP") || StatementLine.Substring(6, 2).StartsWith("DP") || StatementLine.Substring(6, 2).StartsWith("DY") || StatementLine.Substring(6, 2).StartsWith("CY") || StatementLine.Substring(6, 2).StartsWith("DS"))
            //{
            //    DR_CR = StatementLine.Substring(6, 2);
            //    this.Value = this.Value + "^" + StatementLine.Substring(6, 2) + "^" + StatementLine.Substring(StatementLine.IndexOf(StatementLine.Substring(6, 2)) + 1, 1);
            //}
            //else if (StatementLine.Substring(6, 3).StartsWith("RDR") || StatementLine.Substring(6, 3).StartsWith("RCR"))
            //{
            //    DR_CR = StatementLine.Substring(6, 3);
            //    this.Value = this.Value + StatementLine.Substring(6, 3) + "^" + StatementLine.Substring(StatementLine.IndexOf(StatementLine.Substring(6, 3)) + 1, 1);
            //}
            //else if (StatementLine.Substring(6, 1).StartsWith("C") || StatementLine.Substring(6, 1).StartsWith("D"))
            //{
            //    DR_CR = StatementLine.Substring(6, 1);
            //    this.Value = this.Value + "^" + StatementLine.Substring(6, 1) + "^" + "";
            //}
            if (this.Value != null)
            {
                if (DR_CR.Length == 3)
                {
                    TotalAmount = StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 5 - (this.Value).Replace("^", "").Length - 1);
                }
                else if (DR_CR.Length == 2)
                {
                    TotalAmount = StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 4 - (this.Value).Replace("^", "").Length);
                }
                else
                {
                    TotalAmount = StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.IndexOf(',') + 3 - (this.Value).Replace("^", "").Length);
                }
                string Amount = TotalAmount.Substring(TotalAmount.LastIndexOf(',') + 1);
                string FinalTotal = TotalAmount.Substring(0, TotalAmount.IndexOf(','));
                if (Regex.IsMatch(TotalAmount, @"\d"))
                {
                    if (Regex.IsMatch(Amount.Substring(0, 2), @"^\d+$"))
                    {
                        if (DR_CR.Length == 2)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 4 - (this.Value).Replace("^", "").Length)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                        else if (DR_CR.Length == 1)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.IndexOf(',') + 3 - (this.Value).Replace("^", "").Length)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length + 1, 3);
                            if (StatementLine.Contains("//"))
                            {

                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                        else if (DR_CR.Length == 3)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 5 - (this.Value).Replace("^", "").Length - 1)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                    }
                    else if (Regex.IsMatch(Amount.Substring(0, 1), @"^\d+$"))
                    {
                        if (DR_CR.Length == 2)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 3 - (this.Value).Replace("^", "").Length)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                        else if (DR_CR.Length == 1)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.IndexOf(',') + 2 - (this.Value).Replace("^", "").Length)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length + 1, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                        else if (DR_CR.Length == 3)
                        {
                            this.Value = this.Value + "^" + (StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf(',') + 4 - (this.Value).Replace("^", "").Length)).Replace(",", ".");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.Length - ((this.Value).Replace("^", "").Length - 1));
                            }
                        }
                    }
                    else
                    {
                        if (DR_CR.Length == 1)
                        {
                            TotalAmount = TotalAmount.Substring(0, TotalAmount.IndexOf(','));
                            this.Value = this.Value + "^" + TotalAmount + ".00";
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, StatementLine.Length - ((this.Value).Replace("^", "").Length + 2));
                            }
                        }
                        else if (DR_CR.Length == 2)
                        {
                            TotalAmount = TotalAmount.Substring(0, TotalAmount.IndexOf(','));
                            this.Value = this.Value + "^" + TotalAmount + ".00";
                           // this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 3);
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                               // this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, StatementLine.Length - ((this.Value).Replace("^", "").Length - 2));
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - ((this.Value).Replace("^", "").Length - 3));
                            }
                        }
                        else if (DR_CR.Length == 3)
                        {
                            TotalAmount = TotalAmount.Substring(0, TotalAmount.IndexOf(','));
                            this.Value = this.Value + "^" + TotalAmount + ".00";
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, 3);
                            if (StatementLine.Contains("//"))
                            {
                            }
                            else
                            {
                                this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, StatementLine.Length - ((this.Value).Replace("^", "").Length - 2));
                            }
                        }
                    }
                }
                else
                {
                    this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length, 1) + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length + 1, 3);
                    if (StatementLine.Contains("//"))
                    {
                    }
                    else
                    {
                        this.Value = this.Value + "^^" + StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.Length - ((this.Value).Replace("^", "").Length));
                    }
                }
                //=================================================================AMOUNT COLUMN IS FINISHED=======================================
                //====================================================DR_CR.Length == 2==============================================================================
                if (DR_CR.Length == 2)
                {
                    if (Regex.IsMatch(Amount.Substring(0, 2), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else if (Regex.IsMatch(Amount.Substring(0, 1), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                }

                if (DR_CR.Length == 3)
                {
                    if (Regex.IsMatch(Amount.Substring(0, 2), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else if (Regex.IsMatch(Amount.Substring(0, 1), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 3).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                }
                //====================================================DR_CR.Length == 1==============================================================================
                if (DR_CR.Length == 1)
                {
                    if (Regex.IsMatch(Amount.Substring(0, 2), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 2).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else if (Regex.IsMatch(Amount.Substring(0, 1), @"^\d+$"))
                    {
                        if (StatementLine.Contains("//"))
                        {

                            //this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 1, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 2).Replace("//", "");
                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length , StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 2).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                    else
                    {
                        if (StatementLine.Contains("//"))
                        {

                            this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 2, StatementLine.IndexOf("//") - (this.Value).Replace("^", "").Length + 2).Replace("//", "");
                            if (StatementLine.Contains(System.Environment.NewLine))
                                this.Value = this.Value + "^" + StatementLine.Substring(StatementLine.IndexOf("//") + 2, StatementLine.IndexOf(System.Environment.NewLine) - StatementLine.IndexOf("//") - 2);
                            else
                                this.Value = this.Value + "^" + StatementLine.Substring((StatementLine.IndexOf("//") + 2), (StatementLine.Count() - (StatementLine.IndexOf("//") + 2)));
                        }
                        this.Value = this.Value + "^" + StatementLine.Substring((this.Value).Replace("^", "").Length - 3, StatementLine.Length - (this.Value).Replace("^", "").Length + 3).Replace("\r\n", "") + "^";
                    }
                }


            }

            return this;
        }
    }
}
