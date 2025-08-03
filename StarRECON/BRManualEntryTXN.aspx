<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BRManualEntryTXN.aspx.cs" Inherits="StarRECON.BRManualEntryTXN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" language="javascript">
    function pageLoad() {
  $(document).on('click', '#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__TRN_DT', function() {
     $(this).datepicker("option", "disabled", true);
});
        console.log('pageLoad>function', $(".manual_entry_datepicker").length);
    }
    function roundUpTwo(value) {
        return Math.round((value + Number.EPSILON) * 100) / 100
    }
    function initPageLoad() {
        console.log("> GridView1",$("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length);
        console.log("> GridView1_1",$("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").length);
        console.log("> GridView2",$("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").length);
        console.log("> GridView3",$("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").length);
        if($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").length>0){
            console.log("> ddlopengltype",document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").value);
        }
        if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length == 0 && $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").length == 0 && $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").length == 0 && $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").length == 0) {
            if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").length > 0) {
                console.log(document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").value);
                let openglSelValue = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").value;
                if (openglSelValue == "oc_stmt" || openglSelValue == "oc_gl") {
                    document.getElementById("b_diff_amt").style.display = "none";
                    document.getElementById("id_new_records").style.display = "none";
                    document.getElementById("id_from_records").style.display = "none";
                    //                    document.getElementById("diff_rd_wl").style.display = "none";
                    //                    document.getElementById("old_records").style.display = "none";
                    //                    document.getElementById("new_records").style.display = "none";
                    document.getElementById("<%=btnAdNew.ClientID%>").style.display = "none";
                }
                if(openglSelValue=="")
                {
                  if ($("#b_diff_amt").length > 0) {
                        document.getElementById("b_diff_amt").style.display = "none";
                        document.getElementById("id_new_records").style.display = "none";
                        document.getElementById("id_from_records").style.display = "none";
                        document.getElementById("<%=btnAdNew.ClientID%>").style.display = "none";
                    }
                                        else if($("#diff_rd_wl").length > 0) {
                        document.getElementById("diff_rd_wl").style.display = "none";
                        document.getElementById("old_records").style.display = "none";
                        document.getElementById("new_records").style.display = "none";
                        document.getElementById("<%=btnAddrdwl.ClientID%>").style.display = "none";
                    }
                }

                if (openglSelValue == "RADIANT_V" || openglSelValue == "RADIANT_S" || openglSelValue == "WORLDLI") {
                    if ($("#b_diff_amt").length > 0) {
                        document.getElementById("b_diff_amt").style.display = "none";
                        document.getElementById("id_new_records").style.display = "none";
                        document.getElementById("id_from_records").style.display = "none";
                        document.getElementById("<%=btnAdNew.ClientID%>").style.display = "none";
                    }
                    else {
                        document.getElementById("diff_rd_wl").style.display = "none";
                        document.getElementById("old_records").style.display = "none";
                        document.getElementById("new_records").style.display = "none";
                        document.getElementById("<%=btnAddrdwl.ClientID%>").style.display = "none";
                    }
                }
            }
        }
        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length > 0 || $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").length > 0) {
            var debitUserEntered = "";
            var creditUserEntered = "";
            var closingValueToBeUpdated = "";
            if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length > 0) {
                debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").value;
                creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_ca_0").value;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DEBIT_AMOUNT").value = debitUserEntered;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CREDIT_AMOUNT").value = creditUserEntered;
                closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").jsAmountInput();
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_ca_0").jsAmountInput();

            }
            else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").length > 0) {
                debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").value;
                creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_ca_0").value;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DR_VALUE").value = debitUserEntered;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CR_VALUE").value = creditUserEntered;
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").jsAmountInput();
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_ca_0").jsAmountInput();
            }
            var oldSumOfDebit = document.getElementById("oc_me_dsa_val").innerText;
            var oldSumOfCredit = document.getElementById("oc_me_csa_val").innerText;
            var oldOpeningBal = document.getElementById("oc_me_openbl_val").innerText;
            var oldClosingBal = document.getElementById("oc_me_clsbl_val").innerText;
            var oldYClosingBal = document.getElementById("oc_me_yclsbl_val").innerText;
            var newClosingBal = document.getElementById("oc_me_add_clsbl_val").innerText;
            var objMatchStatus = document.getElementById("oc_me_ma_val");
            var diffMe = document.getElementById("diff_amt_me").innerText;

            /*var newSumOfCreditAmt = addition(parseFloat(oldSumOfCredit), parseFloat(creditUserEntered));
            console.log("newSumOfCreditAmt", newSumOfCreditAmt);
            var newSumOfDebitAmt = addition(parseFloat(oldSumOfDebit), parseFloat(debitUserEntered));
            console.log("newSumOfDebitAmt", newSumOfDebitAmt);
            var newClosingBalanceAmt = BRSubAdd(parseFloat(oldYClosingBal), newSumOfDebitAmt, newSumOfCreditAmt);
            console.log("newClosingBalanceAmt", newClosingBalanceAmt);
            var diffAmt = substraction(parseFloat(oldOpeningBal), newClosingBalanceAmt);
            console.log("diffAmt", diffAmt, parseFloat(oldOpeningBal), newClosingBalanceAmt);
            document.getElementById("diff_amt_me").innerText = isNaN(diffAmt)?"---":diffAmt;
            if (diffAmt == 0) {
                $("#<%=btnAdNew.ClientID%>").removeAttr("disabled");
            }
            else {
                $("#<%=btnAdNew.ClientID%>").attr("disabled", "disabled");
            }*/


            var newSumOfCreditAmt = Decimal.add(parseFloat(oldSumOfCredit), parseFloat(creditUserEntered));
            console.log("newSumOfCreditAmt", newSumOfCreditAmt.toFixed());
            var newSumOfDebitAmt = Decimal.add(parseFloat(oldSumOfDebit), parseFloat(debitUserEntered));
            console.log("newSumOfDebitAmt", newSumOfDebitAmt.toFixed());
            var newClosingBalanceAmt = new Decimal(parseFloat(oldYClosingBal)).sub(newSumOfDebitAmt).add(newSumOfCreditAmt);
            console.log("newClosingBalanceAmt", newClosingBalanceAmt.toFixed());
            var diffAmt = Decimal.sub(parseFloat(oldOpeningBal), newClosingBalanceAmt);
            console.log("diffAmt", diffAmt.toFixed(), parseFloat(oldOpeningBal), newClosingBalanceAmt.toFixed());
            document.getElementById("diff_amt_me").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
            if (diffAmt == 0) {
                $("#<%=btnAdNew.ClientID%>").removeAttr("disabled");
            }
            else {
                $("#<%=btnAdNew.ClientID%>").attr("disabled", "disabled");
            }
        }

        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").length > 0 || $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").length > 0) {

            let openglSelValue = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").value;


            var debitUserEntered = "";
            var creditUserEntered = "";
            var closingValueToBeUpdated = "";
            var diffAmt = "";
            if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").length > 0) {
                debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").value;
                creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").value;
                // document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DEBIT_AMOUNT").value = debitUserEntered;
                <% if (amtdiff==true)
                                                                                           { %>
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PICKUP_AMT_HCI").value = creditUserEntered;
                <%  } %>
                //closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
                //document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").jsAmountInput();
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").jsAmountInput();

            }
            else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").length > 0) {
                debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").value;
                creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").value;
                 <% if (amtdiff==true)  { %>
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = debitUserEntered;
                document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = creditUserEntered;

                 <%  } %>
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").jsAmountInput();
                $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").jsAmountInput();
            }
            if (openglSelValue == "RADIANT_V" || openglSelValue == "RADIANT_S") {
                var bkstcumm = document.getElementById("bkst_cumm").innerText;
                var radiantcumm = document.getElementById("radiant_cumm").innerText;

                var bkst_cumm1 = document.getElementById("bkst_cumm1").innerText;
                var radiant_cumm1 = document.getElementById("radiant_cumm1").innerText;

                diffAmt = Decimal.sub(parseFloat(bkstcumm), radiantcumm);
                //console.log("diffAmt", diffAmt.toFixed(), parseFloat(bkstcumm), radiantcumm.toFixed());
                document.getElementById("diff_amt_rd").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
                document.getElementById("rd_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
                document.getElementById("rd_wl_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
            }
            else {
                var wl_bk_cumm = document.getElementById("wl_bk_cumm").innerText;
                var wlcumm = document.getElementById("wl_cumm").innerText;

                diffAmt = Decimal.sub(parseFloat(wl_bk_cumm), parseFloat(wlcumm));
                //console.log("diffAmt", diffAmt.toFixed(), parseFloat(bkstcumm), radiantcumm.toFixed());
                document.getElementById("diff_amt_rd").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
                document.getElementById("wl_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
                document.getElementById("rd_wl_status1").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
            }
            var diffMe = document.getElementById("diff_amt_rd").innerText;

            /*var newSumOfCreditAmt = addition(parseFloat(oldSumOfCredit), parseFloat(creditUserEntered));
            console.log("newSumOfCreditAmt", newSumOfCreditAmt);
            var newSumOfDebitAmt = addition(parseFloat(oldSumOfDebit), parseFloat(debitUserEntered));
            console.log("newSumOfDebitAmt", newSumOfDebitAmt);
            var newClosingBalanceAmt = BRSubAdd(parseFloat(oldYClosingBal), newSumOfDebitAmt, newSumOfCreditAmt);
            console.log("newClosingBalanceAmt", newClosingBalanceAmt);
            var diffAmt = substraction(parseFloat(oldOpeningBal), newClosingBalanceAmt);
            console.log("diffAmt", diffAmt, parseFloat(oldOpeningBal), newClosingBalanceAmt);
            document.getElementById("diff_amt_me").innerText = isNaN(diffAmt)?"---":diffAmt;
            if (diffAmt == 0) {
                $("#<%=btnAdNew.ClientID%>").removeAttr("disabled");
            }
            else {
                $("#<%=btnAdNew.ClientID%>").attr("disabled", "disabled");
            }*/


            // var newSumOfCreditAmt = Decimal.add(parseFloat(oldSumOfCredit), parseFloat(creditUserEntered));
            //console.log("newSumOfCreditAmt", newSumOfCreditAmt.toFixed());
            // var newSumOfDebitAmt = Decimal.add(parseFloat(oldSumOfDebit), parseFloat(debitUserEntered));
            //  console.log("newSumOfDebitAmt", newSumOfDebitAmt.toFixed());
            //  var newClosingBalanceAmt = new Decimal(parseFloat(oldYClosingBal)).sub(newSumOfDebitAmt).add(newSumOfCreditAmt);
            //  console.log("newClosingBalanceAmt", newClosingBalanceAmt.toFixed());

            if (diffAmt == 0) {
                $("#<%=btnAddrdwl.ClientID%>").removeAttr("disabled");
            }
            else {
                $("#<%=btnAddrdwl.ClientID%>").attr("disabled", "disabled");
            }
        }
    }
    initPageLoad();
</script>
<script type="text/javascript" language="javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function BeginRequestHandler(sender, args) {
        document.getElementById("Uprogress").style.display = "block";
    }
    function EndRequestHandler(sender, args) {
        $(".manual_entry_datepicker").datepicker();
        initPageLoad();
    }
</script>
<script type="text/javascript">
    $(document).ready(function () {
        $(".manual_entry_datepicker").datepicker();
    });
    function substraction(a, b) {
        var maxNum = 0;
        var numSplit1 = a.toString().split('.');
        var numSplit2 = b.toString().split('.');
        var numSplit1_len = (numSplit1.length > 1) ? numSplit1[1].length : 0;
        var numSplit2_len = (numSplit2.length > 1) ? numSplit2[1].length : 0;
        maxNum = (numSplit1_len > numSplit2_len) ? numSplit1_len : numSplit2_len;
        var mult = Math.pow(10, maxNum);
        var num1 = a * mult;
        var num2 = b * mult;
        var num3 = num1.toFixed(0) - num2.toFixed(0);
        var num4 = num3 / mult;
        return num4;
    }
    function addition(a, b) {
        var maxNum = 0;
        var numSplit1 = a.toString().split('.');
        var numSplit2 = b.toString().split('.');
        var numSplit1_len = (numSplit1.length > 1) ? numSplit1[1].length : 0;
        var numSplit2_len = (numSplit2.length > 1) ? numSplit2[1].length : 0;
        maxNum = (numSplit1_len > numSplit2_len) ? numSplit1_len : numSplit2_len;
        var mult = Math.pow(10, maxNum);
        var num1 = a * mult;
        var num2 = b * mult;
        var num3 = num1 + num2;
        var num4 = num3 / mult;
        return num4;
    }
    function BRSubAdd(a, b, c) {
        var maxNum = 0;
        var numSplit1 = a.toString().split('.');
        var numSplit2 = b.toString().split('.');
        var numSplit3 = b.toString().split('.');
        var numSplit1_len = (numSplit1.length > 1) ? numSplit1[1].length : 0;
        var numSplit2_len = (numSplit2.length > 1) ? numSplit2[1].length : 0;
        var numSplit3_len = (numSplit3.length > 1) ? numSplit3[1].length : 0;

        if (numSplit1_len > numSplit2_len && numSplit1_len > numSplit3_len) {
            maxNum = numSplit1_len;
        }
        else if (numSplit2_len > numSplit3_len) {
            maxNum = numSplit2_len;
        }
        else {
            maxNum = numSplit3_len;
        }
        //maxNum = (numSplit1_len > numSplit2_len) ? numSplit1_len : numSplit2_len;
        var mult = Math.pow(10, maxNum);
        var num1 = a * mult;
        var num2 = b * mult;
        var num3 = c * mult;
        var num4 = num1 - num2 + num3;
        var num5 = num4 / mult;
        return num5;
    }

    function ChangeDiffrdwl() {
        var debitUserEntered = "";
        var creditUserEntered = "";
        var closingValueToBeUpdated = "";
        var bkstcumm = "";
        var radiantcumm = "";
        var bkst_cumm1 = "";
        var radiant_cumm1 = "";
        var wl_bk_cumm = "";
        var wlcumm = "";
        var wl_bk_cumm1 = "";
        var wl_cumm1 = "";
        var newSumOfCreditAmt = "";
        var newSumOfDebitAmt = "";
        var diffAmt = "";
        let openglSelValue = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_ddlopengltype").value;
        if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").value;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PICKUP_AMT_HCI").value = debitUserEntered;
            // document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PICKUP_AMT_HCI").value = creditUserEntered;
            //closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
            //document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").jsAmountInput();
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").jsAmountInput();

        }
        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").value;
            // document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DEBIT_AMOUNT").value = debitUserEntered;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PICKUP_AMT_HCI").value = creditUserEntered;
            //closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
            //document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_db_0").jsAmountInput();
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView2_rd_wl_cr_0").jsAmountInput();

        }
        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").value;
            //document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = debitUserEntered;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = -creditUserEntered;
            // $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").jsAmountInput();
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").jsAmountInput();
        }
        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").value;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = debitUserEntered;
            //document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__PAYMENT_AMT").value = creditUserEntered;
            // $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_db1_0").jsAmountInput();
            //  $("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView3_rd_wl_cr1_0").jsAmountInput();
        }
        debitUserEntered = debitUserEntered == "" ? "0" : debitUserEntered;
        creditUserEntered = creditUserEntered == "" ? "0" : creditUserEntered;

        if (openglSelValue == "RADIANT_V" || openglSelValue == "RADIANT_S") {
            bkstcumm = document.getElementById("bkst_cumm").innerText;
            radiantcumm = document.getElementById("radiant_cumm").innerText;

            bkst_cumm1 = document.getElementById("bkst_cumm1").innerText;
            radiant_cumm1 = document.getElementById("radiant_cumm1").innerText;

            if (creditUserEntered != "0") {
                newSumOfCreditAmt = Decimal.add(parseFloat(radiantcumm), parseFloat(creditUserEntered));
                diffAmt = Decimal.sub(parseFloat(bkstcumm), newSumOfCreditAmt);
            }
            else {
                newSumOfDebitAmt = Decimal.sub(parseFloat(radiantcumm), parseFloat(debitUserEntered));
                diffAmt = Decimal.sub(parseFloat(bkstcumm), newSumOfDebitAmt);
            }

            document.getElementById("diff_amt_rd").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
            //document.getElementById("rd_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
            document.getElementById("rd_wl_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        }
        else {
            wl_bk_cumm = document.getElementById("wl_bk_cumm").innerText;
            wlcumm = document.getElementById("wl_cumm").innerText;


            //wl_bk_cumm1 = document.getElementById("wl_bk_cumm1").innerText;
            //wl_cumm1 = document.getElementById("wl_cumm1").innerText;

            if (creditUserEntered != "0") {
                newSumOfCreditAmt = Decimal.sub(parseFloat(wl_bk_cumm), parseFloat(wlcumm));
                diffAmt = Decimal.add(newSumOfCreditAmt, parseFloat(creditUserEntered));
            }
            else {
                newSumOfDebitAmt = Decimal.sub(parseFloat(wl_bk_cumm), parseFloat(wlcumm));
                diffAmt = Decimal.sub(newSumOfDebitAmt, parseFloat(debitUserEntered));
            }

            document.getElementById("diff_amt_rd").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
            //document.getElementById("wl_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
            document.getElementById("rd_wl_status1").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        }
        diffMe = document.getElementById("diff_amt_rd").innerText;



        //diffAmt = Decimal.sub(parseFloat(bkstcumm), newSumOfDebitAmt);
        //console.log("diffAmt", diffAmt.toFixed(), parseFloat(bkstcumm), radiantcumm.toFixed());
        //document.getElementById("diff_amt_rd").innerText = isNaN(diffAmt.toFixed()) ? "---" : diffAmt.toFixed();
        //document.getElementById("rd_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        //document.getElementById("rd_wl_status").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        if (diffAmt == 0) {
            $("#<%=btnAddrdwl.ClientID%>").removeAttr("disabled");
        }
        else {
            $("#<%=btnAddrdwl.ClientID%>").attr("disabled", "disabled");
        }

    }
    function btnSave() {
        var formFieldsMandatory = $('.inputofmanualentry[data-manual-optionable="false"]');
        var formMandatoryFields = formFieldsMandatory.length;
        if (formMandatoryFields > 0) {
            var allFieldsFilled = true;
            formFieldsMandatory.each(function () {
                var $tempField = $(this);
                if ($tempField.val() == "" || $tempField.length == 0) {
                    allFieldsFilled = false;
                }
            });

            if (allFieldsFilled) {
                return true;
            }
            else {
                alert("Please fill mandatory fields!");
                return false;
            }
        }
        else {
            alert("Error occurred!!");
            return false;
        }
    }

    function manualValidation_Numeric(inputVal) {
        var z = inputVal;

        if (!/^[0-9]+$/.test(z)) {
            alert("Please only enter numeric");
            return false;
        }
        return true;
    }
    function updateMe() {
        $(document).ready(function () {
            console.log('>function', $(".manual_entry_datepicker"));
            $(document).find(".manual_entry_datepicker").datepicker();
        });
    }
    function ChangeDiff() {
        var debitUserEntered = "";
        var creditUserEntered = "";
        var closingValueToBeUpdated = "";
        if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_ca_0").value;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DEBIT_AMOUNT").value = debitUserEntered;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CREDIT_AMOUNT").value = creditUserEntered;
        }
        else if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").length > 0) {
            debitUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_da_0").value;
            creditUserEntered = document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_1_oc_me_add_ca_0").value;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__DR_VALUE").value = debitUserEntered;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CR_VALUE").value = creditUserEntered;
        }
        debitUserEntered = debitUserEntered == "" ? "0" : debitUserEntered;
        creditUserEntered = creditUserEntered == "" ? "0" : creditUserEntered;
        var oldSumOfDebit = document.getElementById("oc_me_dsa_val").innerText;
        var oldSumOfCredit = document.getElementById("oc_me_csa_val").innerText;
        var oldOpeningBal = document.getElementById("oc_me_openbl_val").innerText;
        var oldClosingBal = document.getElementById("oc_me_clsbl_val").innerText;
        var oldYClosingBal = document.getElementById("oc_me_yclsbl_val").innerText;
        var newClosingBal = document.getElementById("oc_me_add_clsbl_val").innerText;
        var objMatchStatus = document.getElementById("oc_me_ma_val");
        var diffMe = document.getElementById("diff_amt_me").innerText;

        /*var newSumOfCreditAmt = addition(parseFloat(oldSumOfCredit),parseFloat(creditUserEntered));
        var newSumOfDebitAmt = addition(parseFloat(oldSumOfDebit),parseFloat(debitUserEntered));
        var newClosingBalanceAmt = BRSubAdd(parseFloat(oldYClosingBal), newSumOfDebitAmt, newSumOfCreditAmt);
        var diffAmt = substraction(parseFloat(oldOpeningBal), newClosingBalanceAmt);

        document.getElementById("oc_me_add_clsbl_val").innerText = isNaN(newClosingBalanceAmt) ? "---" : newClosingBalanceAmt;
        document.getElementById("oc_me_ma_val").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        document.getElementById("diff_amt_me").innerText = isNaN(diffAmt) ? "---" : diffAmt;
        if (diffAmt == 0) {
            $("#<%=btnAdNew.ClientID%>").removeAttr("disabled");
        }
        else {
            $("#<%=btnAdNew.ClientID%>").attr("disabled", "disabled");
        }
        if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length > 0) {
            closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
        }*/


        var newSumOfCreditAmt = Decimal.add(parseFloat(oldSumOfCredit), parseFloat(creditUserEntered));
        var newSumOfDebitAmt = Decimal.add(parseFloat(oldSumOfDebit), parseFloat(debitUserEntered));
        var newClosingBalanceAmt = new Decimal(parseFloat(oldYClosingBal)).sub(newSumOfDebitAmt).add(newSumOfCreditAmt);;
        var diffAmt = Decimal.sub(parseFloat(oldOpeningBal), newClosingBalanceAmt);

        document.getElementById("oc_me_add_clsbl_val").innerText = isNaN(newClosingBalanceAmt.toFixed()) ? "---" : newClosingBalanceAmt.toFixed();
        document.getElementById("oc_me_ma_val").innerText = (diffAmt == 0) ? "Matched" : "Unmatched";
        document.getElementById("diff_amt_me").innerText = isNaN(diffAmt) ? "---" : diffAmt.toFixed();
        if (diffAmt == 0) {
            $("#<%=btnAdNew.ClientID%>").removeAttr("disabled");
        }
        else {
            $("#<%=btnAdNew.ClientID%>").attr("disabled", "disabled");
        }
        if ($("#ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_GridView1_oc_me_add_da_0").length > 0) {
            closingValueToBeUpdated = document.getElementById("oc_me_add_clsbl_val").innerText;
            document.getElementById("ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_manualEntry__CLOSING_BALANCE").value = closingValueToBeUpdated;
        }
    }
    function btnAddNew() {
    <% if (amtdiff==true)  { %>
        var fieldsVerification = btnSave();
        if (!fieldsVerification) {
            return false;
        }
        return true;
        <%  } 
          else
          { %>
        return true;
      <%   } %>

    }
</script>
  <script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
    <script type="text/javascript" language="javascript">

        function filterFunction() {
            $('#<%= ddluniqueid.ClientID %>').searchable();
        }


        
    </script>
    <style>
        .txt
        {
            width: 120px !important;
        }
        .txt[readonly]{
            background-color: #e5e5e5;
            border-color: #808080;
            outline:none;
        }
        .tbl_entity_entry
        {
            position: relative;
        }
        .tbl_entity_entry:before
        {
            content: '';
            position: absolute;
            background-color: rgba(200,200,200,0.1);
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
        }
        
        #ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_btnAdNew{
            opacity: 1
        }
          #ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_btnAddrdwl{
            opacity: 1
        }
        
          #ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_btnAddrdwl[disabled]{
            opacity: 0.5
        }
        #ContentPlaceHolder1_ajaxTabContainer_AjaxTerminalConfig_btnAdNew[disabled]{
            opacity: 0.5
        }
        hr.hr-style-silver
        {
            background: #d7d5d5;
            border: 0;
            height: 1px;   
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            BR Manual Entry
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlTerminalConfig" Height="470px" Width="900px" runat="server">
                                                <table width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF"
                                                    align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="970px" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            BR Manual Entry</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <table width="100%" border="0" cellpadding="3" cellspacing="3" bgcolor="#FFFFFF"
                                                                            align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBRManualEntry" runat="server" Text="Choose Type" Width="105px"
                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rbListChooseMode" runat="Server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                                            OnSelectedIndexChanged="rbListChooseMode_SelectedIndexChanged" AutoPostBack="True">
                                                                                            <asp:ListItem Text="File Based" Value="file"></asp:ListItem>
                                                                                            <asp:ListItem Text="Open Close" Value="open_close"></asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <%  if (formView == "file")
                                                                                   { %>
                                                                                <tr style="padding-left: 100px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblentityname" runat="server" Text="Entity Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlentityname" runat="server" Width="185px" CssClass="ddl"
                                                                                            ToolTip="Entity Name" AutoPostBack="True" OnSelectedIndexChanged="ddlentityname_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="6">
                                                                                        <% if (fileViewFormIn=="dynamic")
                                                                                           { %>
                                                                                        <asp:Table CssClass="tbl_entity_entry" ID="solutions" runat="server" Width="100%">
                                                                                        </asp:Table>
                                                                                        <% } else { %>
                                                                                         <asp:Table CssClass="tbl_entity_entry" ID="solutions_static" runat="server" Width="100%">
                                                                                        </asp:Table>
                                                                                         <% } %>
                                                                                    </td>
                                                                                </tr>
                                                                                <% } %>
                                                                                <% if (formView == "open_close" || formView == "radiant-worldline")
                                                                                   { %>
                                                                                <tr style="padding-left: 100px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblopengltype" runat="server" Text="Open Close Type" Width="105px"
                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlopengltype" runat="server" Width="185px" CssClass="ddl"
                                                                                            ToolTip="Open Close Type" AutoPostBack="True" OnSelectedIndexChanged="ddlopengltype_SelectedIndexChanged">
                                                                                            <asp:ListItem Value="" Selected="True">Select</asp:ListItem>
                                                                                            <asp:ListItem Value="oc_stmt">Statement Open Close</asp:ListItem>
                                                                                            <asp:ListItem Value="oc_gl">GL Open Close</asp:ListItem>
                                                                                             <asp:ListItem Value="WORLDLI">World Line</asp:ListItem>
                                                                                              <asp:ListItem Value="RADIANT_V">Radiant VF</asp:ListItem>
                                                                                              <asp:ListItem Value="RADIANT_S">Radiant SME</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lbltxndate" runat="server" Text="Txn Date" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddltxndate" runat="server" Width="185px" CssClass="ddl" ToolTip="Txn Date"
                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddltxndate_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblaccno" runat="server" Text="Acc No." Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlaccno" runat="server" Width="185px" CssClass="ddl" ToolTip="Acc No."
                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlaccno_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                  <% if (oc_type == "RADIANT_V" || oc_type == "RADIANT_S" || oc_type == "WORLDLI")
                                                                                   { %>
                                                                                 <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblbkstdate" runat="server" Text="Statement Date." Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlstmtdate" runat="server" Width="185px" CssClass="ddl" ToolTip="Statement Date."
                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlstmtdate_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>

                                                                                  <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblcrtype" runat="server" Text="Credit Type." Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlcrtype" runat="server" Width="185px" CssClass="ddl" ToolTip="Credit Type."
                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlcrtype_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>

                                                                                  <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lbluniqueid" runat="server" Text="Unique Id." Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddluniqueid" runat="server" Width="185px" CssClass="ddl" ToolTip="unique id."
                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddluniqueid_SelectedIndexChanged" onclick="filterFunction()">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                 <% } %>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                    <hr class="hr-style-silver"/>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="6">
                                                                                        <asp:Table CssClass="tbl_gl_entry" ID="tbl_gl_entry" runat="server" Width="100%">
                                                                                        </asp:Table>
                                                                                    </td>
                                                                                </tr>
                                                                                <% } %>
                                                                            </tbody>
                                                                        </table>
                                                                    </td>
                                                                    <td background="Images/cureve_08.jpg">
                                                                        &nbsp;
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_12.jpg">
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center">
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <% if (formView == "file")
                                                       { %>
                                                    <tr>
                                                        <td colspan="4" align="center">
                                                            <asp:Button ID="btnNewInt" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                            <asp:Button ID="btnEditInt" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                            <asp:Button ID="btnSaveInt" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent" OnClientClick=" return btnSave()">
                                                            </asp:Button>
                                                            <asp:Button ID="btnDeleteInt" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                OnClientClick="return (this.value=='Delete')?window.confirm('Are you sure to delete this entry?'):true"
                                                                CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                                Height="26px" Width="80px"></asp:Button>
                                                            <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                                Height="26px" Width="80px"></asp:Button>
                                                        </td>
                                                    </tr>
                                                    <% } %>
                                                    <% if (formView == "open_close")
                                                       { %>
                                                    <tr>
                                                        <td colspan="4" align="center">
                                                        </td>
                                                    </tr>
                                                    <% } %>
                                                    <tr>
                                                        <td>
                                                            <br />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                        </td>
                                                    </tr>
                                                    <% if (formView == "file")
                                                       { %>
                                                    <tr>
                                                        <td style="display: flex; align-items: center; justify-content: center;">
                                                            <asp:GridView ID="gvManualEntry" DataKeyNames="TXN_UNIQUE_ID" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                OnRowCreated="gvManualEntry_RowCreated" OnRowDeleting="gvManualEntry_RowDeleting"
                                                                OnRowDataBound="gvManualEntry_RowDataBound" OnSelectedIndexChanged="gvManualEntry_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_UNIQUE_ID" HeaderText="Txn Unique ID"></asp:BoundField>
                                                                    <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity Name"></asp:BoundField>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Transaction Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="MANUAL_ENTRY_STATUS" HeaderText="Status"></asp:BoundField>
                                                                    <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                        ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <% } %>
                                                    <% if (formView == "open_close")
                                                       { %>
                                                    <tr>
                                                        <td style="text-align: center">
                                                            <b id="b_diff_amt">Difference Amount: <span id="diff_amt_me">---</span></b>
                                                            <br />
                                                            <br />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="display: flex; align-items: center; justify-content: center;">
                                                            <div>
                                                            <div id="id_from_records" class="from_records" style="width:100%"><span class="lbl">From Records:</span></div>
                                                             <% if (oc_type == "oc_stmt")
                                                                { %>
                                                                 <asp:GridView ID="gvManualEntry_opengl" DataKeyNames="TXN_DATE" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                 OnDataBound="gvManualEntry_opengl_DataBound"
                                                                OnRowCreated="gvManualEntry_opengl_RowCreated" OnRowDeleting="gvManualEntry_opengl_RowDeleting"
                                                                OnRowDataBound="gvManualEntry_opengl_RowDataBound" OnSelectedIndexChanged="gvManualEntry_opengl_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="ACC_NO" HeaderText="Acc Number"></asp:BoundField>
                                                                     <asp:TemplateField HeaderText="Sum of Debit">
                                                                        <ItemTemplate>
                                                                             <span id="oc_me_dsa_val"><%#Eval("DEBIT_SUM_AMT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Sum of Credit">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_csa_val"><%#Eval("CREDIT_SUM_AMT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Opening Balance">
                                                                        <ItemTemplate>
                                                                             <span id="oc_me_openbl_val"><%#Eval("OPENING_BAL")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Closing Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_clsbl_val"><%#Eval("CLOSING_BAL")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Yesterday Opening Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_yclsbl_val"><%#Eval("YESTERDAY_CLOSING_BAL")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="MATCH_FLG" HeaderText="Match Status"></asp:BoundField>
                                                                </Columns>
                                                            </asp:GridView>
                                                              <% } else { %>
                                                               <asp:GridView ID="gvManualEntry_opengl_1" DataKeyNames="TXN_DATE" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                 OnDataBound="gvManualEntry_opengl_DataBound"
                                                                OnRowCreated="gvManualEntry_opengl_RowCreated" OnRowDeleting="gvManualEntry_opengl_RowDeleting"
                                                                OnRowDataBound="gvManualEntry_opengl_RowDataBound" OnSelectedIndexChanged="gvManualEntry_opengl_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="GL_CODE" HeaderText="GL Code"></asp:BoundField>
                                                                     <asp:TemplateField HeaderText="Sum of Debit">
                                                                        <ItemTemplate>
                                                                             <span id="oc_me_dsa_val"><%#Eval("DEBIT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Sum of Credit">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_csa_val"><%#Eval("CREDIT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Opening Balance">
                                                                        <ItemTemplate>
                                                                             <span id="oc_me_openbl_val"><%#Eval("LCY_BALANCE")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Closing Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_clsbl_val"><%#Eval("CLOSING_BALANCE")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Yesterday Opening Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_yclsbl_val"><%#Eval("YESTERDAY_CLOSING_BAL")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="MATCH_FLG" HeaderText="Match Status"></asp:BoundField>
                                                                </Columns>
                                                            </asp:GridView>
                                                               <% } %>
                                                           
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><br /><br /></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="display: flex; align-items: center; justify-content: center;">
                                                            <div>
                                                            <div id="id_new_records" class="new_records" style="width:100%"><span class="lbl">New Record to be added:</span></div>
                                                           
                                                             <% if (oc_type == "oc_stmt")
                                                                { %>
                                                                <asp:GridView ID="GridView1" DataKeyNames="TXN_DATE" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                OnDataBound="gvManualEntry_opengl_DataBound"
                                                                OnRowCreated="gvManualEntry_opengl_RowCreated" OnRowDeleting="gvManualEntry_opengl_RowDeleting"
                                                                OnRowDataBound="gvManualEntry_opengl_RowDataBound" OnSelectedIndexChanged="gvManualEntry_opengl_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="ACC_NO" HeaderText="Acc Number"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Debit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox ID="oc_me_add_da" autocomplete="off" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Debit Amount" Value='0' OnKeyup="ChangeDiff()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Credit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="oc_me_add_ca" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Credit Amount" Value='0' OnKeyup="ChangeDiff()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="OPENING_BAL" HeaderText="Opening Balance"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Closing Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_add_clsbl_val"><%#Eval("CLOSING_BAL")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                      <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_ma_val"><%#Eval("MATCH_FLG")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                             <% } else { %>
                                                             <asp:GridView ID="GridView1_1" DataKeyNames="TXN_DATE" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                OnDataBound="gvManualEntry_opengl_DataBound"
                                                                OnRowCreated="gvManualEntry_opengl_RowCreated" OnRowDeleting="gvManualEntry_opengl_RowDeleting"
                                                                OnRowDataBound="gvManualEntry_opengl_RowDataBound" OnSelectedIndexChanged="gvManualEntry_opengl_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date" ></asp:BoundField>
                                                                    <asp:BoundField DataField="GL_CODE" HeaderText="GL Code"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Debit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox ID="oc_me_add_da" autocomplete="off" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Debit Amount" Value='0' OnKeyup="ChangeDiff()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Credit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="oc_me_add_ca" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Credit Amount" Value='0' OnKeyup="ChangeDiff()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="LCY_BALANCE" HeaderText="Opening Balance"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Closing Balance">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_add_clsbl_val"><%#Eval("CLOSING_BALANCE")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                      <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="oc_me_ma_val"><%#Eval("MATCH_FLG")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>

                                                             <% } %>
                                                            
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <br /><br />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" align="center">
                                                            <asp:Button ID="btnAdNew" OnClick="btnAddNew_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent" OnClientClick=" return btnAddNew()" disabled="disabled">
                                                            </asp:Button>
                                                           
                                                        </td>
                                                    </tr>
                                                    <% } %>

                                                     <% if (formView == "radiant-worldline")
                                                       { %>
                                                          <tr>
                                                        <td style="text-align: center">
                                                            <b id="diff_rd_wl">Difference Amount: <span id="diff_amt_rd">---</span></b>
                                                            <br />
                                                            <br />
                                                        </td>
                                                    </tr>
                                                      <tr>
                                                        <td style="display: flex; align-items: center; justify-content: center;">
                                                            <div>
                                                            <div id="old_records" class="from_records" style="width:100%"><span class="lbl">From Records:</span></div>
                                                             <% if (oc_type == "RADIANT_V" || oc_type == "RADIANT_S")
                                                                { %>
                                                                 <asp:GridView ID="gvradiant"  runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                 OnDataBound="gvradiant_DataBound"
                                                                OnRowCreated="gvradiant_RowCreated" OnRowDeleting="gvradiant_RowDeleting"
                                                                OnRowDataBound="gvradiant_RowDataBound" OnSelectedIndexChanged="gvradiant_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="AC_NUM1" HeaderText="Acc Number"></asp:BoundField>
                                                                    
                                                                  

                                                                          <asp:TemplateField HeaderText="BKST AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="bkst_cumm"><%#Eval("AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                          <asp:TemplateField HeaderText="RADIANT AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="radiant_cumm"><%#Eval("CUML_AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    

                                                                      <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="rd_status"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    
                                                                </Columns>
                                                            </asp:GridView>
                                                              <% } else { %>
                                                               <asp:GridView ID="gvworldline"  runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                 OnDataBound="gvradiant_DataBound"
                                                                OnRowCreated="gvradiant_RowCreated" OnRowDeleting="gvradiant_RowDeleting"
                                                                OnRowDataBound="gvradiant_RowDataBound" OnSelectedIndexChanged="gvradiant_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                       <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="AC_NUM1" HeaderText="Acc Number"></asp:BoundField>
                                                                    
                                                                               <asp:TemplateField HeaderText="BKST AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="wl_bk_cumm"><%#Eval("AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                             <asp:TemplateField HeaderText="World AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="wl_cumm"><%#Eval("CUML_AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                      <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="wl_status"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                           
                                                                </Columns>
                                                            </asp:GridView>
                                                               <% } %>


                                                                 <tr>
                                                        <td><br /><br /></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="display: flex; align-items: center; justify-content: center;">
                                                            <div>
                                                            <div id="new_records" class="new_records" style="width:100%"><span class="lbl">New Record to be added:</span></div>
                                                           
                                                             <% if (oc_type == "RADIANT_V" || oc_type == "RADIANT_S")
                                                                { %>
                                                                <asp:GridView ID="GridView2" runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                OnDataBound="gvradiant_DataBound"
                                                                OnRowCreated="gvradiant_RowCreated" OnRowDeleting="gvradiant_RowDeleting"
                                                                OnRowDataBound="gvradiant_RowDataBound" OnSelectedIndexChanged="gvradiant_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>

                                                                 <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="AC_NUM1" HeaderText="Acc Number"></asp:BoundField>
                                                                    
                                                                    

                                                                                    <asp:TemplateField HeaderText="BKST AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="bkst_cumm1"><%#Eval("AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="RADIANT AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="radiant_cumm1"><%#Eval("CUML_AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Debit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="rd_wl_db" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Credit Amount" Value='0' OnKeyup="ChangeDiffrdwl()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Credit Amount" >
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="rd_wl_cr" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Credit Amount" Value='0' OnKeyup="ChangeDiffrdwl()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                     <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="rd_wl_status"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                           
                                                                 
                                                                </Columns>
                                                            </asp:GridView>
                                                             <% } else { %>
                                                             <asp:GridView ID="GridView3"  runat="server" EmptyDataText="No Records Found"
                                                                CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                                                OnDataBound="gvradiant_DataBound"
                                                                OnRowCreated="gvradiant_RowCreated" OnRowDeleting="gvradiant_RowDeleting"
                                                                OnRowDataBound="gvradiant_RowDataBound" OnSelectedIndexChanged="gvradiant_SelectedIndexChanged">
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>

                                                                 <asp:BoundField DataField="TXN_DATE" HeaderText="Txn Date"></asp:BoundField>
                                                                    <asp:BoundField DataField="AC_NUM1" HeaderText="Acc Number"></asp:BoundField>
                                                                    
                                                                

                                                                                <asp:TemplateField HeaderText="BKST AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="wl_bk_cumm1"><%#Eval("AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="World Line AMOUNT">
                                                                        <ItemTemplate>
                                                                              <span id="wl_cumm1"><%#Eval("CUML_AMOUNT")%></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                           
                                                           <asp:TemplateField HeaderText="Debit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="rd_wl_db1" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="debit Amount" Value='0' OnKeyup="ChangeDiffrdwl()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                      <asp:TemplateField HeaderText="Credit Amount">
                                                                        <ItemTemplate>
                                                                             <asp:TextBox autocomplete="off" ID="rd_wl_cr1" runat="server" AutoCompleteType="Disabled"
                                                                    CssClass="txt" ToolTip="Credit Amount" Value='0' OnKeyup="ChangeDiffrdwl()"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                     <asp:TemplateField HeaderText="Match Status">
                                                                        <ItemTemplate>
                                                                              <span id="rd_wl_status1"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                  
                                                                </Columns>
                                                            </asp:GridView>

                                                             <% } %>
                                                            
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <br /><br />
                                                        </td>
                                                    </tr>
                     


                                                           
                                                            </div>
                                                        </td>
                                                    </tr>

                                                           <tr>
                                                        <td colspan="4" align="center">
                                                            <asp:Button ID="btnAddrdwl" OnClick="btnAddrdwl_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent" OnClientClick=" return btnAddNew()" disabled="disabled">
                                                            </asp:Button>
                                                           
                                                        </td>
                                                    </tr>


                                                         <% } %>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                                <table align="right">
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            <div id="Div1" runat="server" style="position: absolute; top: 190px; left: 250px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblTerminalVal" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
            <asp:HiddenField ID="hfExistingTxnUniqueId" runat="server" />
            <asp:HiddenField ID="hfExistingFileId" runat="server" />
            <asp:HiddenField ID="hfExistingEntityId" runat="server" />
            <script type="text/javascript">
                updateMe();
                console.log('kkkkkkk');
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
