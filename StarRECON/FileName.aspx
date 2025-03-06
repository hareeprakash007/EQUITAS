<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="FileName.aspx.cs" EnableEventValidation="false" Inherits="StarRecon.FileName" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%=divgvFileNameConfig.ClientID %>").css("width", $(window).width() * 90 / 100 + "px");
            $("#<%=gvFileNameConfig.ClientID %>").css("width", $(window).width() * 90 / 100 + "px");
            var session = '<%=Session["Mode"] %>';
            if (session == 'C') {
                DisableCommonCtls();
                $('#<%=btnSave.ClientID %>').val("Authorize");
            }
            $('#<%=lblStartposition.ClientID %>').hide();
            $('#<%=lblEndingLetter.ClientID %>').hide();
            $('#<%=txtStartposition.ClientID %>').hide();
            $('#<%=txtEndingLetter.ClientID %>').hide();
        }
        $(document).ready(function () {
            $("#<%=ddlEntityID.ClientID %>").get(0).selectedIndex = 0;
            ClearFields();
            DisableCommonCtls();
        });

        function ChangeTableState(control) {
            var el = document.getElementById(control);
            var all = el.getElementsByTagName('*');

            var inp, i = 0;
            while (inp = all[i++]) {
                inp.disabled = true;
            }
        }
        function changeItemState(control) {
            var controlObject = control;
            controlObject.removeAttribute('disabled')
            RecursiveDisable(controlObject);
            return false;
        }

        function ddlFldPlaceChange() {
            var val = $("#<%=ddlFldPlace.ClientID %>").val();
            $("#<%=hfTblFldPlace.ClientID %>").val(val);
        }

        function EnabledCommonCtls() {
            if ($("#<%=ddlFileID.ClientID %>").get(0).selectedIndex != 0) {
                $('#<%=tblop.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNId.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNStartPos.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNLen.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNExtensension.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtSettleDtStartPos.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtOPFNId.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtOPFNStartPos.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtOPFNExtensension.ClientID %>').removeAttr('disabled', 'disabled');

                ClearFields();
            }
            else {
                ClearFields();
                DisableCommonCtls();
            }
        }

        function DisableCommonCtls() {
            ChangeTableState('<%=tblInput.ClientID %>');
            ChangeTableState('<%=tblSettDt.ClientID %>');
        }

        function BtnSavefn() {
            var Msg = '';
            var Count = 1;

            if ($('#<%=ddlEntityID.ClientID %>').val() == "0") {
                Msg = Msg + Count + '. Select Entity.' + '\n';
                Count++;
            }

            if ($('#<%=ddlModule.ClientID %>').val() == "0") {
                Msg = Msg + Count + '. Select Module.' + '\n';
                Count++;
            }
            var V_CheckEnableCycleFile = $("#ContentPlaceHolder1_CheckEnableCycleFile").prop("checked");
            if (V_CheckEnableCycleFile) {
                if (($("#<%= txtStartposition.ClientID %>").val() == "") || ($("#<%= txtEndingLetter.ClientID %>").val() == "")) {
                    Msg = Msg + Count + '. Please Enter the Cycle StartPosition & Ends with.' + '\n';
                    Count++;
                }
            }

            var V_ChkSaveIP = $("#ContentPlaceHolder1_ChkSaveIP").prop("checked");
            if (V_ChkSaveIP) {

            }
                
                else {
                    if (($("#<%= txtOPFNId.ClientID %>").val() == "") || ($("#<%= txtOPFNStartPos.ClientID %>").val() == "") || ($("#<%= txtOPFNExtensension.ClientID %>").val() == "")) {
                        Msg = Msg + Count + '. Please Enter the Output Filename Details .' + '\n';
                        Count++;
                }
            }
         

            if ($('#<%=rblIPFNContains.ClientID%> input:checked').val() == "FN") {
                if ($('#<%=rblIPChkDB.ClientID%> input:checked').val() == "0") {
                    if ($('#<%=txtIPFNId.ClientID %>').val() == "") {
                        Msg = Msg + Count + '. Enter Input File Identifier.' + '\n';
                        Count++;
                    }
                }
            }

            if ($('#<%=txtIPFNId.ClientID %>').val() != "") {
                if ($('#<%=txtIPFNId.ClientID %>').val().length != $('#<%=txtIPFNLen.ClientID %>').val()) {
                    Msg = Msg + Count + '. Total Length of Input File Identifier not equal with given Length.' + '\n';
                    Count++;
                }
            }

            if ($('#<%=txtIPFNStartPos.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Start Position of Input File Identifier .' + '\n';
                Count++;
            }

            if ($('#<%=txtIPFNLen.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter total length of Input File Identifier .' + '\n';
                Count++;
            }

            if ($('#<%=rblIPFNContains.ClientID%> input:checked').val() == "FC") {

                if ($('#<%=hfTxnMode.ClientID %>').val() == "3") {
                    if ($('#<%=txtIPFNId.ClientID %>').val() == "") {
                        Msg = Msg + Count + '. Enter Input File Identifier.' + '\n';
                        Count++;
                    }
                }
                else {
                    if ($('#<%=txtIPFNFldPlace.ClientID %>').val() != "") {
                        if ($('#<%=txtIPFNFldDelimeter.ClientID %>').val() == "") {
                            Msg = Msg + Count + '. Enter Field Delimeter to find Input file Identifier .' + '\n';
                            Count++;
                        }
                    }
                    if ($('#<%=txtIPFNFldDelimeter.ClientID %>').val() != "") {
                        if ($('#<%=txtIPFNFldPlace.ClientID %>').val() == "") {
                            Msg = Msg + Count + '. Enter Field Place to find Input file Identifier .' + '\n';
                            Count++;
                        }
                    }
                }

                if ($('#<%=ddlIPFNRecDesc.ClientID %>').val() == "0") {
                    Msg = Msg + Count + '. Select Record Description.' + '\n';
                    Count++;
                }

                if ($('#<%=ddlIPFNRecDesc.ClientID %>').val() == "D") {
                    if ($('#<%=txtIPReadLimit.ClientID %>').val() == "") {
                        Msg = Msg + Count + '. Enter Read Limit of File Identifier .' + '\n';
                        Count++;
                    }
                }
            }

            if ($('#<%=txtIPFNExtensension.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Input File Extension .' + '\n';
                Count++;
            }

            if ($('#<%=rblIPChkDB.ClientID%> input:checked').val() == "1") {
                if ($("#<%=ddlIPTblNm.ClientID %>").get(0).selectedIndex == 0) {
                    Msg = Msg + Count + '. Select Table to check.' + '\n';
                    Count++;
                }
                if ($("#<%=ddlIPTblNm.ClientID %>").get(0).selectedIndex != 0) {
                    if ($("#<%=ddlFldPlace.ClientID %>").get(0).selectedIndex == 0) {
                        Msg = Msg + Count + '. Select Field to check from selected table.' + '\n';
                        Count++;
                    }
                }
            }

            if ($('#<%=ddlSettleDateIPFormat.ClientID %>').val() == "0") {
                Msg = Msg + Count + '. Select Settlement Date Input Format.' + '\n';
                Count++;
            }

            if ($('#<%=ddlSettleDateOPFormat.ClientID %>').val() == "0") {
                Msg = Msg + Count + '. Select Settlement Date Output Format.' + '\n';
                Count++;
            }

            if ($('#<%=txtSettleDtStartPos.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Enter Start Position of Input File Identifier .' + '\n';
                Count++;
            }

            if ($('#<%=rblSettdtContains.ClientID%> input:checked').val() == "FC") {

                if ($('#<%=hfTxnMode.ClientID %>').val() == "3") {
                    if ($('#<%=txtSettDtIdentifier.ClientID %>').val() == "") {
                        Msg = Msg + Count + '. Enter Identifier to find Settlement Date.' + '\n';
                        Count++;
                    }
                }
                else {
                    if ($('#<%=txtDtFldPlace.ClientID %>').val() != "") {
                        if ($('#<%=txtDtFldDelimeter.ClientID %>').val() == "") {
                            Msg = Msg + Count + '. Enter Field Delimeter to find Settlement Date .' + '\n';
                            Count++;
                        }
                    }
                    if ($('#<%=txtDtFldDelimeter.ClientID %>').val() != "") {
                        if ($('#<%=txtDtFldPlace.ClientID %>').val() == "") {
                            Msg = Msg + Count + '. Enter Field Place to find Settlement Date .' + '\n';
                            Count++;
                        }
                    }
                }

                if ($('#<%=ddlSettDtRecDesc.ClientID %>').val() == "0") {
                    Msg = Msg + Count + '. Select Record Description to find Settlement Date .' + '\n';
                    Count++;
                }

                if ($('#<%=ddlSettDtRecDesc.ClientID %>').val() == "D") {
                    if ($('#<%=txtDtReadLimit.ClientID %>').val() == "") {
                        Msg = Msg + Count + '. Enter Read Limit to find Settlement Date .' + '\n';
                        Count++;
                    }
                }
            }

            /*if ($('#<%=txtOPFNId.ClientID %>').val() == "") {
            Msg = Msg + Count + '. Enter Output File Identifier.' + '\n';
            Count++;
            }
            if ($('#<%=txtOPFNStartPos.ClientID %>').val() == "") {
            Msg = Msg + Count + '. Enter Start Position of the Output File Identifier.' + '\n';
            Count++;
            }
            if ($('#<%=txtOPFNExtensension.ClientID %>').val() == "") {
            Msg = Msg + Count + '. Enter Output File Extension.' + '\n';
            Count++;
            }*/

            if (Msg == '') {
                if ($('#<%= btnSave.ClientID %>').val() == "Save") {
                    if (confirm("Are you Sure Do You want to Save ?")) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if ($('#<%= btnSave.ClientID %>').val() == "Authorize") {
                    if (confirm("Are you Sure Do You want to Authorize ?")) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else {
                    if (confirm("Are you Sure Do You want to Update ?")) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            }

            if (Msg != '') {
                $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                return false;
            }
            else
                return true;


            if (Msg != '') {
                $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                return false;
            }
            else
                return true;
        }

        function fillFields(FileSeqNo, FileID, ExtProcess, Module, IP_FN_In, IP_FN_ID, IP_FN_Stpos, IP_FN_Len, IP_FN_FldPlace, IP_FN_Del, IP_FN_Rec_Desc, IP_FN_Line, IP_FN_Lmt, IP_FN_Ext, IP_FN_CkDB, IP_FN_DB, IP_FN_DbFld, DT_IN, DT_IP_Fmt, DT_OP_Fmt, DT_StartPos, DT_Fld_Place, DT_Del, DT_Rec_Desc, DT_ID, DT_Line, DT_Lmt, OP_ID, OP_StartPos, OP_Ext, Deletestatus, CheckCycle, CycleStartpos, CycleEndWith) {

            ClearFields();
//            $("#ContentPlaceHolder1_ddlSettleDateIPFormat option:contains(DT_IP_Fmt)").prop("selected", true);
//            $("#ContentPlaceHolder1_ddlSettleDateOPFormat option:contains(DT_OP_Fmt)").prop("selected", true)
          $('#<%=hfFileSeqNo.ClientID %>').val(FileSeqNo);
            $('#<%=hfupdate.ClientID %>').val("Update");
            console.log('>', $("#<%=ChkSaveIP.ClientID %>").prop("checked"));
            console.log('>', IP_FN_ID, OP_ID, IP_FN_Ext, OP_Ext, " | ", IP_FN_ID == OP_ID, IP_FN_Ext == OP_Ext);
            if (IP_FN_ID == OP_ID) {
                $("#<%=ChkSaveIP.ClientID %>").prop("checked", true);
                $('#<%=lblOPFNId.ClientID %>').hide();
                $('#<%=lblOPFNStartPos.ClientID %>').hide();
                $('#<%=lblOPFNExtensension.ClientID %>').hide();
                $('#<%=txtOPFNId.ClientID %>').hide();
                $('#<%=txtOPFNStartPos.ClientID %>').hide();
                $('#<%=txtOPFNExtensension.ClientID %>').hide();
            }
            else {
                $("#<%=ChkSaveIP.ClientID %>").prop("checked", false);
                $('#<%=lblOPFNId.ClientID %>').show();
                $('#<%=lblOPFNStartPos.ClientID %>').show();
                $('#<%=lblOPFNExtensension.ClientID %>').show();
                $('#<%=txtOPFNId.ClientID %>').show();
                $('#<%=txtOPFNStartPos.ClientID %>').show();
                $('#<%=txtOPFNExtensension.ClientID %>').show();
            }
            if (CheckCycle != "" && CheckCycle != "0") {
                $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked", true);
                $('#<%=lblStartposition.ClientID %>').show();
                $('#<%=lblEndingLetter.ClientID %>').show();
                $('#<%=txtStartposition.ClientID %>').show();
                $('#<%=txtEndingLetter.ClientID %>').show();
                $('#<%=txtStartposition.ClientID %>').val(CycleStartpos);
                $('#<%=txtEndingLetter.ClientID %>').val(CycleEndWith);
            }
            else {

                $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked", false);
                $('#<%=lblStartposition.ClientID %>').hide();
                $('#<%=lblEndingLetter.ClientID %>').hide();
                $('#<%=txtStartposition.ClientID %>').hide();
                $('#<%=txtEndingLetter.ClientID %>').hide();
            }
            if (ExtProcess == "No")
                $("#<%=rblExtProcess.ClientID %>").find("input[value='0']").attr("checked", "checked");
            else
                $("#<%=rblExtProcess.ClientID %>").find("input[value='1']").attr("checked", "checked");


            $("#<%=rblSettdtContains.ClientID %>").find("input[value='FN']").attr("checked", "checked");

            $('#<%=ddlModule.ClientID %>').val(Module).attr("selected", "selected");
            $('#<%=hfIP_Present_In.ClientID %>').val(IP_FN_In);
            $('#<%=hfIP_ID.ClientID %>').val(IP_FN_ID);
            $('#<%=hfIP_SP.ClientID %>').val(IP_FN_Stpos);
            $('#<%=hfIP_Len.ClientID %>').val(IP_FN_Len);

            $('#<%=hfIP_FP.ClientID %>').val(IP_FN_FldPlace);
            $('#<%=hfIP_Delimeter.ClientID %>').val(IP_FN_Del);
            $('#<%=hfIP_RecDesc.ClientID %>').val(IP_FN_Rec_Desc);
            $('#<%=hfIP_ContLines.ClientID %>').val(IP_FN_Line);
            $('#<%=hfIP_RdLmt.ClientID %>').val(IP_FN_Lmt);

            if ($('#<%=hfIP_Present_In.ClientID %>').val() == "File Name")
                $("#<%=rblIPFNContains.ClientID %>").find("input[value='FN']").attr("checked", "checked");
            else
                $("#<%=rblIPFNContains.ClientID %>").find("input[value='FC']").attr("checked", "checked");


            $('#<%=txtIPFNExtensension.ClientID %>').val(IP_FN_Ext);

            $('#<%=hfChkDB.ClientID %>').val(IP_FN_CkDB);
            $('#<%=hfIP_TblName.ClientID %>').val(IP_FN_DB);
            if (IP_FN_CkDB == "No") {
                $("#<%=rblIPChkDB.ClientID %>").find("input[value='0']").attr("checked", "checked");
                $("#<%=ddlIPTblNm.ClientID %>").get(0).selectedIndex = 0;
                $("#<%=ddlFldPlace.ClientID %>").get(0).selectedIndex = 0;
            }
            else {
                $("#<%=rblIPChkDB.ClientID %>").find("input[value='1']").attr("checked", "checked");
                $("#<%=ddlIPTblNm.ClientID%> option:contains(" + IP_FN_DB + ")").attr('selected', 'selected');
                ChkIpTblNm();
                $("#<%=ddlFldPlace.ClientID%> option:contains(" + IP_FN_DbFld + ")").attr('selected', 'selected');
                $('#<%=hfTblFldPlace.ClientID %>').val(IP_FN_DbFld);
                $('#<%=hfIP_TblFld.ClientID %>').val(IP_FN_DbFld);
                ddlFldPlaceChange();
            }
            $('#<%=hfDT_Present_In.ClientID %>').val(DT_IN);
            $('#<%=hfDT_IP_Fmt.ClientID %>').val(DT_IP_Fmt);

            // alert('($#<%=hfDT_OP_Fmt.ClientID%>').val(DT_OP_Fmt);

            $('#<%=hfDT_OP_Fmt.ClientID %>').val(DT_OP_Fmt);
            $('#<%=hfDT_SP.ClientID %>').val(DT_StartPos);
            $('#<%=hfDT_FP.ClientID %>').val(DT_Fld_Place);
            $('#<%=hfDT_Delimeter.ClientID %>').val(DT_Del);
            $('#<%=hfDT_ID.ClientID %>').val(DT_ID);
            $('#<%=hfDT_ContLines.ClientID %>').val(DT_Line);
            $('#<%=hfDT_RdLmt.ClientID %>').val(DT_Lmt);
            $('#<%=hfDT_RecDesc.ClientID %>').val(DT_Rec_Desc);

            if ($('#<%=hfDT_Present_In.ClientID %>').val() == "File Name")
                $("#<%=rblSettdtContains.ClientID %>").find("input[value='FN']").attr("checked", "checked");
            else
                $("#<%=rblSettdtContains.ClientID %>").find("input[value='FC']").attr("checked", "checked");


            $('#<%=txtOPFNId.ClientID %>').val(OP_ID);
            $('#<%=txtOPFNStartPos.ClientID %>').val(OP_StartPos);
            $('#<%=txtOPFNExtensension.ClientID %>').val(OP_Ext);
            $('#<%=Lbldeletestatus.ClientID %>').val(Deletestatus);


            $('#<%=btnSave.ClientID %>').val('Update');
           afterPostBack();
            $('#<%=btnSave.ClientID %>').val('Update');

            var session = '<%=Session["Mode"] %>';
            if (session == 'C') {
                DisableCommonCtls();
                $('#<%=btnSave.ClientID %>').val("Authorize");
            }
            return false;
        }

        function RecursiveDisable(control) {
            var children = control.childNodes;
            try { control.removeAttribute('disabled') }
            catch (ex) { }
            for (var j = 0; j < children.length; j++) {
                RecursiveDisable(children[j]);
            }
        }

        function afterPostBack() {
            ChkIPFileDetail();
            ChkSDFileDetail();
            ChkDatabase();
            return false;
        }

        function ClearFields() {

            $('#<%=btnSave.ClientID %>').val('Save');
            $('#<%=hfupdate.ClientID %>').val('INSERT');
            $('#<%=hfIP_Present_In.ClientID %>').val('');
            $('#<%=hfIP_SP.ClientID %>').val('1');
            $('#<%=hfIP_ID.ClientID %>').val('');
            $('#<%=hfIP_Len.ClientID %>').val('0');
            $('#<%=hfIP_FP.ClientID %>').val('');
            $('#<%=hfIP_Delimeter.ClientID %>').val('');
            $('#<%=hfIP_RecDesc.ClientID %>').val('');
            $('#<%=hfIP_ContLines.ClientID %>').val('');
            $('#<%=hfIP_RdLmt.ClientID %>').val('1');
            $('#<%=hfChkDB.ClientID %>').val('');
            $('#<%=hfIP_TblName.ClientID %>').val('');
            $('#<%=hfDT_Present_In.ClientID %>').val('');
            $('#<%=hfDT_OP_Fmt.ClientID %>').val('');
            $('#<%=hfDT_IP_Fmt.ClientID %>').val('');
            $('#<%=hfDT_SP.ClientID %>').val('');
//            $('#ContentPlaceHolder1_ddlSettleDateIPFormat').val('');
//            $('#ContentPlaceHolder1_ddlSettleDateOPFormat').val('');
//            $('#<%=ddlSettleDateIPFormat.ClientID %>').val('');
//            $('#<%=ddlSettleDateOPFormat.ClientID %>').val('');
            $('#<%=hfDT_SP.ClientID %>').val('1');
            $('#<%=hfDT_FP.ClientID %>').val('');
            $('#<%=hfDT_Delimeter.ClientID %>').val('');
            $('#<%=hfDT_ID.ClientID %>').val('');
            $('#<%=hfDT_ContLines.ClientID %>').val('');
            $('#<%=hfDT_RdLmt.ClientID %>').val('1');
            $('#<%=hfDT_RecDesc.ClientID %>').val('');
            $("#<%=rblExtProcess.ClientID %>").find("input[value='1']").attr("checked", true);
            $("#<%=rblIPFNContains.ClientID %>").find("input[value='FN']").attr("checked", "checked");
            $("#<%=rblSettdtContains.ClientID %>").find("input[value='FN']").attr("checked", "checked");
            $("#<%=rblIPChkDB.ClientID %>").find("input[value='0']").attr("checked", true);
            ChkDatabaseVal();

            if ($("#<%=ddlModule.ClientID %> option[value='extractDetailLine']").length > 0)
                $('#<%=ddlModule.ClientID %>').val('extractDetailLine').attr("selected", "selected");
            else
                $('#<%=ddlModule.ClientID %>').get(0).selectedIndex = 0;

            ChkIPFileDetail();
            ChkIPFileDetailVal();

            ChkSDFileDetail();
            ChkSDFileDetailVal();

            $("#<%=txtIPFNExtensension.ClientID %>").val('');
            $("#<%=txtIPReadLimit.ClientID %>").val('1');
            $("#<%=txtDtReadLimit.ClientID %>").val('1');
            $("#<%=txtOPFNId.ClientID %>").val('');
            $("#<%=txtOPFNStartPos.ClientID %>").val('1');
            $("#<%=txtOPFNExtensension.ClientID %>").val('');
            $("#<%=ChkSaveIP.ClientID %>").prop("checked", false);
            $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked", false);
            $("#<%=txtStartposition.ClientID %>").val('');
            $("#<%=txtEndingLetter.ClientID %>").val('');
            return false;
        }

        function FileIDLen() {
            $('#<%=txtIPFNLen.ClientID %>').val($('#<%=txtIPFNId.ClientID %>').val().length);
        }

        function ChkIpTblNm() {
            $("#<%= ddlFldPlace.ClientID %>").children().remove();
            $('<option/>').val("None").html("--Select--").appendTo($('#<%= ddlFldPlace.ClientID %>'));
            var xmlhttp;
            if (window.XMLHttpRequest) {// code for IE7+, Firefox, Chrome, Opera, Safari
                xmlhttp = new XMLHttpRequest();
            }
            else {// code for IE6, IE5
                xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");
            }
            xmlhttp.onreadystatechange = function () {
                if ($('#<%= ddlIPTblNm.ClientID %>').val() != "None") {
                    if (xmlhttp.readyState == 4 && xmlhttp.status == 200) {
                        var Col = xmlhttp.responseText.substring(1, xmlhttp.responseText.lastIndexOf("<!DOCTYPE"));
                        if (Col != '') {
                            var Cont = Col.split('|');
                            for (i = 0; i < Cont.length; i++) {
                                $('<option/>').val(Cont[i]).html(Cont[i]).appendTo($('#<%= ddlFldPlace.ClientID %>'));
                            }
                        }
                        else {
                        }
                    }
                }
            }
            xmlhttp.open("GET", $("#<%=hfRootPath.ClientID %>").val() + "Ajax.aspx?Tbl=" + $('#<%= ddlIPTblNm.ClientID %>').val(), false);
            xmlhttp.send();
        }

        function ChkDatabase() {

            if ($('#<%=rblIPChkDB.ClientID%> input:checked').val() == "1") {
                $('#<%=ddlIPTblNm.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=ddlFldPlace.ClientID %>').removeAttr('disabled', 'disabled');
            }
            else {
                $('#<%=ddlIPTblNm.ClientID %>').attr('disabled', 'disabled');
                $('#<%=ddlFldPlace.ClientID %>').attr('disabled', 'disabled');
            }
        }
        function ChkDatabaseVal() {

            $("#<%= ddlFldPlace.ClientID %>").children().remove();
            $('<option/>').val("None").html("--Select--").appendTo($('#<%= ddlFldPlace.ClientID %>'));

            $('#<%=ddlIPTblNm.ClientID %>').val('None').attr("selected", "selected");
            $("#<%=ddlFldPlace.ClientID %>").val('None').attr("selected", "selected");

            if ($('#<%=hfupdate.ClientID %>').val() == "Update") {

                if ($('#<%=rblIPChkDB.ClientID%> input:checked').val() == "1") {
                    if ($('#<%=hfChkDB.ClientID %>').val() == "Yes") {
                        $("#<%=ddlIPTblNm.ClientID%> option:contains(" + $('#<%=hfIP_TblName.ClientID %>').val() + ")").attr('selected', 'selected');
                        ChkIpTblNm();
                        $("#<%=ddlFldPlace.ClientID%> option:contains(" + $('#<%=hfIP_TblFld.ClientID %>').val() + ")").attr('selected', 'selected');
                        ddlFldPlaceChange();
                    }
                }
            }
        }

        function ChkIPFileDetail() {
            if ($('#<%=rblIPFNContains.ClientID%> input:checked').val() == "FN") {
                $('#<%=ddlIPFNRecDesc.ClientID %>').attr('disabled', 'disabled');
                $('#<%=ddlIPFNIdContainLines.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtIPFNFldPlace.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtIPFNFldDelimeter.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtIPReadLimit.ClientID %>').attr('disabled', 'disabled');
            }
            else {
                IPRecDesc();
                $('#<%=ddlIPFNIdContainLines.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNFldPlace.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtIPFNFldDelimeter.ClientID %>').removeAttr('disabled', 'disabled');

                if ($('#<%=hfTxnMode.ClientID %>').val() == "3") {
                    $('#<%=txtIPFNFldPlace.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=txtIPFNFldDelimeter.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=ddlIPFNRecDesc.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=ddlIPFNIdContainLines.ClientID %>').removeAttr('disabled', 'disabled');
                }
                else {
                    $('#<%=txtIPFNFldPlace.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=txtIPFNFldDelimeter.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=ddlIPFNRecDesc.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=ddlIPFNIdContainLines.ClientID %>').attr('disabled', 'disabled');
                }
                $('#<%=txtIPReadLimit.ClientID %>').removeAttr('disabled', 'disabled');
            }
            ChkIPFileDetailVal();
        }

        function ChkIPFileDetailVal() {
            $("#<%=ddlIPFNIdContainLines.ClientID %> option:contains('Same Line')").attr('selected', 'selected');

            if ($("#<%=ddlIPFNRecDesc.ClientID %> option[value='D']").length > 0)
                $('#<%=ddlIPFNRecDesc.ClientID %>').val('D').attr("selected", "selected");
            else
                $('#<%=ddlIPFNRecDesc.ClientID %>').get(0).selectedIndex = 0;

            $("#<%=txtIPFNId.ClientID %>").val('');
            $("#<%=txtIPFNStartPos.ClientID %>").val('1');
            $("#<%=txtIPFNLen.ClientID %>").val('0');
            $("#<%=txtIPFNFldPlace.ClientID %>").val('');
            $("#<%=txtIPFNFldDelimeter.ClientID %>").val('');

            $("#<%=txtIPReadLimit.ClientID %>").val('1');

            if ($('#<%=hfupdate.ClientID %>').val() == "Update") {
                $('#<%=txtIPFNId.ClientID %>').val($('#<%=hfIP_ID.ClientID %>').val());

                if ($('#<%=hfIP_Present_In.ClientID %>').val() == "File Name") {
                    $('#<%=ddlIPFNRecDesc.ClientID %>').val('D').attr("selected", "selected");
                    $("#<%=ddlIPFNIdContainLines.ClientID %> option:contains('Same Line')").attr('selected', 'selected');
                }
                else {
                    $("#<%=ddlIPFNRecDesc.ClientID %> option:contains(" + $('#<%=hfIP_RecDesc.ClientID %>').val() + ")").attr('selected', 'selected');
                    $("#<%=ddlIPFNIdContainLines.ClientID%> option:contains(" + $('#<%=hfIP_ContLines.ClientID %>').val() + ")").attr('selected', 'selected');
                    $('#<%=txtIPFNFldPlace.ClientID %>').val($('#<%=hfIP_FP.ClientID %>').val());
                    $('#<%=txtIPFNFldDelimeter.ClientID %>').val($('#<%=hfIP_Delimeter.ClientID %>').val());
                }
                $('#<%=txtIPFNStartPos.ClientID %>').val($('#<%=hfIP_SP.ClientID %>').val());
                $('#<%=txtIPFNLen.ClientID %>').val($('#<%=hfIP_Len.ClientID %>').val());
                $('#<%=txtIPReadLimit.ClientID %>').val($('#<%=hfIP_RdLmt.ClientID %>').val());
            }
        }

        function ChkSDFileDetail() {

            if ($('#<%=rblSettdtContains.ClientID%> input:checked').val() == "FN") {
                $('#<%=ddlSettDtRecDesc.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtDtFldPlace.ClientID %>').attr('disabled', 'disabled');
                $('#<%=ddlSettDtContainLines.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtDtFldDelimeter.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtSettDtIdentifier.ClientID %>').attr('disabled', 'disabled');
                $('#<%=txtDtReadLimit.ClientID %>').attr('disabled', 'disabled');
            }
            else {
                SettDTRecDesc();
                $('#<%=ddlSettDtContainLines.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtDtFldPlace.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtDtFldDelimeter.ClientID %>').removeAttr('disabled', 'disabled');

                if ($('#<%=hfTxnMode.ClientID %>').val() == "3") {
                    $('#<%=txtDtFldPlace.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=txtDtFldDelimeter.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=ddlSettDtRecDesc.ClientID %>').attr('disabled', 'disabled');
                    $('#<%=ddlSettDtContainLines.ClientID %>').removeAttr('disabled', 'disabled');
                }
                else {
                    $('#<%=txtDtFldPlace.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=txtDtFldDelimeter.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=ddlSettDtRecDesc.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%=ddlSettDtContainLines.ClientID %>').attr('disabled', 'disabled');
                }
                $('#<%=txtDtReadLimit.ClientID %>').removeAttr('disabled', 'disabled');
                $('#<%=txtSettDtIdentifier.ClientID %>').removeAttr('disabled', 'disabled');
            }

            ChkSDFileDetailVal();
        }

        function ChkSDFileDetailVal() {

            $("#<%=ddlSettDtContainLines.ClientID %> option:contains('Same Line')").attr('selected', 'selected');
            if ($("#<%=ddlSettDtRecDesc.ClientID %> option[value='D']").length > 0)
                $('#<%=ddlSettDtRecDesc.ClientID %>').val('D').attr("selected", "selected");
            else
                $('#<%=ddlSettDtRecDesc.ClientID %>').get(0).selectedIndex = 0;
            $("#<%=txtSettleDtStartPos.ClientID %>").val('1');

            $("#<%=txtDtFldPlace.ClientID %>").val('');
            $("#<%=txtDtFldDelimeter.ClientID %>").val('');
            $("#<%=txtSettDtIdentifier.ClientID %>").val('');
            $("#<%=txtDtReadLimit.ClientID %>").val('1');

            if ($('#<%=hfupdate.ClientID %>').val() == "Update") {
                if ($('#<%=hfDT_Present_In.ClientID %>').val() == "File Name") {
                    $('#<%=ddlSettDtRecDesc.ClientID %>').val('D').attr("selected", "selected");
                    $("#<%=ddlSettDtContainLines.ClientID %> option:contains('Same Line')").attr('selected', 'selected');
                }
                else {
                    $("#<%=ddlSettDtRecDesc.ClientID %> option:contains(" + $('#<%=hfDT_RecDesc.ClientID %>').val() + ")").attr('selected', 'selected');
                    $("#<%=ddlSettDtContainLines.ClientID%> option:contains(" + $('#<%=hfDT_ContLines.ClientID %>').val() + ")").attr('selected', 'selected');
                    $('#<%=txtDtFldPlace.ClientID %>').val($('#<%=hfDT_FP.ClientID %>').val());
                    $('#<%=txtDtFldDelimeter.ClientID %>').val($('#<%=hfDT_Delimeter.ClientID %>').val());
                }

                var inputText = $('#<%=hfDT_IP_Fmt.ClientID %>').val();
                var OutputText = $('#<%=hfDT_OP_Fmt.ClientID %>').val();

                if ($('#<%=hfDT_IP_Fmt.ClientID %>').val() != "" && $('#<%=hfDT_OP_Fmt.ClientID %>').val() != "") {
                    $('#<%=ddlSettleDateIPFormat.ClientID%> option[title="' + inputText + '"]').prop("selected", true);
                    $('#<%=ddlSettleDateOPFormat.ClientID%> option[title="' + OutputText + '"]').prop("selected", true);
                 
                }
//                $("#<%=ddlSettleDateIPFormat.ClientID%> option").filter(function () {
//                    return $(this).text() == inputText;
//                }).attr('selected', 'selected');
//                $("#<%=ddlSettleDateOPFormat.ClientID%> option").filter(function () {
//                    return $(this).text() == OutputText;
//                }).attr('selected', 'selected');

                //                $("#<%=ddlSettleDateIPFormat.ClientID%> option:contains(" + $('#<%=hfDT_IP_Fmt.ClientID %>').val() + ")").attr('selected', 'selected');
                     //           $("#<%=ddlSettleDateOPFormat.ClientID%> option:contains(" + $('#<%=hfDT_OP_Fmt.ClientID %>').val() + ")").attr('selected', 'selected');

                $('#<%=txtSettleDtStartPos.ClientID %>').val($('#<%=hfDT_SP.ClientID %>').val());
                $('#<%=txtDtReadLimit.ClientID %>').val($('#<%=hfDT_RdLmt.ClientID %>').val());
                $('#<%=txtSettDtIdentifier.ClientID %>').val($('#<%=hfDT_ID.ClientID %>').val());
            }

        }

        function IPRecDesc() {
            if ($('#<%=ddlIPFNRecDesc.ClientID %>').val() == "D") {
                $("#<%=txtIPReadLimit.ClientID %>").removeAttr('disabled', 'disabled');
            }
            else {
                $("#<%=txtIPReadLimit.ClientID %>").attr('disabled', 'disabled');
            }
        }

        function IPRecDescVal() {
            IPRecDesc();
            $("#<%=txtIPReadLimit.ClientID %>").val('1');
        }

        function SettDTRecDesc() {
            if ($('#<%=ddlSettDtRecDesc.ClientID %>').val() == "D") {
                $("#<%=txtDtReadLimit.ClientID %>").removeAttr('disabled', 'disabled');
            }
            else {
                $("#<%=txtDtReadLimit.ClientID %>").attr('disabled', 'disabled');
            }
        }

        function SettDTRecDescVal() {
            SettDTRecDesc();
            $("#<%=txtDtReadLimit.ClientID %>").val('1');
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }

        function toggleSameFileNameCheckBox() {
            console.log('>', $("#<%=ChkSaveIP.ClientID %>").prop("checked"));
            if ($("#<%=ChkSaveIP.ClientID %>").prop("checked")) {
                console.log('>11');
                $('#<%=lblOPFNId.ClientID %>').hide();
                $('#<%=lblOPFNStartPos.ClientID %>').hide();
                $('#<%=lblOPFNExtensension.ClientID %>').hide();
                $('#<%=txtOPFNId.ClientID %>').hide();
                $('#<%=txtOPFNStartPos.ClientID %>').hide();
                $('#<%=txtOPFNExtensension.ClientID %>').hide();
                setTimeout(function () {
                    $("#<%=ChkSaveIP.ClientID %>").prop("checked", true);
                }, 10);
            }
            else {
                console.log('>22');
                $('#<%=lblOPFNId.ClientID %>').show();
                $('#<%=lblOPFNStartPos.ClientID %>').show();
                $('#<%=lblOPFNExtensension.ClientID %>').show();
                $('#<%=txtOPFNId.ClientID %>').show();
                $('#<%=txtOPFNStartPos.ClientID %>').show();
                $('#<%=txtOPFNExtensension.ClientID %>').show();
                setTimeout(function () {
                    $("#<%=ChkSaveIP.ClientID %>").prop("checked", false);
                }, 10);
            }
        }

        function ChkSameFileNameCheckBox(e) {
            toggleSameFileNameCheckBox();
        }
        function ChkCylceFileNameCheckBox(e) {
            toggleCycleFileNameCheckBox();
        }
        function toggleCycleFileNameCheckBox() {
            console.log('>', $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked"));
            if ($("#<%=CheckEnableCycleFile.ClientID %>").prop("checked")) {
                console.log('>11');
                $('#<%=lblStartposition.ClientID %>').show();
                $('#<%=lblEndingLetter.ClientID %>').show();
                $('#<%=txtStartposition.ClientID %>').show();
                $('#<%=txtEndingLetter.ClientID %>').show();



                setTimeout(function () {
                    $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked", true);
                }, 10);
            }
            else {
                console.log('>22');

                $('#<%=lblStartposition.ClientID %>').hide();
                $('#<%=lblEndingLetter.ClientID %>').hide();
                $('#<%=txtStartposition.ClientID %>').val('');
                $('#<%=txtEndingLetter.ClientID %>').val('');
                $('#<%=txtStartposition.ClientID %>').hide();
                $('#<%=txtEndingLetter.ClientID %>').hide();
                setTimeout(function () {
                    $("#<%=CheckEnableCycleFile.ClientID %>").prop("checked", false);
                }, 10);
            }
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                height: 95%;">
                <tbody>
                    <tr valign="top">
                        <td align="center">
                            <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" style="top: 0px;
                                width: 100%;">
                                <tbody>
                                    <tr>
                                        <td>
                                            <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top;" />
                                        </td>
                                        <td align="left" background="Images/cureve_03.jpg" width="100%" valign="top">
                                            <div class="subTitle">
                                                Input/Output File Name Configuration</div>
                                        </td>
                                        <td>
                                            <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top;" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                            <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                        </td>
                                        <td align="left" width="100%" valign="top">
                                            <table width="100%" style="height: 435px;">
                                                <tbody>
                                                    <tr>
                                                        <td align="center">
                                                            <div style="position: relative; left: 0px; width: 100%; border: 0px solid #000001">
                                                                <table border="0" cellpadding="3" cellspacing="3" align="center" width="80%">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblFinId" runat="server" Text="Fin Name" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlFinID" runat="server" OnSelectedIndexChanged="ddlFinID_SelectedIndexChanged"
                                                                                    CssClass="ddl" Style="border: 1px solid #000001;" AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                            <td>
                                                                                <asp:Label ID="lblEntId" runat="server" Text="Entity" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlEntityID" runat="server" CssClass="ddl" AutoPostBack="true"
                                                                                    OnSelectedIndexChanged="ddlEntityID_SelectedIndexChanged" Style="border: 1px solid #000001;"
                                                                                    Width="155px">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                            <td>
                                                                                <asp:Label ID="lblFileID" runat="server" Text="File ID" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlFileID" runat="server" CssClass="ddl" AutoPostBack="true"
                                                                                    Style="border: 1px solid #000001;" Width="155px" OnSelectedIndexChanged="ddlFileID_SelectedIndexChanged">
                                                                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="1">
                                                                                <asp:Label ID="lblExtractProcess" runat="server" Text="Extract Process" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <div id="divExtProcess" runat="server" style="border: 1px solid #000001; background-color: White;
                                                                                    width: 140px; padding-left: 15px;">
                                                                                    <asp:RadioButtonList ID="rblExtProcess" runat="server" RepeatDirection="Horizontal"
                                                                                        Style="width: 120px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                            <td>
                                                                                <asp:Label ID="lblModule" runat="server" Text="Module" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlModule" Width="155px" runat="server" CssClass="ddl" Style="border: 1px solid #000001;">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="8" align="center" valign="top">
                                                            <div style="position: relative; width: 80%; top: 10px;" align="center" runat="server"
                                                                id="divIPDTOP">
                                                                <table style="width: 100%;">
                                                                    <tr align="left" style="width: 100%">
                                                                        <td valign="top" style="width: 50%;">
                                                                            <div class="shadow_box_page" style="background-color: White; height: 30%; border: solid 2px #247F9A;
                                                                                position: relative;">
                                                                                <table style="width: 100%; background-color: #F1F1F1; border-style: hidden;" id="tblInput"
                                                                                    runat="server">
                                                                                    <tbody>
                                                                                        <tr> <%--#ce181e--%>
                                                                                            <td style="background-color: #32779b; width: 153px; height: 30px; font-family: Times New Roman;
                                                                                                font-size: 13px; font-weight: bold; color: White" align="center">
                                                                                                Input File Name Details
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" width="100%">
                                                                                                <table style="width: 100%; height: 327px;" id="Table3" runat="server">
                                                                                                    <tbody>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNContains" runat="server" Text="Present In?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <div style="height: 25px; width: 177px; border: solid 1px #000001; background-color: White;"
                                                                                                                    id="divIPFileDetail" runat="server">
                                                                                                                    <asp:RadioButtonList ID="rblIPFNContains" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                                                                        onclick="ChkIPFileDetail();" CellSpacing="7">
                                                                                                                        <asp:ListItem Text="File Name" Value="FN" Selected="True"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="File Content" Value="FC"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
                                                                                                                </div>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNId" runat="server" Text="File Identifier" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtIPFNId" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left; text-transform: uppercase;" MaxLength="35" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" onkeypress="return isFileNameAlphaNumeric
                                                                                                                            (this,event);" onkeyup="FileIDLen();" oncut="return false;" oncopy="return false;"
                                                                                                                    onpaste="return false;"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNStartPos" runat="server" Text="Start Pos" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left">
                                                                                                                <div style="border: 0px solid #000001; position: relative; left: 0px;">
                                                                                                                    <asp:TextBox ID="txtIPFNStartPos" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                        text-align: left;" MaxLength="3" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                        Width="40px" onkeypress="return isFileNameNumeric(this,event);"></asp:TextBox>
                                                                                                                    <asp:Label ID="lblIPFNLen" runat="server" Text="Length" CssClass="lbl" Style="padding-left: 10px;"
                                                                                                                        Width="75px"></asp:Label>
                                                                                                                    <asp:TextBox ID="txtIPFNLen" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                        text-align: left;" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                        Width="40px" onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                                </div>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNFldPlace" runat="server" Text="Field Place" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtIPFNFldPlace" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px" onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                                <asp:Label ID="lblIPFNFldDelimeter" runat="server" Text="Delimeter" CssClass="lbl"
                                                                                                                    Style="padding-left: 10px;" Width="75px"></asp:Label>
                                                                                                                <asp:TextBox ID="txtIPFNFldDelimeter" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNRecDesc" runat="server" Text="Record Description?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlIPFNRecDesc" runat="server" CssClass="ddlFileName" Style="border: 1px solid #000001;"
                                                                                                                    onchange="IPRecDescVal();">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNIdContainLines" runat="server" Text="Identifier Contains In?"
                                                                                                                    CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlIPFNIdContainLines" runat="server" CssClass="ddlFileName"
                                                                                                                    Style="border: 1px solid #000001;">
                                                                                                                    <asp:ListItem Text="Same Line" Value="SL" Selected="True"></asp:ListItem>
                                                                                                                    <asp:ListItem Text="After Line" Value="AL"></asp:ListItem>
                                                                                                                    <asp:ListItem Text="Before Line" Value="BL"></asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPFNExtensension" runat="server" Text="FileName Extension" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left">
                                                                                                                <asp:TextBox ID="txtIPFNExtensension" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    text-transform: uppercase; border: 1px solid #000001;" MaxLength="5" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" Width="40px" onkeypress="return FileNameExtension(this,event);"></asp:TextBox>
                                                                                                                <asp:Label ID="lblIPFReadLimit" runat="server" Text="Read Limit" CssClass="lbl" Style="padding-left: 10px;"
                                                                                                                    Width="75px"></asp:Label>
                                                                                                                <asp:TextBox ID="txtIPReadLimit" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px" onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:Label ID="lblIPChkDB" runat="server" Text="Check in Database" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <div id="div1" runat="server" style="border: 1px solid #000001; background-color: White;
                                                                                                                    width: 172px; padding-left: 5px;">
                                                                                                                    <asp:RadioButtonList ID="rblIPChkDB" runat="server" RepeatDirection="Horizontal"
                                                                                                                        onclick="ChkDatabaseVal();" Width="170px">
                                                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
                                                                                                                </div>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblIPTblNm" runat="server" Text="Table Name" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlIPTblNm" runat="server" CssClass="ddlFileName" Style="border: 1px solid #000001;"
                                                                                                                    onchange="ChkIpTblNm();">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblFldPlace" runat="server" Text="Field to Check?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlFldPlace" runat="server" CssClass="ddlFileName" Style="border: 1px solid #000001;"
                                                                                                                    onchange="ddlFldPlaceChange();">
                                                                                                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" Visible="false"
                                                                                                                    Width="176px" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    CssClass="ddl" ToolTip="Reason">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                        <td>
                                                                                                        <asp:Label ID="Lbldeletestatus" runat="server" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        </tr>
                                                                                                          <tr>
                                                                                                     <td align="left">
                                                                                                     <asp:Label ID="Label1" Text="Enable Cycle Wise File" CssClass="lbl" runat="server"></asp:Label>
                                                                       
                                                                                                     </td>
                                                                                                            <td align="left">
                                                                                                                <asp:CheckBox ID="CheckEnableCycleFile" Checked="true" 
                                                                                                                runat="server" CssClass="cbl"  OnCheckedChanged="CheckEnableCycleFile_CheckedChanged"  OnClick="ChkCylceFileNameCheckBox(event);" />
                                                                                                                                                     </td>
                                                                                                        </tr>

                                                                                                         <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblStartposition" runat="server" Text="Start Position" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtStartposition" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left;"  MaxLength="35" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" onkeypress="return isFileNameAlphaNumeric
                                                                                                                            (this,event);"  
                                                                                                                   ></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>

                                                                                                        
																										                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblEndingLetter" runat="server" Text="Ends With" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                              
                                                                                                             <asp:TextBox ID="txtEndingLetter" runat="server" CssClass="txtFileName" Style="border: 1px solid #000001;
                                                                                                                    text-align: left;"  MaxLength="35" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" onkeypress="return isFileNameAlphaNumeric
                                                                                                                            (this,event);"  
                                                                                                                   ></asp:TextBox></td>
                                                                                                        </tr>
                                                                                                    </tbody>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </tbody>
                                                                                </table>
                                                                            </div>
                                                                        </td>
                                                                        <td>
                                                                        </td>
                                                                        <td>
                                                                        </td>
                                                                        <td>
                                                                        </td>
                                                                        <td>
                                                                        </td>
                                                                        <td valign="top" style="width: 50%;">
                                                                            <div class="shadow_box_page" style="background-color: White; height: 20%; border: solid 2px #247F9A;
                                                                                position: relative;">
                                                                                <table style="width: 100%; background-color: #F1F1F1; border-style: hidden;" id="tblSettDt"
                                                                                    runat="server">
                                                                                    <tbody>
                                                                                        <tr>
                                                                                            <td style="background-color: #32779b; width: 153px; height: 30px; font-family: Times New Roman;
                                                                                                font-size: 13px; font-weight: bold; color: White" align="center">
                                                                                                Settlement Date(in Input File Name)
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" width="100%">
                                                                                                <table style="width: 100%; height: 223px;" id="Table1" runat="server">
                                                                                                    <tbody>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettdtContains" runat="server" Text="Present In?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <div style="height: 25px; width: 177px; border: solid 1px #000001; background-color: White;"
                                                                                                                    id="div2" runat="server">
                                                                                                                    <asp:RadioButtonList ID="rblSettdtContains" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                                                                        onclick="ChkSDFileDetail();" CellSpacing="7">
                                                                                                                        <asp:ListItem Text="File Name" Value="FN" Selected="True"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="File Content" Value="FC"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
                                                                                                                </div>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettleDateIPFormat" runat="server" Text="Input Format" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlSettleDateIPFormat" runat="server" CssClass="ddlFileName" 
                                                                                                                    Style="border: 1px solid #000001;">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettleDateOPFormat" runat="server" Text="Output Format" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlSettleDateOPFormat" runat="server" CssClass="ddlFileName" 
                                                                                                                    Style="border: 1px solid #000001;">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettDtRecDesc" runat="server" Text="Record Description?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlSettDtRecDesc" runat="server" CssClass="ddlFileName" Style="border: 1px solid #000001;"
                                                                                                                    onchange="SettDTRecDescVal();">
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettleDtStartPos" runat="server" Text="Start Pos" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left">
                                                                                                                <asp:TextBox ID="txtSettleDtStartPos" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001;" MaxLength="3" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px" onkeypress="return isFileNameNumeric(this,event);"></asp:TextBox>
                                                                                                                <asp:Label ID="lblIPFNReadLimit" runat="server" Text="Read Limit" CssClass="lbl"
                                                                                                                    Style="padding-left: 10px;" Width="75px"></asp:Label>
                                                                                                                <asp:TextBox ID="txtDtReadLimit" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001;" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px" onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblDtFldPlace" runat="server" Text="Field Place" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtDtFldPlace" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001;" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px" onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                                <asp:Label ID="lblDtFldDelimeter" runat="server" Text="Delimeter" CssClass="lbl"
                                                                                                                    Style="padding-left: 10px;" Width="75px"></asp:Label>
                                                                                                                <asp:TextBox ID="txtDtFldDelimeter" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001;" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    Width="40px"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettDtIdentifier" runat="server" Text="Date Identifier?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtSettDtIdentifier" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    text-transform: uppercase; border: 1px solid #000001;" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" MaxLength="35" onkeypress="return isFileNameAlphaNumeric(this,event);"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblSettDtContainLines" runat="server" Text="Identifier Contains In?"
                                                                                                                    CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlSettDtContainLines" runat="server" CssClass="ddlFileName"
                                                                                                                    Style="border: 1px solid #000001;">
                                                                                                                    <asp:ListItem Text="Same Line" Value="SL" Selected="True"></asp:ListItem>
                                                                                                                    <asp:ListItem Text="After Line" Value="AL"></asp:ListItem>
                                                                                                                    <asp:ListItem Text="Before Line" Value="BL"></asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </tbody>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td style="background-color: #32779b; width: 153px; height: 30px; font-family: Times New Roman;
                                                                                                font-size: 13px; font-weight: bold; color: White" align="center">
                                                                                                Output File Name Details
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" width="100%">
                                                                                                <table style="width: 100%; height: 70px;" runat="server" id="tblop" runat="server">
                                                                                                    <tbody>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:CheckBox ID="ChkSaveIP" Checked="true" TabIndex="5" OnCheckedChanged="ChkSaveIP_CheckedChanged" runat="server" CssClass="cbl" OnClick="ChkSameFileNameCheckBox(event);"/>
                                                                                                                <asp:Label ID="lblChkSaveIP" Text="Save As Input FileName" CssClass="lbl" runat="server"></asp:Label>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblOPFNId" runat="server" Text="Identifier ?" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtOPFNId" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001; text-transform: uppercase;" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" onkeypress="return isFileNameAlphaNumeric(this,event);"
                                                                                                                    MaxLength="35"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblOPFNStartPos" runat="server" Text="Start Pos" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtOPFNStartPos" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001;" MaxLength="2" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                    onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblOPFNExtensension" runat="server" Text="Extension" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtOPFNExtensension" runat="server" CssClass="txtFileName" Style="text-align: left;
                                                                                                                    border: 1px solid #000001; text-transform: uppercase;" MaxLength="5" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" onkeypress="return FileNameExtension(this,event);"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="left">
                                                                                                                <asp:Label ID="lblRejectRemark" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                                                                            </td>
                                                                                                            <td align="left" style="width: 37px">
                                                                                                                <asp:TextBox ID="txtRejectRemark" runat="server" Width="176px" Visible="false" AutoCompleteType="Disabled"
                                                                                                                    onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </tbody>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </tbody>
                                                                                </table>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <td background="Images/cureve_08.jpg" valign="top">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10" style="vertical-align: top;" />
                                        </td>
                                        <td background="Images/cureve_12.jpg" valign="top">
                                            <img height="15" src="Images/cureve_12.jpg" width="1" style="vertical-align: top;" />
                                        </td>
                                        <td>
                                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14" style="vertical-align: top;" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 25px;">
                        <td colspan="8" valign="top">
                            <div style="left: 50px; position: relative; top: 1px; width: 90%;" align="center">
                                <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                    BorderColor="Transparent" BorderStyle="None" OnClick="btnSave_Click" OnClientClick="return BtnSavefn();">
                                </asp:Button>
                                <asp:Button ID="btnDecline" runat="Server" Text="De-Authorize" Visible="false" CssClass="redbtnbig"
                                    BackColor="Transparent" BorderColor="Transparent" BorderStyle="None" OnClick="btnDecline_Click">
                                </asp:Button>
                                <asp:Button ID="btnCancel" runat="Server" Text="Cancel" CssClass="redbtnbig" BackColor="Transparent"
                                    BorderColor="Transparent" BorderStyle="None" OnClientClick="return ClearFields();">
                                </asp:Button>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" valign="top">
                            <div id="divgvFileNameConfig" runat="server" style="left: 1px; height: 200px; position: relative;
                                top: 10px; border: solid 1px #2F90AF; overflow: auto;" align="center" runat="server">
                                <asp:GridView ID="gvFileNameConfig" DataKeyNames="FILE_SEQNO" runat="server" EmptyDataText="No Records Found"
                                    CssClass="mGrid" GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false"
                                    OnRowCreated="gvFileNameConfig_RowCreated" OnRowDeleting="gvFileNameConfig_RowDeleting" 
                                    OnRowDataBound="gvFileNameConfig_RowDataBound">
                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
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
                                                <asp:ImageButton ID="btnDelete" runat="server" OnClientClick="return window.confirm('Are you sure to delete this entity, this will cause lose of tables and its data')"
                                                    ToolTip="Click To Delete" AlternateText="Delete" ImageUrl="~/Images/Delete.gif"
                                                    CommandName="Delete" />
                                            </ItemTemplate>
                                        </asp:TemplateField>                                
                                       
                                        <asp:BoundField DataField="FILE_SEQNO" HeaderText="SEQ NO"></asp:BoundField>
                                        <asp:BoundField DataField="SOURCE_ID" HeaderText="FILE ID"></asp:BoundField>
                                        <asp:BoundField DataField="EXTRACT_PROCESS" HeaderText="Extract Process"></asp:BoundField>
                                        <asp:BoundField DataField="MODULE" HeaderText="Module"></asp:BoundField>
                                        <asp:BoundField DataField="IP_FILENAME_IN" HeaderText="Present In?"></asp:BoundField>
                                        <asp:BoundField DataField="IP_FILE_IDENTIFIER" HeaderText="Identifier"></asp:BoundField>
                                        <asp:BoundField DataField="IP_STARTPOS" HeaderText="Start Pos"></asp:BoundField>
                                        <asp:BoundField DataField="IP_LEN" HeaderText="Length"></asp:BoundField>
                                        <asp:BoundField DataField="IP_FLDPLACE" HeaderText="Field Place"></asp:BoundField>
                                        <asp:BoundField DataField="IP_DELIMETER" HeaderText="Delimeter"></asp:BoundField>
                                        <asp:BoundField DataField="IP_REC_DESC" HeaderText="Record Description"></asp:BoundField>
                                        <asp:BoundField DataField="IP_CONTAIN_LINE" HeaderText="Id Contains In?"></asp:BoundField>
                                        <asp:BoundField DataField="IP_READLINES_LIMIT" HeaderText="Read Limit"></asp:BoundField>
                                        <asp:BoundField DataField="IP_EXTENSION" HeaderText="Extension"></asp:BoundField>
                                        <asp:BoundField DataField="IP_CHECK_DB" HeaderText="Check in DB?"></asp:BoundField>
                                        <asp:BoundField DataField="IP_DB_NAME" HeaderText="Table Name"></asp:BoundField>
                                        <asp:BoundField DataField="IP_DB_FLD" HeaderText="Table Field"></asp:BoundField>
                                        <asp:BoundField DataField="DT_FILENAME_IN" HeaderText="Present In?"></asp:BoundField>
                                        <asp:BoundField DataField="DT_INPUT_FORMAT" HeaderText="I/P Format"></asp:BoundField>
                                        <asp:BoundField DataField="DT_OUTPUT_FORMAT" HeaderText="O/P Format"></asp:BoundField>
                                        <asp:BoundField DataField="DT_STARTPOS" HeaderText="Start Position"></asp:BoundField>
                                        <asp:BoundField DataField="DT_FLDPLACE" HeaderText="Field Place"></asp:BoundField>
                                        <asp:BoundField DataField="DT_DELIMETER" HeaderText="Delimeter"></asp:BoundField>
                                        <asp:BoundField DataField="DT_REC_DESC" HeaderText="Record Description"></asp:BoundField>
                                        <asp:BoundField DataField="DT_IDENTIFIER" HeaderText="Identifier"></asp:BoundField>
                                        <asp:BoundField DataField="DT_CONTAIN_LINE" HeaderText="Id Contains In?"></asp:BoundField>
                                        <asp:BoundField DataField="DT_READLINES_LIMIT" HeaderText="Read Limit"></asp:BoundField>
                                        <asp:BoundField DataField="OP_FILE_IDENTIFIER" HeaderText="Identifier"></asp:BoundField>
                                        <asp:BoundField DataField="OP_STARTPOS" HeaderText="Start Position"></asp:BoundField>
                                        <asp:BoundField DataField="OP_EXTENSION" HeaderText="Extension"></asp:BoundField>
                                        <asp:BoundField DataField="STATUS" HeaderText="Status"></asp:BoundField>
                                        <asp:BoundField DataField="MAKER_ID" HeaderText="Maker_ID"></asp:BoundField>
                                        <asp:BoundField DataField="CHECKER_ID" HeaderText="Checker_ID"></asp:BoundField>
                                        <asp:BoundField DataField="CREATED_DATE" HeaderText="Created_Date"></asp:BoundField>
                                        <asp:BoundField DataField="AUTHORIZE_DATE" HeaderText="Authorize_Date"></asp:BoundField>
                                        <asp:BoundField DataField="REASON_CODE" HeaderText="Reason"></asp:BoundField>
                                        <asp:BoundField DataField="REMARKS" HeaderText="Remarks"></asp:BoundField>  
                                        <asp:BoundField DataField="DELETE_STATUS" HeaderText="DeleteStatus"></asp:BoundField> 
                                         <asp:BoundField DataField="IP_CHECK_CYCLE" HeaderText="Enable Cycle"></asp:BoundField>        
                                        <asp:BoundField DataField="IP_CYCLE_STARTPOS" HeaderText="Cycle Start Position"></asp:BoundField>        
                                        <asp:BoundField DataField="IP_CYCLE_END" HeaderText="Cycle End Position"></asp:BoundField>                                                                           
                                    </Columns>
                                </asp:GridView>
                                <asp:HiddenField ID="hfFileSeqNo" runat="server" />
                                <asp:HiddenField ID="hfTxnMode" runat="server" />
                                <asp:HiddenField ID="hfupdate" runat="server" />
                                <asp:HiddenField ID="hfRootPath" runat="server" />
                                <asp:HiddenField ID="hfTblFldPlace" runat="server" />
                                <asp:HiddenField ID="hfIP_Present_In" runat="server" />
                                <asp:HiddenField ID="hfIP_SP" runat="server" />
                                <asp:HiddenField ID="hfIP_ID" runat="server" />
                                <asp:HiddenField ID="hfIP_Len" runat="server" />
                                <asp:HiddenField ID="hfIP_Ext" runat="server" />
                                <asp:HiddenField ID="hfIP_FP" runat="server" />
                                <asp:HiddenField ID="hfIP_Delimeter" runat="server" />
                                <asp:HiddenField ID="hfIP_RecDesc" runat="server" />
                                <asp:HiddenField ID="hfIP_ContLines" runat="server" />
                                <asp:HiddenField ID="hfIP_RdLmt" runat="server" />
                                <asp:HiddenField ID="hfChkDB" runat="server" />
                                <asp:HiddenField ID="hfIP_TblName" runat="server" />
                                <asp:HiddenField ID="hfIP_TblFld" runat="server" />
                                <asp:HiddenField ID="hfDT_Present_In" runat="server" />
                                <asp:HiddenField ID="hfDT_IP_Fmt" runat="server" />
                                <asp:HiddenField ID="hfDT_OP_Fmt" runat="server" />
                                <asp:HiddenField ID="hfDT_SP" runat="server" />
                                <asp:HiddenField ID="hfDT_FP" runat="server" />
                                <asp:HiddenField ID="hfDT_Delimeter" runat="server" />
                                <asp:HiddenField ID="hfDT_ID" runat="server" />
                                <asp:HiddenField ID="hfDT_ContLines" runat="server" />
                                <asp:HiddenField ID="hfDT_RdLmt" runat="server" />
                                <asp:HiddenField ID="hfDT_RecDesc" runat="server" />
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
                        <div id="Div3" runat="server" style="position: absolute; top: 130px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
