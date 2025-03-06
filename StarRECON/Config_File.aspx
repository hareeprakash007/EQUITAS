<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_File.aspx.cs" Inherits="StarRecon.Config_File" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%=PnlFileId.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%=PnlFileStructure.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%=PnlFileField.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%=gvFileField.ClientID %>").css("width", $(window).width() * 80 / 100 + "px");
            $("#<%=divFileFieldGrid.ClientID %>").css("width", $(window).width() * 80 / 100 + "px");
            $("#<%=divFileStructGrid.ClientID %>").css("width", $(window).width() * 84 / 100 + "px");
            $("#<%=gvFileStructure.ClientID %>").css("width", $(window).width() * 84 / 100 + "px");
            var gvFileStruct = document.getElementById("<%= gvFileStructure.ClientID %>");
            var gvFileField = document.getElementById("<%= gvFileField.ClientID %>");
            if (gvFileField.rows.length > 1) {
                if (navigator.appName.indexOf("Microsoft Internet Explorer") != -1) {
                    $("#<%= txtFieldOrder.ClientID %>").val(parseInt(gvFileField.rows.length));
                }
                else {
                    $("#<%= txtFieldOrder.ClientID %>").val(parseInt(gvFileField.rows.length));
                }
            }
            else
                $("#<%= txtFieldOrder.ClientID %>").val('1');

            if (gvFileStruct.rows.length > 1) {
                for (i = 1; i < gvFileStruct.rows.length; i++) {
                    if (navigator.appName.indexOf("Microsoft Internet Explorer") != -1) {
                        if (gvFileStruct.rows[i].cells[3].innerText.replace("&nbsp;", "") == "DETAIL" && gvFileStruct.rows[i].cells[4].innerText.replace("&nbsp;", "") == "F" && gvFileStruct.rows[i].cells[5].innerText.replace("&nbsp;", "") == "SLST (Single Line Single Transaction)") {
                            if (gvFileField.rows.length > 1) {
                                $("#<%= txtStartPos.ClientID %>").val(parseInt(gvFileField.rows[gvFileField.rows.length - 1].cells[9].innerText.replace("&nbsp;", "")) + parseInt(gvFileField.rows[gvFileField.rows.length - 1].cells[11].innerText.replace("&nbsp;", "")));
                            }
                            else {
                                $("#<%= txtStartPos.ClientID %>").val('1');
                            }
                            $('#<%= ddlStartPosBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').attr('disabled', 'disabled');
                            $("#<%= ddlLineNo.ClientID %> option:contains('1')").attr('selected', 'selected');
                            $('#<%= ddlFieldAvailability.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').attr('disabled', 'disabled');
                            break;
                        }
                        else if (gvFileStruct.rows[i].cells[3].innerText.replace("&nbsp;", "") == "DETAIL" && gvFileStruct.rows[i].cells[4].innerText.replace("&nbsp;", "") == "V" && gvFileStruct.rows[i].cells[5].innerText.replace("&nbsp;", "") == "SLST (Single Line Single Transaction)") {
                            $("#<%= txtStartPos.ClientID %>").val('1');
                            $('#<%= ddlStartPosBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').attr('disabled', 'disabled');
                            $("#<%= ddlLineNo.ClientID %> option:contains('1')").attr('selected', 'selected');
                            $('#<%= ddlFieldAvailability.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').attr('disabled', 'disabled');
                            break;
                        }
                        else {
                            $('#<%= ddlStartPosBy.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').removeAttr('disabled', 'disabled');
                            // $('#<%= ddlFieldAvailability.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').removeAttr('disabled', 'disabled');
                            break;
                        }
                    }
                    else {
                        if (gvFileStruct.rows[i].cells[3].textContent.replace("&nbsp;", "") == "DETAIL" && gvFileStruct.rows[i].cells[4].textContent.replace("&nbsp;", "") == "F" && gvFileStruct.rows[i].cells[5].textContent.replace("&nbsp;", "") == "SLST (Single Line Single Transaction)") {
                            if (gvFileField.rows.length > 1) {
                                $("#<%= txtStartPos.ClientID %>").val(parseInt(gvFileField.rows[1].cells[9].textContent.replace("&nbsp;", "")) + parseInt(gvFileField.rows[1].cells[11].textContent.replace("&nbsp;", "")));
                            }
                            else {
                                $("#<%= txtStartPos.ClientID %>").val('1');
                            }
                            $('#<%= ddlStartPosBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').attr('disabled', 'disabled');
                            $("#<%= ddlLineNo.ClientID %> option:contains('1')").attr('selected', 'selected');
                            // $('#<%= ddlFieldAvailability.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').attr('disabled', 'disabled');
                            break;
                        }
                        else if (gvFileStruct.rows[i].cells[3].textContent.replace("&nbsp;", "") == "DETAIL" && gvFileStruct.rows[i].cells[4].textContent.replace("&nbsp;", "") == "V" && gvFileStruct.rows[i].cells[5].textContent.replace("&nbsp;", "") == "SLST (Single Line Single Transaction)") {
                            $('#<%= ddlStartPosBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').attr('disabled', 'disabled');
                            $("#<%= txtStartPos.ClientID %>").val('1');
                            $("#<%= ddlLineNo.ClientID %> option:contains('1')").attr('selected', 'selected');
                            //$('#<%= ddlFieldAvailability.ClientID %>').attr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').attr('disabled', 'disabled');
                            break;
                        }
                        else {
                            $('#<%= ddlStartPosBy.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= ddlFieldLengthBy.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= ddlKeywordPosition.ClientID %>').removeAttr('disabled', 'disabled');
                            //$('#<%= ddlFieldAvailability.ClientID %>').removeAttr('disabled', 'disabled');
                            $('#<%= txtKeyword.ClientID %>').removeAttr('disabled', 'disabled');
                            break;
                        }
                    }
                }

            }

            $("#<%= btnFileStructSave.ClientID %>").click(function () {
                return ValidateFileStruct();
            });
            $("#<%= btnFileStructureAuthorize.ClientID %>").click(function () {
                return ValidateFileStruct();
            });
            $("#<%= btnFileFieldUpdateAll.ClientID %>").click(function () {
                return ValidateFileField();
            });
            $("#<%= btnFileStructureReject.ClientID %>").click(function () {
                $("#<%= ddlReasonCode.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtRemark.ClientID %>").removeAttr("disabled", "disabled");
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlReasonCode.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select Reason.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRemark.ClientID %>").val() == " ") {
                    Msg = Msg + Count + '. Please Select Remark.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= btnFileFieldDeleteAll.ClientID %>").click(function () {
                $("#<%= ddlReason.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtRemarks.ClientID %>").removeAttr("disabled", "disabled");
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlReason.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select Reason.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRemarks.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Select Remark.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= txtFieldLength.ClientID %>").keypress(function (event) {
                if ($("#<%= ddlFieldLengthBy.ClientID %>").val() == "P") {
                    $("#<%= txtFieldLength.ClientID %>").attr('maxlength', '5');
                    return isNumeric("#<%= txtFieldLength.ClientID %>", event);
                }
                else if ($("#<%= ddlFieldLengthBy.ClientID %>").val() == "C") {
                    $("#<%= txtFieldLength.ClientID %>").attr('maxlength', '1');
                }
                else if ($("#<%= ddlFieldLengthBy.ClientID %>").val() == "W") {
                    $("#<%= txtFieldLength.ClientID %>").attr('maxlength', '10');
                }
            });

            $("#<%= ddlFieldLengthBy.ClientID %>").change(function (event) {
                if ($("#<%= ddlFieldLengthBy.ClientID %>").val() == "EOL") {
                    $("#<%= txtFieldLength.ClientID %>").attr('disabled', 'disabled');
                    $("#<%= txtFieldLength.ClientID %>").val('EOL');
                }
                else {
                    $("#<%= txtFieldLength.ClientID %>").val('');
                    $("#<%= txtFieldLength.ClientID %>").removeAttr('disabled');
                }
            });
            $("#<%= txtStartPos.ClientID %>").keypress(function (event) {
                if ($("#<%= ddlStartPosBy.ClientID %>").val() == "P") {
                    $("#<%= txtStartPos.ClientID %>").attr('maxlength', '5');
                    return isNumeric("#<%= txtFieldLength.ClientID %>", event);
                }
                else if ($("#<%= ddlStartPosBy.ClientID %>").val() == "C") {
                    $("#<%= txtStartPos.ClientID %>").attr('maxlength', '1');
                }
                else {
                    $("#<%= txtStartPos.ClientID %>").attr('maxlength', '10');
                }
            });

            $("#<%= btnFileFieldSave.ClientID %>").click(function () {
                return ValidateFileField();

            });
            $("#<%= btnFileIdNext.ClientID %>").click(function () {
                return ValidateFileId();
            });
            $("#<%= btnFileFieldUpdateAll.ClientID %>").click(function () {
                if ($("#<%= ddlFileId.ClientID %>").val() == "0" && $("#<%= txtFileDesc.ClientID %>").val() == "") {
                    alert('Select the FileId');
                    return false;
                }
                else
                    return true;
            });
            $("#<%= btnFileFieldDeleteAll.ClientID %>").click(function () {
                if ($("#<%= ddlFileId.ClientID %>").val() == "0" && $("#<%= txtFileDesc.ClientID %>").val() == "") {
                    alert('Select the FileId');
                    return false;
                }
                else
                    return true;

            });
            $("#<%= ddlFileId.ClientID %>").change(function () {
                if ($("#<%= ddlFileId.ClientID %>").val() != "0") {
                    $("#<%= txtFileDesc.ClientID %>").val($('#<%= ddlFileId.ClientID %>').find('option:selected').text());
                }
                else {
                    $("#<%= txtFileDesc.ClientID %>").val('');
                }
            });
            $("#<%= btnFileStructPrev.ClientID %>").click(function () {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(0);

                return false;
            });
            $("#<%= btnFileStructNext.ClientID %>").click(function () {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(2);
                return false;
            });
            $("#<%= btnFileFieldPrev.ClientID %>").click(function () {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(1);
                return false;
            });
            $("#<%= rbtnRecordMode.ClientID %>").click(function () {
                CheckRecordType();
            });
            $("#<%= ddlTxnSplitBy.ClientID %>").change(function () {
                CheckSplitTxn();
            });
            $("#<%= rbtnTxnIdentifier.ClientID %>").click(function () {
                CheckKeyword();
            });
            $("#<%= ddlTxnMode.ClientID %>").change(function () {
                ChangeTxnMode("Change");
            });
            $("#<%= ddlRecordType.ClientID %>").change(function () {
                ChangeRecordType();
                return false;
            });

            $("#<%= btnFileStructClear.ClientID %>").click(function () {
                ClearFileStruct();
                return false;
            });
            $("#<%= btnFileFieldClear.ClientID %>").click(function () {
                ClearFileField('Client');
                return false;
            });
            $("#<%= ddlFieldType.ClientID %>").change(function () {
                if ($("#<%= ddlFieldType.ClientID %>").val() != "D") {
                    $('#<%=ddlDateFormat.ClientID %>').get(0).selectedIndex = 0;
                    $('#<%= ddlDateFormat.ClientID %>').attr('disabled', 'disabled');
                }
                else
                    $('#<%= ddlDateFormat.ClientID %>').removeAttr('disabled');
            });
            $("#<%= ddlRecordTypeFileField.ClientID %>").change(function () {
                if ($("#<%= ddlRecordTypeFileField.ClientID %>").val() == "0") {
                    alert('Select Record Type ');
                    return false;
                }
                else
                    return true;

            });
        }
        function ChangeRecordType() {
            if ($("#<%= ddlRecordType.ClientID %>").val() == "D")
                $("#<%= ddlTxnMode.ClientID %>").removeAttr('disabled');
            else
                $("#<%= ddlTxnMode.ClientID %>").attr('disabled', 'disabled');
        }
        function ValidateFileStruct() {
            var Msg = '';
            var Count = 1;

            if ($("#<%= ddlFileId.ClientID %>").val() == "0" && $("#<%= txtFileDesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter FileId Description.' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordType.ClientID %>").val() == "0" && $('#<%=hfUpdateFlagFileStruct.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Select Record Type.' + '\n';
                Count++;
            }
            if ($("#<%= ddlTxnMode.ClientID %>").val() == "0" && $("#<%= ddlRecordType.ClientID %>").val() == "D") {
                Msg = Msg + Count + '. Select Transaction Mode.' + '\n';
                Count++;
            }
            if ($("#<%= ddlTxnMode.ClientID %>").val() == "5" && $("#<%= ddlModuleName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Module Name.' + '\n';
                Count++;
            }
            if ($('#<%=rbtnRecordMode.ClientID %> input:checked').val() == "F" && $('#<%= txtRecordLength.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Record Length.' + '\n';
                Count++;
            }
            if ($('#<%=rbtnRecordMode.ClientID %> input:checked').val() == "V" && $('#<%= txtFieldSeperator.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Field Seperator.' + '\n';
                Count++;
            }

            if ($('#<%=ddlTxnSplitBy.ClientID %>').val() == "2" && $('#<%= txtTxnSeperator.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Transaction Seperator.' + '\n';
                Count++;
            }

            if ($('#<%=rbtnTxnIdentifier.ClientID %> input:checked').val() == "Y") {
                if ($("#<%= txtTxnBreakers.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction Breakers.' + '\n';
                    Count++;
                }
                if ($("#<%= txtStartingIdentifier.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction Starting Identifier.' + '\n';
                    Count++;
                }
                if ($("#<%= txtEndingIdentifier.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction Ending Identifier.' + '\n';
                    Count++;
                }
            }
            if ($("#<%= txtUploadSeperator.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Upload Seperator Character.' + '\n';
                Count++;
            }
            if ($("#<%= ddlTxnMode.ClientID %>").val() == "3" && $("#<%= txtNoOfLine.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter No of Line .' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }
        function ValidateFileField() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlFileId.ClientID %>").val() == "0" && $("#<%= txtFileDesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter FileId Description.' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordTypeFileField.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Record Type.' + '\n';
                Count++;
            }
            if ($("#<%= txtFieldName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Field Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtFieldOrder.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Field Order.' + '\n';
                Count++;
            }
            if ($("#<%= ddlFieldType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Field Type.' + '\n';
                Count++;
            }
            if ($("#<%= ddlLineNo.ClientID %>").val() == "--Select--") {
                Msg = Msg + Count + '. Select Line No.' + '\n';
                Count++;
            }
            if ($("#<%= txtStartPos.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Start Position.' + '\n';
                Count++;
            }
            if ($("#<%= txtFieldLength.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Field Length.' + '\n';
                Count++;
            }
            if ($("#<%= ddlFieldType.ClientID %>").val() == "D" && $("#<%= ddlDateFormat.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Date Format.' + '\n';
                Count++;
            }
            if ($("#<%= txtKeyword.ClientID %>").val() != "" && $("#<%= ddlKeywordPosition.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Keyword Position.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }

        function CheckRecordType() {
            if ($('#<%=rbtnRecordMode.ClientID %> input:checked').val() == "F") {
                $('#<%= txtFieldSeperator.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtRecordLength.ClientID %>').removeAttr('disabled');
            }
            else {
                $('#<%= txtFieldSeperator.ClientID %>').removeAttr('disabled');
                // $('#<%= txtRecordLength.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtRecordLength.ClientID %>').removeAttr('disabled');

            }
        }
        function CheckSplitTxn() {
            if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "2") {
                if ($('#<%=ddlTxnSplitBy.ClientID %>').val() != "0") {
                    $('#<%= txtTxnSeperator.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%= txtTxnSeperator.ClientID %>').val('');
                }
                else {
                    $('#<%= txtTxnSeperator.ClientID %>').attr('disabled', 'disabled');
                    $('#<%= txtTxnSeperator.ClientID %>').val('');
                }
            }
        }
        function CheckKeyword() {

            if ($('#<%=rbtnTxnIdentifier.ClientID %> input:checked').val() == "N") {
                $('#<%= txtTxnBreakers.ClientID %>').val('');
                $('#<%= txtStartingIdentifier.ClientID %>').val('');
                $('#<%= txtEndingIdentifier.ClientID %>').val('');
                $('#<%= txtStartingIdentifier.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtEndingIdentifier.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtTxnBreakers.ClientID %>').attr('disabled', 'disabled');
            }
            else {
                $('#<%= txtTxnBreakers.ClientID %>').val('');
                $('#<%= txtStartingIdentifier.ClientID %>').val('');
                $('#<%= txtEndingIdentifier.ClientID %>').val('');
                $('#<%= txtStartingIdentifier.ClientID %>').removeAttr('disabled');
                $('#<%= txtEndingIdentifier.ClientID %>').removeAttr('disabled');
                $('#<%= txtTxnBreakers.ClientID %>').removeAttr('disabled');
            }
        }
        function ChangeTxnMode(Stage) {
            if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "1") {
                $('#<%= txtNoOfLine.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtNoOfLine.ClientID %>').val('1');
                $('#<%= ddlTxnSplitBy.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtTxnSeperator.ClientID %>').attr('disabled', 'disabled');
                $('#<%= ddlModuleName.ClientID %>').attr('disabled', 'disabled');
                if (Stage == "Change") {
                    $('#<%= txtTxnSeperator.ClientID %>').val('');
                    $('#<%= ddlModuleName.ClientID %>').val('');
                }
            }
            else if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "2") {
                $('#<%= ddlTxnSplitBy.ClientID %>').removeAttr('disabled');
                $('#<%= txtNoOfLine.ClientID %>').val('1');
                $('#<%= txtNoOfLine.ClientID %>').attr('disabled', 'disabled');
                $('#<%= ddlModuleName.ClientID %>').attr('disabled', 'disabled');
                if (Stage == "Change") {
                    $('#<%= ddlModuleName.ClientID %>').val('');
                }
                CheckSplitTxn();
            }
            else if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "3") {
                $('#<%= txtNoOfLine.ClientID %>').removeAttr('disabled');
                $('#<%= ddlTxnSplitBy.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtTxnSeperator.ClientID %>').attr('disabled', 'disabled');
                $('#<%= ddlModuleName.ClientID %>').attr('disabled', 'disabled');
                if (Stage == "Change") {
                    $('#<%= txtTxnSeperator.ClientID %>').val('');
                    $('#<%= txtNoOfLine.ClientID %>').val('');
                    $('#<%= ddlModuleName.ClientID %>').val('');
                }
            }
            else if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "4") {
                $('#<%= txtNoOfLine.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtNoOfLine.ClientID %>').val('1');
                $('#<%= ddlTxnSplitBy.ClientID %>').attr('disabled', 'disabled');
                $('#<%= txtTxnSeperator.ClientID %>').attr('disabled', 'disabled');
                $('#<%= ddlModuleName.ClientID %>').attr('disabled', 'disabled');
                if (Stage == "Change") {
                    $('#<%= txtTxnSeperator.ClientID %>').val('');
                    $('#<%= ddlModuleName.ClientID %>').val('');
                }
            }
            else if ($('#<%= ddlTxnMode.ClientID %>').find('option:selected').val() == "5") {
                $('#<%= txtNoOfLine.ClientID %>').val('1');
                $('#<%= ddlModuleName.ClientID %>').removeAttr('disabled');
            }

        }
        function FillFileStruct(Key, RecType, RecMode, TxnMode, RecLen, FieldSep, UploadSep, NoOfLine, TxnSplitBy, TxnSep, TxnIdentifier, TxnStIdentifier, TxnEndIdentifier, TxnBreakers, EncryptMode, moduleid) {

            $('#<%=hfUpdateFlagFileStruct.ClientID %>').val(Key);
            $('#<%=ddlEncrypt.ClientID %>').val(EncryptMode);
            $("#<%=ddlRecordType.ClientID %> option:selected").text(RecType);
            $('#<%= ddlRecordType.ClientID %>').attr('disabled', 'disabled');
            if (RecType == "DETAIL")
                $('#<%=ddlTxnMode.ClientID %>').removeAttr('disabled');

            else
                $('#<%=ddlTxnMode.ClientID %>').attr('disabled', 'disabled');

            $("#<%=rbtnRecordMode.ClientID %>").find("input[value='" + RecMode + "']").attr("checked", true);
            if (TxnMode != "")
                $("#<%=ddlTxnMode.ClientID %> option:contains('" + TxnMode + "')").attr('selected', 'selected');
            else
                $('#<%=ddlTxnMode.ClientID %>').get(0).selectedIndex = 0;
            if (moduleid != "") {
                //$("#<%=ddlModuleName.ClientID %> option:contains('" + moduleid + "')").attr('selected', 'selected');
                $('#<%=ddlModuleName.ClientID %>').val(moduleid);
            }
            else {
                $('#<%=ddlModuleName.ClientID %>').get(0).selectedIndex = 0;
            }

//            if (deviceType != "") {
//                $('#<%=ddlDeviceType.ClientID %>').val(deviceType);
//            }
//            else {
//                $('#<%=ddlDeviceType.ClientID %>').get(0).selectedIndex = 0;
//            }

//            if (fullRollback != "") {
//                $('#<%=rblFullback.ClientID%>').val(fullRollback);
//            }
//            else {
//                $('#<%=rblFullback.ClientID%>').find("input[value='N']").attr("checked", true);
//            }

//            if (partialRollback != "") {
//                $('#<%=rblPartialRollback.ClientID%>').val(partialRollback);
//            }
//            else {
//                $('<%=rblPartialRollback.ClientID%>').find("input[value='N']").attr("checked",true);
//            }

            $('#<%=txtRecordLength.ClientID %>').val(RecLen);
            $('#<%=txtFieldSeperator.ClientID %>').val(FieldSep);
            $('#<%=txtUploadSeperator.ClientID %>').val(UploadSep);
            $('#<%=txtNoOfLine.ClientID %>').val(NoOfLine);
            $("#<%=ddlTxnSplitBy.ClientID %> option:contains('" + TxnSplitBy + "')").attr('selected', 'selected');
            $('#<%=txtTxnSeperator.ClientID %>').val(TxnSep);
            $("#<%=rbtnTxnIdentifier.ClientID %>").find("input[value='" + TxnIdentifier + "']").attr("checked", true);
            $('#<%=txtStartingIdentifier.ClientID %>').val(TxnStIdentifier);
            $('#<%=txtEndingIdentifier.ClientID %>').val(TxnEndIdentifier);
            $('#<%=txtTxnBreakers.ClientID %>').val(TxnBreakers);
            $('#<%=btnFileStructSave.ClientID %>').val('Update');
            CheckRecordType();
            CheckKeywordEdit();
            ChangeTxnMode("Edit");

            return false;
        }
        function CheckKeywordEdit() {
            $('#<%= txtStartingIdentifier.ClientID %>').removeAttr('disabled');
            $('#<%= txtEndingIdentifier.ClientID %>').removeAttr('disabled');
            $('#<%= txtTxnBreakers.ClientID %>').removeAttr('disabled');
        }
        function ValidateFileId() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlFileId.ClientID %>").val() == "0" && $("#<%= txtFileDesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter FileId Description.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(1);
                return false;
            }
        }
        function ClearFileStruct() {
            $('#<%=ddlRecordType.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=ddlTxnMode.ClientID %>').get(0).selectedIndex = 0;
            $("#<%=rbtnTxnIdentifier.ClientID %>").find("input[value='N']").attr("checked", true);
            $("#<%=rbtnRecordMode.ClientID %>").find("input[value='F']").attr("checked", true);
            $("#<%=ddlTxnSplitBy.ClientID %>").get(0).selectedIndex = 0;
            $("#<%=ddlModuleName.ClientID %>").get(0).selectedIndex = 0;
            $('#<%=txtNoOfLine.ClientID %>').val('');
            $('#<%=txtRecordLength.ClientID %>').val('');
            $('#<%=txtUploadSeperator.ClientID %>').val('');
            $('#<%=txtFieldSeperator.ClientID %>').val('');
            $('#<%=txtTxnSeperator.ClientID %>').val('');
            $('#<%=txtStartingIdentifier.ClientID %>').val('');
            $('#<%=txtEndingIdentifier.ClientID %>').val('');
            $('#<%=txtTxnBreakers.ClientID %>').val('');
            $('#<%=hfUpdateFlagFileStruct.ClientID %>').val('');
            $('#<%= ddlRecordType.ClientID %>').removeAttr('disabled');
            $('#<%=ddlTxnMode.ClientID %>').attr('disabled', 'disabled');
            $('#<%=ddlModuleName.ClientID %>').attr('disabled', 'disabled');
            $('#<%=txtNoOfLine.ClientID %>').attr('disabled', 'disabled');
            $("#<%=ddlRecordType.ClientID %> option:selected").text('--Select--');
            $('#<%=btnFileStructSave.ClientID %>').val('Save');
            CheckRecordType();
            ChangeTxnMode();
            CheckKeyword();
            ChangeRecordType();
        }
        function ClearFileField(from) {
            if (from == 'Client')
                $('#<%=ddlRecordTypeFileField.ClientID %>').get(0).selectedIndex = 0;
            else { }
            $('#<%=txtFieldName.ClientID %>').val('');
            $("#<%=ddlFieldFrom.ClientID %> option:contains('FileContent')").attr('selected', 'selected');
            $('#<%=txtFieldOrder.ClientID %>').val('');
            $('#<%=ddlFieldType.ClientID %>').get(0).selectedIndex = 0;
            $("#<%=ddlFieldLengthBy.ClientID %>").get(0).selectedIndex = 0;
            $('#<%=txtFieldLength.ClientID %>').val('');
            $('#<%=ddlDateFormat.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=ddlFieldManip.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=txtKeyword.ClientID %>').val('');
            $('#<%=ddlKeywordPosition.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=ddlLineNo.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=btnFileFieldSave.ClientID %>').val('Save');
            $('#<%=hfUpdateFlagFileField.ClientID %>').val('');
            $('#<%=ddlDateFormat.ClientID %>').attr('disabled', 'disabled');
            $('#<%=ddlStartPosBy.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=ddlFieldAvailability.ClientID %>').get(0).selectedIndex = 0;
            $('#<%=txtStartPos.ClientID %>').val('');
            $('#<%=ddlRecordTypeFileField.ClientID %>').focus();

        }
        function FillFileField(Key, RecType, FldOrder, FldName, FldFrm, FldType, FldStartPosBy, FldStartPos, FldLenBy, FldLen, LineNo, Keyword, KeywordPos, FldManip, DateFmt, FldAvailability, DBChkFlag, DeleteFlag) {
            $('#<%=hfUpdateFlagFileField.ClientID %>').val(Key);
            $('#<%=hfDeleteFlagFileField.ClientID %>').val(DeleteFlag);
            $("#<%=ddlRecordTypeFileField.ClientID %> option:contains('" + RecType + "')").attr('selected', 'selected');
            $('#<%=txtFieldOrder.ClientID %>').val(FldOrder);
            $('#<%=txtFieldName.ClientID %>').val(FldName);
            $('#<%=ddlDataTypeChkFlag.ClientID %>').val(DBChkFlag);
            $("#<%=ddlFieldFrom.ClientID %> option:contains('" + FldFrm + "')").attr('selected', 'selected');
            // alert(FldType);
            //$("#<%=ddlFieldType.ClientID %> option:contains('" + FldType + "')").attr('selected', 'selected');
            //$('#<%=ddlFieldType.ClientID %> option').filter(function () { return ($(this).text() == FldType); }).attr('selected', 'selected');
            $('#<%=ddlFieldType.ClientID %>').val(FldType);
            //$("#<%=ddlFieldFrom.ClientID %> option:contains('" + FldType + "')").attr('selected', 'selected');
            $("#<%=ddlStartPosBy.ClientID %> option:contains('" + FldStartPosBy + "')").attr('selected', 'selected');
            $('#<%=txtStartPos.ClientID %>').val(FldStartPos);
            $("#<%=ddlFieldLengthBy.ClientID %> option:contains('" + FldLenBy + "')").attr('selected', 'selected');
            $('#<%=txtFieldLength.ClientID %>').val(FldLen);
            $("#<%=ddlLineNo.ClientID %> option:contains('" + LineNo + "')").attr('selected', 'selected');

            if (KeywordPos == "") {

                $("#<%=ddlKeywordPosition.ClientID %> option:contains('" + 0 + "')").prop('selected', 'selected');
            }
            else {
                $("#<%=ddlKeywordPosition.ClientID %> option:contains('" + 0 + "')").prop('selected', 'selected');
            }

       //     $("#<%=ddlKeywordPosition.ClientID %> option:contains('" + KeywordPos + "')").attr('selected', 'selected');
            $("#<%=ddlFieldManip.ClientID %> option:contains('" + FldManip + "')").attr('selected', 'selected');
            $("#<%=ddlDateFormat.ClientID %> option:contains('" + DateFmt + "')").attr('selected', 'selected');
            $("#<%=ddlFieldAvailability.ClientID %> option:contains('" + FldAvailability + "')").attr('selected', 'selected');
            $('#<%=btnFileFieldSave.ClientID %>').val('Update');
            if ($("#<%= ddlFieldType.ClientID %>").val() == "D")
                $('#<%= ddlDateFormat.ClientID %>').removeAttr('disabled');
            return false;
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr align="center">
                        <td align="center">
                            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table style="height: 100%; width: 95%;">
                    <tr>
                        <td>
                            <%-- <div id="Div1" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 1000px; height: 40px;" align="center">--%>
                            <%--  <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 340px;
                                width: 600px; height: 40px;" align="center">
                                <table align="center">
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblMsg" Visible="false" runat="server" Text="test" CssClass="lbl" 
                                                Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>--%>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" CssClass="fancy fancy-blue" runat="server">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelFileId" runat="server">
                                        <HeaderTemplate>
                                            FileId Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlFileId" Height="540px" runat="server">
                                                <center>
                                                    <br />
                                                    <br />
                                                    <br />
                                                    <br />
                                                    <table border="0" cellpadding="0" style="height: 60%; width: 30%;" cellspacing="0"
                                                        bgcolor="#FFFFFF">
                                                        <tr>
                                                            <td>
                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                            </td>
                                                            <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                <div class="subTitle">
                                                                    FileId Details</div>
                                                            </td>
                                                            <td>
                                                                <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                            </td>
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td style="width: 10%;">
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl">
                                                                            Source Type
                                                                        </td>
                                                                        <td>
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlSourceType" runat="server" CssClass="ddl" Width="150px"
                                                                                Enabled="False" TabIndex="1">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 10%;">
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl">
                                                                            File Id
                                                                        </td>
                                                                        <td>
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlFileId" runat="server" AutoPostBack="True" CssClass="ddl"
                                                                                Width="150px" OnSelectedIndexChanged="ddlFileId_SelectedIndexChanged" TabIndex="2">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 10%;">
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl">
                                                                            Description
                                                                        </td>
                                                                        <td>
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtFileDesc" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                MaxLength="300" runat="server" CssClass="txt" Width="146px" Height="50px" TextMode="MultiLine"
                                                                                TabIndex="3"></asp:TextBox>
                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                * </font>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 10%;">
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl">
                                                                            Status
                                                                        </td>
                                                                        <td>
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:RadioButtonList ID="rbtnStatus" runat="server" RepeatDirection="Horizontal"
                                                                                CssClass="rbl" TabIndex="4">
                                                                                <asp:ListItem Text="Enable" Selected="True" Value="E"></asp:ListItem>
                                                                                <asp:ListItem Text="Disable" Value="D"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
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
                                                            <td colspan="3" align="center">
                                                                <asp:Button ID="btnFileIdNext" runat="server" Text="Next" CssClass="bluebtn" BackColor="Transparent"
                                                                    BorderColor="Transparent" BorderStyle="None" TabIndex="5"></asp:Button>
                                                                <asp:Button ID="btnFileIdClear" OnClick="btnFileIdClear_Click" runat="server" Text="Clear"
                                                                    CssClass="redbtn" BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"
                                                                    TabIndex="6"></asp:Button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </center>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelFileStructure" runat="server">
                                        <HeaderTemplate>
                                            File Structure Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlFileStructure" Height="540px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;">
                                                    <tr>
                                                        <td style="width: 2%; height: 40%;">
                                                        </td>
                                                        <td style="width: 96%; height: 40%;" valign="top">
                                                            <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                                bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                        <div class="subTitle">
                                                                            File Structure Details</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="left" valign="top">
                                                                        <table style="height: 100%; width: 100%;">
                                                                            <tr>
                                                                                <td style="width: 2%;">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Record Type
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlRecordType" TabIndex="1" OnSelectedIndexChanged="ddlRecordType_SelectedIndexChanged"
                                                                                        runat="server" CssClass="ddl" Width="130px">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Transaction Mode
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlTxnMode" Enabled="false" TabIndex="2" runat="server" CssClass="ddl"
                                                                                        Width="150px">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Txn Identifier
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:RadioButtonList ID="rbtnTxnIdentifier" TabIndex="3" RepeatDirection="Horizontal"
                                                                                        runat="server" CssClass="ddl" Width="90px">
                                                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Record Mode
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:RadioButtonList ID="rbtnRecordMode" TabIndex="4" RepeatDirection="Horizontal"
                                                                                        runat="server" CssClass="ddl" Width="130px">
                                                                                        <asp:ListItem Text="Fixed" Value="F" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="Variance" Value="V"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Txn SplitedBy
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlTxnSplitBy" TabIndex="5" Enabled="false" runat="server"
                                                                                        CssClass="ddl" Width="150px">
                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                        <asp:ListItem Text="Position" Value="P"></asp:ListItem>
                                                                                        <asp:ListItem Text="Charater" Value="C"></asp:ListItem>
                                                                                        <asp:ListItem Text="Word" Value="W"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    No of Line
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtNoOfLine" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        onkeypress="return isNumeric(this,event);" TabIndex="6" MaxLength="2" Enabled="false"
                                                                                        runat="server" CssClass="txt" Width="89px"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Record Length
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:TextBox ID="txtRecordLength" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        runat="server" onkeypress="return isNumeric(this,event);" TabIndex="7" MaxLength="5"
                                                                                        CssClass="txt" Width="127px"></asp:TextBox>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Txn Seperator
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtTxnSeperator" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Enabled="false" runat="server" TabIndex="11" MaxLength="10" CssClass="txt" Width="148px"></asp:TextBox>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Upload Seperator
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtUploadSeperator" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        runat="server" TabIndex="9" MaxLength="1" CssClass="txt" Width="89px"></asp:TextBox>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Seperator
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:TextBox ID="txtFieldSeperator" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Enabled="false" TabIndex="10" MaxLength="1" runat="server" CssClass="txt" Width="128px"></asp:TextBox>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    File Encryption Mode
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlEncrypt" Enabled="false" TabIndex="11" AutoPostBack="true"
                                                                                        OnSelectedIndexChanged="ddlEncrypt_SelectedIndexChanged" runat="server" CssClass="ddl"
                                                                                        Width="150px">
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Module Name
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlModuleName" TabIndex="4" CssClass="ddl" runat="server" Enabled="false"
                                                                                        Width="89px">
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <tr style="display:none;">
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Device Type
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                     <asp:DropDownList ID="ddlDeviceType" Enabled="true" TabIndex="11" AutoPostBack="true"
                                                                                        OnSelectedIndexChanged="ddlEncrypt_SelectedIndexChanged" runat="server" CssClass="ddl"
                                                                                        Width="130px">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td> 
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Full Rollback
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:RadioButtonList ID="rblFullback" TabIndex="3" RepeatDirection="Horizontal"
                                                                                        runat="server" CssClass="ddl" Width="90px" style="display:inline-block">
                                                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                     <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Partial Rollback
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td >
                                                                                    <asp:RadioButtonList ID="rblPartialRollback" TabIndex="3" RepeatDirection="Horizontal"
                                                                                        runat="server" CssClass="ddl" Width="90px" style="display:inline-block">
                                                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                     <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="12" align="center">
                                                                                        <table border="0" cellpadding="0" style="height: 100%; width: 95%;" cellspacing="0"
                                                                                            bgcolor="#FFFFFF">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                </td>
                                                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                                                    <div class="subTitle">
                                                                                                        Transaction Identifier</div>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                                                </td>
                                                                                                <td align="center" valign="top">
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Transaction Breakers
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnBreakers" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Style="text-transform: uppercase;" TabIndex="12" Enabled="false" MaxLength="1000"
                                                                                                                    runat="server" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple identifier)</span>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Wild-Cards
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnBreakersWild" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Style="text-transform: uppercase;" TabIndex="13" Enabled="false" MaxLength="1000"
                                                                                                                    runat="server" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple WildCards)</span>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Starting Identifiers
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtStartingIdentifier" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Style="text-transform: uppercase;" TabIndex="14" Enabled="false" MaxLength="1000"
                                                                                                                    runat="server" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple identifier)</span>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Wild-Cards
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnStartWild" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Style="text-transform: uppercase;" TabIndex="15" Enabled="false" MaxLength="1000"
                                                                                                                    runat="server" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple WildCards)</span>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Ending Identifiers
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtEndingIdentifier" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    runat="server" Style="text-transform: uppercase;" TabIndex="16" Enabled="false"
                                                                                                                    MaxLength="1000" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple identifier)</span>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                &nbsp;
                                                                                                            </td>
                                                                                                            <td class="lbl">
                                                                                                                Wild-Cards
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                :
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnEndWild" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Style="text-transform: uppercase;" TabIndex="17" Enabled="false" MaxLength="1000"
                                                                                                                    runat="server" CssClass="txt" Width="240px"></asp:TextBox><br />
                                                                                                                <span style="color: green; font-size: xx-small;">(Use | to specify multiple WildCards)</span>
                                                                                                            </td>
                                                                                                        </tr>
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
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <asp:Panel ID="PanelFilestructurereason" runat="server">
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td id="tdReasonCode" class="lbl" runat="server">
                                                                                        Reason Code
                                                                                    </td>
                                                                                    <td id="tdReasonCodeColon" runat="server">
                                                                                        :
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlReasonCode" Enabled="false" TabIndex="11" AutoPostBack="true"
                                                                                            OnSelectedIndexChanged="ddlReasonCode_SelectedIndexChanged" runat="server" CssClass="ddl"
                                                                                            Width="150px">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td id="tdRemarks" class="lbl" runat="server">
                                                                                        Remarks
                                                                                    </td>
                                                                                    <td id="tdRemarksColon" runat="server">
                                                                                        :
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRemark" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            Enabled="false" TabIndex="12" runat="server" CssClass="txt" Width="89px"></asp:TextBox>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </tr>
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
                                                                    <td colspan="3" align="center">
                                                                        <asp:Button ID="btnFileStructPrev" runat="Server" Text="Previous" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                                        <asp:Button ID="btnFileStructSave" OnClick="btnFileStructSave_Click" TabIndex="18"
                                                                            runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent" BorderColor="Transparent"
                                                                            BorderStyle="None"></asp:Button>
                                                                        <asp:Button ID="btnFileStructClear" TabIndex="19" runat="Server" Text="Clear" CssClass="redbtn"
                                                                            BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                                        <asp:Button ID="btnFileStructureAuthorize" OnClick="btnFileStructAuthorize_Click"
                                                                            TabIndex="20" runat="Server" Text="Authorize" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                                        <asp:Button ID="btnFileStructureReject" Visible="false" OnClick="btnFileStructReject_Click"
                                                                            TabIndex="21" runat="Server" Text="De-Authorize" CssClass="redbtnbig" BackColor="Transparent"
                                                                            BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                                        <asp:Button ID="btnFileStructNext" runat="Server" Text="Next" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td style="width: 2%; height: 40%;">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 2%; height: 50%;">
                                                        </td>
                                                        <td style="width: 96%; height: 50%;" valign="top">
                                                            <div style="overflow: auto; border: solid 1px #2F90AF; height: 200px;" runat="server"
                                                                id="divFileStructGrid">
                                                                <asp:GridView ID="gvFileStructure" DataKeyNames="UNIQUE_ID" runat="server" EmptyDataRowStyle-ForeColor="White"
                                                                    EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-HorizontalAlign="Center"
                                                                    EmptyDataRowStyle-BackColor="#2F90AF" OnRowDataBound="gvFileStructure_RowDataBound"
                                                                    OnRowDeleting="gvFileStructure_RowDeleting" EmptyDataText="No Records Found"
                                                                    CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false">
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Edit">
                                                                            <ItemTemplate>
                                                                                <asp:ImageButton ID="btnEdit" runat="server" ToolTip="Click To Edit" AlternateText="Edit"
                                                                                    ImageUrl="~/Images/Edit.gif" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Delete">
                                                                            <ItemTemplate>
                                                                                <asp:ImageButton ID="btnDelete" runat="server" ToolTip="Click To Delete" AlternateText="Delete"
                                                                                    ImageUrl="~/Images/Delete.gif" CommandName="Delete" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:BoundField DataField="UNIQUE_ID" HeaderText="UniqueId"></asp:BoundField>
                                                                        <asp:BoundField DataField="RECORD_TYPE" HeaderText="Record Type"></asp:BoundField>
                                                                        <asp:BoundField DataField="RECORD_MODE" HeaderText="Record Mode"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_MODE" HeaderText="Transaction Mode"></asp:BoundField>
                                                                        <asp:BoundField DataField="RECORD_LENGTH" HeaderText="Record Length"></asp:BoundField>
                                                                        <asp:BoundField DataField="FIELD_SEPERATOR_CHAR" HeaderText="Field Seperator Character">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="UPLOAD_SEPERATOR_CHAR" HeaderText="Upload Seperator Character">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="NO_OF_LINE" HeaderText="No of Line"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_SPLIT_BY" HeaderText="Transaction Splited By"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_SEPERATOR" HeaderText="Transaction Seperator"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_IDENTIFIER" HeaderText="Transaction Identifier"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_START_IDENTIFIER" HeaderText="Transaction Starting Identifier">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_END_IDENTIFIER" HeaderText="Transaction Ending Identifier">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_BREAKERS" HeaderText="Transaction Breakers"></asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" HeaderText="STATUS"></asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" HeaderText="MAKER ID"></asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" HeaderText="CREATED DATE"></asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" HeaderText="CHECKER ID"></asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" HeaderText="AUTHORIZE DATE"></asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" HeaderText="REASON CODE"></asp:BoundField>
                                                                        <asp:BoundField DataField="REMARK" HeaderText="REMARK"></asp:BoundField>
                                                                        <asp:BoundField DataField="ENCRYPT_MODE" HeaderText="ENCRYPT MODE"></asp:BoundField>
                                                                        <asp:BoundField DataField="MODULE_ID" HeaderText="MODULE NAME"></asp:BoundField>
                                                                      <%--  <asp:BoundField DataField="DEVICE_TYPE" HeaderText="DEVICE TYPE"></asp:BoundField>
                                                                        <asp:BoundField DataField="FULL_ROLLBACK" HeaderText="FULL ROLLBACK"></asp:BoundField>
                                                                        <asp:BoundField DataField="PARTIAL_ROLLBACK" HeaderText="PARTIAL ROLLBACK"></asp:BoundField>--%>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                        <td style="width: 2%; height: 50%;">
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelFileField" runat="server">
                                        <HeaderTemplate>
                                            File Field Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlFileField" Height="540px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;">
                                                    <tr>
                                                        <td style="width: 5%; height: 40%;">
                                                        </td>
                                                        <td style="width: 90%; height: 40%;" valign="top" align="center">
                                                            <table border="0" cellpadding="0" style="height: 100%; width: 88%;" cellspacing="0"
                                                                bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                        <div class="subTitle">
                                                                            File Field Details</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="top">
                                                                        <table cellpadding="3" cellspacing="2" border="0" width="100%" align="center">
                                                                            <tr>
                                                                                <td style="width: 2%;">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Record Type
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlRecordTypeFileField" OnSelectedIndexChanged="ddlRecordTypeFileField_SelectedIndexChanged"
                                                                                        AutoPostBack="true" TabIndex="1" runat="server" CssClass="ddl" Width="100px">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Line No
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlLineNo" TabIndex="2" runat="server" CssClass="ddl" Width="95px">
                                                                                        <asp:ListItem Text="--Select--" Value="--Select--"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Availability
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlFieldAvailability" TabIndex="3" runat="server" CssClass="ddl"
                                                                                        Width="90px">
                                                                                        <asp:ListItem Text="Mandatory" Value="M"></asp:ListItem>
                                                                                        <asp:ListItem Text="Optional" Value="O"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Name
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:TextBox ID="txtFieldName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Style="text-transform: uppercase;" TabIndex="4" MaxLength="30" runat="server"
                                                                                        CssClass="txt" Width="98px"></asp:TextBox>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Start Position By
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlStartPosBy" TabIndex="5" Width="94px" runat="server" CssClass="ddl">
                                                                                        <asp:ListItem Text="Position" Value="P" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="Char" Value="C"></asp:ListItem>
                                                                                        <asp:ListItem Text="Word" Value="W"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Keyword
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtKeyword" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Style="text-transform: uppercase;" CssClass="txt" TabIndex="6" runat="server"
                                                                                        Width="90px" MaxLength="300"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field From
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:DropDownList ID="ddlFieldFrom" Width="100px" TabIndex="7" runat="server" CssClass="ddl">
                                                                                        <asp:ListItem Text="FileContent" Value="FC" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="FileName" Value="FN"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Start Position
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtStartPos" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Style="text-transform: uppercase;" TabIndex="8" MaxLength="10" runat="server"
                                                                                        CssClass="txt" Width="94px"></asp:TextBox>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Keyword Position
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlKeywordPosition" TabIndex="9" Width="90px" runat="server"
                                                                                        CssClass="ddl">
                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                        <asp:ListItem Text="Same Line" Value="SL"></asp:ListItem>
                                                                                        <asp:ListItem Text="After Line" Value="AL"></asp:ListItem>
                                                                                        <asp:ListItem Text="Before Line" Value="BL"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Order
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:TextBox ID="txtFieldOrder" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Style="text-transform: uppercase;" TabIndex="10" MaxLength="3" onkeypress="return isNumeric(this,event);"
                                                                                        runat="server" CssClass="txt" Width="98px"></asp:TextBox>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Length By
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlFieldLengthBy" Width="95px" TabIndex="11" runat="server"
                                                                                        CssClass="ddl">
                                                                                        <asp:ListItem Text="Position" Value="P" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="Char" Value="C"></asp:ListItem>
                                                                                        <asp:ListItem Text="Word" Value="W"></asp:ListItem>
                                                                                        <asp:ListItem Text="End of Line" Value="EOL"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Date Format
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlDateFormat" TabIndex="12" Enabled="false" runat="server"
                                                                                        CssClass="ddl" Width="90px">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Type
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlFieldType" TabIndex="13" runat="server" CssClass="ddl" Width="100px">
                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                        <asp:ListItem Text="AlphaNumeric" Value="A"></asp:ListItem>
                                                                                        <asp:ListItem Text="Numeric" Value="N"></asp:ListItem>
                                                                                        <asp:ListItem Text="Date" Value="D"></asp:ListItem>
                                                                                        <asp:ListItem Text="SpecialCharacter" Value="S"></asp:ListItem>
                                                                                        <asp:ListItem Text="AlphaNumeric-SplChar" Value="M"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Length
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtFieldLength" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        Style="text-transform: uppercase;" TabIndex="14" MaxLength="10" runat="server"
                                                                                        CssClass="txt" Width="94px"></asp:TextBox>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td class="lbl">
                                                                                    Field Manipulation
                                                                                </td>
                                                                                <td>
                                                                                    :
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:DropDownList ID="ddlFieldManip" TabIndex="15" runat="server" CssClass="ddl"
                                                                                        Width="90px">
                                                                                        <asp:ListItem Text="None" Value="0"></asp:ListItem>
                                                                                        <asp:ListItem Text="Sum" Value="Sum"></asp:ListItem>
                                                                                        <asp:ListItem Text="Count" Value="Count"></asp:ListItem>
                                                                                        <asp:ListItem Text="Avg" Value="Avg"></asp:ListItem>
                                                                                        <asp:ListItem Text="Min" Value="Min"></asp:ListItem>
                                                                                        <asp:ListItem Text="Max" Value="Max"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                            </tr>
                                                                            <td>
                                                                                &nbsp;
                                                                            </td>
                                                                            <td class="lbl">
                                                                                DB Check Flag
                                                                            </td>
                                                                            <td>
                                                                                :
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:DropDownList ID="ddlDataTypeChkFlag" TabIndex="15" runat="server" CssClass="ddl"
                                                                                    Width="100px">
                                                                                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                </tr>
                                                            </table>
                                                            <asp:Panel ID="Panelreason" runat="server">
                                                                <table border="0" cellpadding="0" style="height: 100%; width: 88%;" cellspacing="0"
                                                                    bgcolor="#FFFFFF">
                                                                    <tr>
                                                                        <td>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl" id="reason" runat="server">
                                                                            Reason Code
                                                                        </td>
                                                                        <td id="reasoncolon" runat="server">
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" Width="100px"
                                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" CssClass="ddl"
                                                                                ToolTip="Reason">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            &nbsp;
                                                                        </td>
                                                                        <td class="lbl" id="Remark" runat="server">
                                                                            Remarks
                                                                        </td>
                                                                        <td id="RemarkColon" runat="server">
                                                                            :
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" Width="94px"
                                                                                onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            &nbsp;
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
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
                                                        <td colspan="3" align="center">
                                                            <asp:Button ID="btnFileFieldPrev" runat="Server" Text="Previous" CssClass="bluebtn"
                                                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None" TabIndex="18">
                                                            </asp:Button>
                                                            <asp:Button ID="btnFileFieldSave" TabIndex="16" OnClick="btnFileFieldSave_Click"
                                                                runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent" BorderColor="Transparent"
                                                                BorderStyle="None"></asp:Button>
                                                            <asp:Button ID="btnFileFieldClear" TabIndex="17" runat="Server" Text="Clear" CssClass="redbtn"
                                                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                            <asp:Button ID="btnFileFieldDeleteAll" runat="Server" Text="Delete All" CssClass="redbtnbig"
                                                                BackColor="Transparent" OnClick="btnFileFieldDeleteAll_Click" BorderColor="Transparent"
                                                                BorderStyle="None" TabIndex="19"></asp:Button>
                                                            <asp:Button ID="btnFileFieldUpdateAll" runat="Server" Text="Save All" CssClass="bluebtn"
                                                                BackColor="Transparent" OnClick="btnFileFieldUpdateAll_Click" BorderColor="Transparent"
                                                                BorderStyle="None" TabIndex="20"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </table>
                                                </td>
                                                <td style="width: 5%; height: 40%;">
                                                </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 5%; height: 55%;">
                                                    </td>
                                                    <td style="width: 90%; height: 55%;" align="center" valign="top">
                                                        <div style="overflow: auto; border: solid 1px #2F90AF; height: 300px; position: relative;"
                                                            id="divFileFieldGrid" runat="server">
                                                            <asp:GridView ID="gvFileField" DataKeyNames="UNIQUE_ID" runat="server" EmptyDataRowStyle-ForeColor="White"
                                                                EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-HorizontalAlign="Center"
                                                                EmptyDataRowStyle-BackColor="#2F90AF" EmptyDataText="No Records Found" CssClass="mGrid"
                                                                GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false" OnRowDataBound="gvFileField_RowDataBound"
                                                                OnRowDeleting="gvFileField_RowDeleting">
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Edit">
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnEdit" runat="server" ToolTip="Click To Edit" AlternateText="Edit"
                                                                                ImageUrl="~/Images/Edit.gif" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Delete">
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnDelete" runat="server" ToolTip="Click To Delete" AlternateText="Delete"
                                                                                ImageUrl="~/Images/Delete.gif" CommandName="Delete" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="UNIQUE_ID" HeaderText="UniqueId"></asp:BoundField>
                                                                    <asp:BoundField DataField="RECORD_TYPE" HeaderText="Record Type"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_ORDER" HeaderText="Field Order"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_NAME" HeaderText="Field Name"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_FROM" HeaderText="Field Value From"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_TYPE" HeaderText="Field Type"></asp:BoundField>
                                                                    <asp:BoundField DataField="START_POSITION_BY" HeaderText="Start Position By"></asp:BoundField>
                                                                    <asp:BoundField DataField="START_POSITION" HeaderText="Start Position"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_LENGTH_BY" HeaderText="Field Length By"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_LENGTH" HeaderText="Field Length"></asp:BoundField>
                                                                    <asp:BoundField DataField="LINE_NO" HeaderText="Line No"></asp:BoundField>
                                                                    <asp:BoundField DataField="KEYWORD" HeaderText="Keyword"></asp:BoundField>
                                                                    <asp:BoundField DataField="KEYWORD_POSITION" HeaderText="Keyword Position"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_MANIPULATION" HeaderText="Field Manipulation"></asp:BoundField>
                                                                    <asp:BoundField DataField="DATE_FORMAT" HeaderText="Date Format"></asp:BoundField>
                                                                    <asp:BoundField DataField="FIELD_AVAILABILITY" HeaderText="Field Availability"></asp:BoundField>
                                                                    <asp:BoundField DataField="STATUS" HeaderText="STATUS"></asp:BoundField>
                                                                    <asp:BoundField DataField="MAKER_ID" HeaderText="MAKER ID"></asp:BoundField>
                                                                    <asp:BoundField DataField="CREATED_DATE" HeaderText="CREATED DATE"></asp:BoundField>
                                                                    <asp:BoundField DataField="CHECKER_ID" HeaderText="CHECKER ID"></asp:BoundField>
                                                                    <asp:BoundField DataField="AUTHORIZE_DATE" HeaderText="AUTHORIZE DATE"></asp:BoundField>
                                                                    <asp:BoundField DataField="REASON_CODE" HeaderText="REASON CODE"></asp:BoundField>
                                                                    <asp:BoundField DataField="REMARK" HeaderText="REMARK"></asp:BoundField>
                                                                    <asp:BoundField DataField="DBDATATYPE_CHK_FLAG" HeaderText="DB CHECK FLAG"></asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_STATUS" HeaderText="DELETE STATUS"></asp:BoundField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                    <td style="width: 5%; height: 55%;">
                                                    </td>
                                                </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                            </div>
                        </td>
                    </tr>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateFlagFileStruct" runat="server" />
    <asp:HiddenField ID="hfUpdateFlagFileField" runat="server" />
    <asp:HiddenField ID="hfDeleteFlagFileField" runat="server" />
    <asp:HiddenField ID="hfDeleteFlagFileStruct" runat="server" />
</asp:Content>
