<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="GL_Tally_Manual_Recon.aspx.cs" Inherits="StarRECON.GL_Tally_Manual_Recon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $(document).ready(function () {
             $(".tbltxndate").datepicker();
                $("#ContentPlaceHolder1_btnAddRow").hide();
                $("#ContentPlaceHolder1_txtgridval").hide();
                $("#ContentPlaceHolder1_txtgridval").hide();
                $("#ContentPlaceHolder1_txtgetJsonvalue").hide();
                $('#ContentPlaceHolder1_texttotalvalue').hide();
                $("#ContentPlaceHolder1_txtfilterAmount").hide();
                $("#ContentPlaceHolder1_lblENCOLLECT").hide();
                $("#ContentPlaceHolder1_btnSave").hide();
                $("#ContentPlaceHolder1_btnCancelInt").hide();
                $("#ContentPlaceHolder1_Div1").hide();
                
                $("#<%= txtStartTxnDate.ClientID %>").datepicker();

                $(".tbltxndate").datepicker();
                $('#<%=btnAddRow.ClientID%>').click(function () {
                    addrow();
                    return false;
                });




                $("#tblGrid").on('click', '.btnDelete', function () {
                    $(this).closest('tr').remove();
                });
                $("#ContentPlaceHolder1_GridTxnSplit").on('click', '.btnEdit', function () {

                    //event.which == 13 
                    $("#ContentPlaceHolder1_btnAddRow").show();
                    $("#ContentPlaceHolder1_lblENCOLLECT").show();
                    $("#ContentPlaceHolder1_btnSave").show();
                    $("#ContentPlaceHolder1_Div1").show();
                    $("#ContentPlaceHolder1_btnCancelInt").show();

                    var $tr = $(this).closest('tr');
                    edit1row($tr);

                    $(".tbltxndate").datepicker();
                    return false;

                });


                $('#tblGrid').on("keyup", ".tblcredit", function () {


                    var $tr = $(this).closest('tr');
                    var prev = $tr.prev();
                    var lcybls = $tr.find('td:eq(5) ').text();
                    var credit = $tr.find('td:eq(3) input[type="text"]').val();
                    var total = $('#ContentPlaceHolder1_txtgridval').val();
                    var tamount = $tr.find('td:eq(6)').text();
                  
                    var MyRows = $('#tblGrid').find('tbody').find('tr');


                    if (prev.length == "0") {
                        if (credit != "") {
                            if (parseFloat(credit) > parseFloat(tamount.replace("-",""))) {
                                alert("value exceeds");
                                $tr.find('td:eq(3) input[type="text"]').val(0);
                                $tr.find('td:eq(7) ').text(tamount);
                                return false;
                            }
                            else if (parseFloat(credit) == parseFloat(tamount.replace("-",""))) {

                                var totalamount = parseFloat(tamount) + parseFloat(credit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                            else {
                                var totalamount = parseFloat(tamount) + parseFloat(credit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                        }
                        else {
                            $tr.find('td:eq(7) ').text(tamount);
                        }
                    }
                    else {
                        var prevamount = prev.find('td:eq(7)').text();
                        if (credit != "") {
                            if (parseFloat(credit) > parseFloat(prevamount.replace("-",""))) {
                                alert("Value Exceeds");
                                $tr.find('td:eq(3) input[type="text"]').val(0);
                                $tr.find('td:eq(7) ').text(prevamount);
                                return false;
                            }
                            else if (parseFloat(credit) == parseFloat(prevamount)) {

                                var totalamount = parseFloat(prevamount) + parseFloat(credit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                            else {
                                var totalamount = parseFloat(prevamount) + parseFloat(credit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                        }
                        else {
                            $tr.find('td:eq(7) ').text(prevamount);
                        }
                    }
                     var difference=$tr.find('td:eq(7)').text();
                     if (difference != "0") {
                        $tr.find('td:eq(9)').text("Not Tallied");

                    }
                    else {
                        $tr.find('td:eq(9)').text("Tallied");
                    }
                });
                $('#tblGrid').on("keyup", ".tbldebit", function () {
                    var $tr = $(this).closest('tr');
                    var prev = $tr.prev();

                    var lcybls = $tr.find('td:eq(5) ').text();
                    var tamount = $tr.find('td:eq(6) ').text();
                    var debit = $tr.find('td:eq(4) input[type="text"]').val();
                    var total = $('#ContentPlaceHolder1_txtgridval').val();
                       var difference=$tr.find('td:eq(7)').text();
                    if (prev.length == "0") {

                        if (debit != "") {
                            if (parseFloat(debit) > parseFloat(tamount)) {
                                alert("value exceeds");
                                $tr.find('td:eq(4) input[type="text"]').val(0);
                                $tr.find('td:eq(7) ').text(tamount);
                                return false;
                            }
                            else if (parseFloat(debit) == parseFloat(tamount)) {

                                var totalamount = parseFloat(tamount) - parseFloat(debit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                            else {
                                var totalamount = parseFloat(tamount) - parseFloat(debit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                        }
                        else {
                            $tr.find('td:eq(7) ').text(tamount);
                        }
                    }
                    else {
                        var prevamount = prev.find('td:eq(7)').text();
                        if (debit != "") {
                            if (parseFloat(debit) > parseFloat(prevamount)) {
                                alert("Value Exceeds");
                                $tr.find('td:eq(4) input[type="text"]').val(0);
                                $tr.find('td:eq(7) ').text(prevamount);
                                return false;
                            }
                            else if (parseFloat(debit) == parseFloat(prevamount)) {

                                var totalamount = parseFloat(prevamount) - parseFloat(debit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                            else {
                                var totalamount = parseFloat(prevamount) - parseFloat(debit);
                                $tr.find('td:eq(7) ').text(totalamount);
                            }
                        }
                        else {
                            $tr.find('td:eq(7) ').text(prevamount);
                        }
                    }
                    if (difference != "0") {
                        $tr.find('td:eq(9)').text("Not Tallied");

                    }
                    else {
                        $tr.find('td:eq(9)').text("Tallied");
                    }
                    //                    

                });
                function addrow() {
                
                    var MyRows = $('#tblGrid').find('tbody').find('tr');
                    for (var i = 0; i < MyRows.length; i++) {
                        if (i == MyRows.length -1) {
                        
                            var branchcode = $(MyRows[i]).find('td:eq(0)').text();
                            var glcode = $(MyRows[i]).find('td:eq(1)').text();
                            var glname = $(MyRows[i]).find('td:eq(2)').text();
                            var credit = $(MyRows[i]).find('td:eq(3) input[type="text"]').val();
                            var debit = $(MyRows[i]).find('td:eq(4) input[type="text"]').val();
                            var lcybls = $(MyRows[i]).find('td:eq(5) ').text();
                            var totalamount = $(MyRows[i]).find('td:eq(6) ').text();
                            var totalDIFFERENCE = $(MyRows[i]).find('td:eq(7) ').text();
                            var txndate = $(MyRows[i]).find('td:eq(8) input[type="text"]').val();
                            var remarks = $(MyRows[i]).find('td:eq(9) ').text();
                            var other_remarks = $(MyRows[i]).find('td:eq(10) input[type="text"]').val();
                            i=MyRows.length+1;
                            $('#ContentPlaceHolder1_txtgridval').val(totalamount);
                            if (credit != "0" || debit != "0" && totalDIFFERENCE != "0") {


                                $("#tblGrid > tbody").append("<tr class='tblGridsplitcls' height='15px;' id=" + i + " ><td style='width: auto' align='center'>" + branchcode + "</td><td style='width: auto' align='center'>" + glcode + "</td><td style='width: auto' align='center'>" + glname + "</td> <td style='width: auto' align='center'><input type='text'    value='" + 0 + "' id='tblcredit" + i + "' class='tblcredit'/></td><td style='width: auto' align='center'><input type='text'  value='" + 0 + "' id='tbldebit" + i + "' class='tbldebit'/></td>  <td style='width: auto' align='center'>" + lcybls + "</td><td style='width: auto' align='center'>" + totalamount + "</td><td style='width: auto' align='center'>" + totalDIFFERENCE + "</td><td style='width: auto' align='center'><input type='text' value='" + txndate + "' id='tbltxndate" + i + "' class='tbltxndate'/></td> <td style='width: auto' align='center' id='tblremarks" + i + "' class='tblremarks' > " + remarks + "</td><td style='width: auto' align='center'><input type='text'  id='tblothrremarks" + i + "' class='tblothrremarks'/></td> <td><button type='button' class='btnDelete' style='background-color:#2F90AF;color:white;border:1px;width:78px;height:15px;'>Delete</button></td></tr>");

                            }
                            else if (totalDIFFERENCE == "0") {
                                return false;
                            }
                            else {
                                alert("Please enter Credit or Debit Amount");
                            }
                            $(".tbltxndate").datepicker();
                        }
                    }
                }

                function edit1row($tr) {
                 $(".tbltxndate").datepicker();
                    $('#ContentPlaceHolder1_texttotalvalue').val("");
                    var GLEntry = {};
                    var GLEntrys = new Array();
                    GLEntry.branchcode = $tr.find('td:eq(0)').text();
                    GLEntry.glcode = $tr.find('td:eq(1)').text();
                    GLEntry.glname = $tr.find('td:eq(2)').text();
                    GLEntry.credit = $tr.find('td:eq(3)').text();
                    GLEntry.debit = $tr.find('td:eq(4)').text();
                    //var lcymovement = $tr.find('td:eq(5)').text();
                    GLEntry.lcybls = $tr.find('td:eq(5)').text();
                    GLEntry.txndate = $tr.find('td:eq(6)').text();
                    GLEntrys.push(GLEntry);

                    PageMethods.GetServerDate(JSON.stringify(GLEntrys), function OnSuccess(amount) {
                       

                            $('#ContentPlaceHolder1_texttotalvalue').val(amount);
                            var totalamount = $('#ContentPlaceHolder1_texttotalvalue').val();
                            $(".tbltxndate").datepicker();
                            var branchcode = $tr.find('td:eq(0)').text();
                            var glcode = $tr.find('td:eq(1)').text();
                            var glname = $tr.find('td:eq(2)').text();
                            var credit = $tr.find('td:eq(3)').text();
                            var debit = $tr.find('td:eq(4)').text();
                            //var lcymovement = $tr.find('td:eq(5)').text();
                            var lcybls = $tr.find('td:eq(5)').text();
                            var txndate = $tr.find('td:eq(6)').text();
                            var MyRows = $('#tblGrid').find('tbody').find('tr');

                             
                            var i = MyRows.length + 1;
                            $('#ContentPlaceHolder1_txtgridval').val(totalamount);
                            $("#tblGrid > tbody").append("<tr class='tblGridsplitcls' height='15px;' id=" + i + " ><td style='width: auto' align='center'>" + branchcode + "</td><td style='width: auto' align='center'>" + glcode + "</td><td style='width: auto' align='center'>" + glname + "</td> <td style='width: auto' align='center'><input type='text'  value='" + 0 + "' id='tblcredit" + i + "' class='tblcredit'/></td><td style='width:auto' align='center'><input type='text'  value='" + 0 + "' id='tbldebit" + i + "' class='tbldebit'/></td>  <td style='width: auto' align='center'>" + lcybls + "</td> <td style='width: auto' align='center'>" + totalamount + "</td><td style='width: auto' align='center'></td><td style='width: auto' align='center'><input type='text' value='" + txndate + "' id='tbltxndate" + i + "' class='tbltxndate'/></td> <td style='width: auto' align='center' id='tblremarks" + i + "' class='tblremarks' ></td><td style='width: auto' align='center' ><input type='text'  id='tblothrremarks" + i + "' class='tblothrremarks'/></td> <td><button type='button' class='btnDelete' style='background-color:#2F90AF;color:white;border:1px;width:78px;height:15px;'>Delete</button></td></tr>");

                            $('.tblremarks').text("Not Tallied");
                           $(".tbltxndate").datepicker();

                        
                    }, OnFailure);

                }

                function OnFailure(error) {
                    //  alert(error);
                }




            });
         
                           
        }
        function GetTableValues() {

            //Create an Array to hold the Table values.
            var GLEntrys = [];
            var tableId = document.getElementById('tblGrid');
            var tBody = tableId.getElementsByTagName('tbody')[0];
            var tableRow = tBody.getElementsByTagName('tr');
            var getsumCredit = 0;
            var getsumDebit = 0;

          
            if (tableRow.length == "0") {
                alert("Please Add the Credit Debit values");
                $("#ContentPlaceHolder1_btnSave").hide();
                $("#ContentPlaceHolder1_btnCancelInt").hide();
                $("#ContentPlaceHolder1_Div1").hide();
                return false;
            }
            else {
                for (var i = 0; i < tableRow.length; i++) {
                    //Reference the Table Row.
                    var row = tableRow[i];

                    //Copy values from Table Cell to JSON object.

                    sumCredit = 0;
                    var GLEntry ={
                   branchcode : row.cells[0].innerHTML,
                    glcode : row.cells[1].innerHTML,
                    glname : row.cells[2].innerHTML,
                  credit : row.cells[3].firstChild.value,
                    debit : row.cells[4].firstChild.value,
                    lcybls : row.cells[5].innerHTML,
                    totalamount : row.cells[6].innerHTML,
                    totaldifference : row.cells[7].innerHTML,
                    valudedate : row.cells[8].firstChild.value,
                    remarks : row.cells[9].innerHTML,
                    otherremarks : row.cells[10].firstChild.value,
                  
                    }
                    getsumCredit = parseFloat(getsumCredit) + parseFloat(row.cells[3].firstChild.value);
                    getsumDebit = parseFloat(getsumDebit) + parseFloat(row.cells[4].firstChild.value);

                    GLEntrys.push(GLEntry);
                }
                var tot = getsumCredit - getsumDebit;
                $('#ContentPlaceHolder1_texttotalvalue').val(tot);

                $('#ContentPlaceHolder1_txtgetJsonvalue').val(JSON.stringify(GLEntrys));
            }
        }
        function GetSelectedValues() {
            var chkboxrowcount = $("#<%=GridviewChecker.ClientID%> input[id*='checkData']:checkbox:checked").size();

            if (chkboxrowcount == 0) {

                alert("Please Select at least One Record");

                return false;

            }

            return true;
                   }
    </script>
     
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: inherit; width: 100%" cellpadding="2"
                cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        GL Tally Manual Recon
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
                                        <tr>
                                            <td>
                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                            </td>
                                            <td width="100%" background="Images/cureve_03.jpg" align="left">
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
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lbltxndate" runat="server" Text="Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                               
                                                                <asp:TextBox ID="txtStartTxnDate" runat="server" AutoCompleteType="Disabled" Width="150px"
                                                                    CssClass="txtStartTxnDate" ToolTip="Uniqueid"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblGL_INPUT" runat="server" Text="GL INPUT" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlGlinput" runat="server" CssClass="ddl" ToolTip="GL INPUT"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblBranch_Name" runat="server" Text="Branch Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlBranchName" runat="server" CssClass="ddl" ToolTip="branch Name"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblStatus" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                    <asp:ListItem Value="Y" Text="Yes"> </asp:ListItem>
                                                                   <%-- <asp:ListItem Value="1" Text="No"></asp:ListItem>--%>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>                                               
                                                      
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
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnFilter" OnClick="btnFilter_Click" runat="Server" Text="Filter"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                            
                                                            <asp:Button ID="btnAuthorize" runat="server" OnClick="btnAuthorize_Click"  Text="Authorize" OnClientClick="return GetSelectedValues();"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                                     <asp:Button ID="btnDeAuthorize"  runat="server"   OnClick="btnDeAuthorize_Click" Text="De-Authorize"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"  OnClientClick="return GetSelectedValues();"
                                                    Height="26px" Width="80px"></asp:Button>
                                                     
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 20%" align="center">
                             <%--   padding-bottom: 14px;--%>
                                    <div id="Div2" runat="server" style="overflow: auto; position: relative; width: auto; height: auto; margin-left:auto;margin-right:auto;
                                        overflow-y: scroll; text-align: left;">
                                        <asp:GridView ID="GridTxnSplit" runat="server" style="  width: auto; height: auto; margin-left:auto;margin-right:auto;"  AutoGenerateColumns="False"
                                            GridLines="Vertical"
                                            CellPadding="5" CssClass="mGrid" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="BRANCH_CODE" SortExpression="BRANCH_CODE" HeaderText="BRANCH_CODE"
                                                    ReadOnly="true" ControlStyle-CssClass="branchcode"></asp:BoundField>
                                                <asp:BoundField DataField="GL_CODE" SortExpression="GL_CODE" HeaderText="GL_CODE"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="GL_NAME" SortExpression="GL_NAME" HeaderText="GL_NAME"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="CREDIT" SortExpression="CREDIT" HeaderText="CREDIT" ReadOnly="true">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DEBIT" SortExpression="DEBIT" HeaderText="DEBIT" ReadOnly="true">
                                                </asp:BoundField>
                                               <%-- <asp:BoundField DataField="LCY_MOVEMENT" SortExpression="LCY_MOVEMENT" HeaderText="LCY_MOVEMENT"
                                                    ReadOnly="true"></asp:BoundField>--%>
                                                <asp:BoundField DataField="LCY_BALANCE" SortExpression="LCY_BALANCE" HeaderText="LCY_BALANCE"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="TXN" SortExpression="TXN" DataFormatString="{0:dd/MM/yyyy}"
                                                    HeaderText="TXN" ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="REMAINING_BALANCE" SortExpression="REMAINING_BALANCE"
                                                    HeaderText="REMAINING_BALANCE" ReadOnly="true"></asp:BoundField>
                                                 <asp:BoundField DataField="MANUAL_STATUS" SortExpression="MANUAL_STATUS"
                                                    HeaderText="STATUS" ReadOnly="true"></asp:BoundField>
                                               
                                          
                                               
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        Edit
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnEdit1" runat="server" Text="Edit"  CssClass="redbtnbig btnEdit" BackColor="transparent"  
                                                            BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                                                     
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                   <asp:Button ID="btnAddRow" runat="server" Text="Add Row" CssClass="bluebtn" BackColor="transparent"
                                        BorderStyle="None" BorderColor="transparent"></asp:Button>
                                </td>
                                 
                            </tr>
                         
                            <tr>
                                <td style="width: 20%"  align="center">
                                    <div id="Div1" runat="server" style="overflow: auto; position: relative; width: auto; height: 200px; overflow-y: scroll; text-align: left;">
                                        
                                       </br>
                                        <table align="center" id="tblGrid" border="1" style="margin-left:auto; margin-right:auto; cursor: pointer;  position: relative;" class="mGrid">
                                            <thead>
                                                <tr>
                                                  
                                                     <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        BRANCH_CODE
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        GL_CODE
                                                    </th>
                                                     <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        GL_NAME
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        CREDIT
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        DEBIT
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        LCY_BALANCE
                                                    </th>
                                                      <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        TOTAL_AMOUNT
                                                    </th>
                                                     <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        DIFFERENCE
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                       VALUE_DATE
                                                    </th>
                                                      <th class="" style="width: auto; border: 0; color: white" align="center">
                                                       REMARKS
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                        OTHER_REMARKS
                                                    </th>
                                                    <th class="" style="width: auto; border: 0; color: white" align="center">
                                                    DELETE
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody class="td">
                                            </tbody>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                               <tr>
                                            <td colspan="3" align="center">
                                              
                                            
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" OnClientClick="return GetTableValues();"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>

                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                       
                                                     
                                            </td>
                                        </tr>
                              <tr>
                                <td style="width: 20%" align="center">
                                    <div id="Div3" runat="server" style="overflow: auto; position: relative; width: 800px; height: auto;
                                        overflow-y: scroll; text-align: left;">
                                        <asp:GridView ID="GridviewChecker" runat="server" Width="800px" AutoGenerateColumns="False"
                                            GridLines="Vertical"
                                            CellPadding="5" CssClass="mGrid" EmptyDataText="No Records Found">
                                            <Columns>
                                                  <asp:TemplateField HeaderText="Select Data">  
                    <EditItemTemplate>  
                        <asp:CheckBox ID="checkData" runat="server" />  
                    </EditItemTemplate>  
                    <ItemTemplate>  
                        <asp:CheckBox ID="checkData" runat="server" />  
                    </ItemTemplate>  
                </asp:TemplateField>  
                                                <asp:BoundField DataField="BRANCH_CODE" SortExpression="BRANCH" HeaderText="BRANCH"
                                                    ReadOnly="true" ControlStyle-CssClass="branchcode"></asp:BoundField>
                                                <asp:BoundField DataField="GL_CODE" SortExpression="GL_CODE" HeaderText="GL_CODE"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="GL_NAME" SortExpression="GL_NAME" HeaderText="GL_NAME"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="CREDIT" SortExpression="CREDIT" HeaderText="CREDIT" ReadOnly="true">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DEBIT" SortExpression="DEBIT" HeaderText="DEBIT" ReadOnly="true">
                                                </asp:BoundField>
                                               <%-- <asp:BoundField DataField="LCY_MOVEMENT" SortExpression="LCY_MOVEMENT" HeaderText="LCY_MOVEMENT"
                                                    ReadOnly="true"></asp:BoundField>--%>
                                                <asp:BoundField DataField="LCY_BALANCE" SortExpression="LCY_BALANCE" HeaderText="LCY_BALANCE"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="TXN" SortExpression="TXN"
                                                    HeaderText="TXN" ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="MANUAL_STATUS" SortExpression="MANUAL_STATUS"
                                                    HeaderText="STATUS" ReadOnly="true"></asp:BoundField>                                            
                                           <asp:BoundField DataField="TXN_DATE" SortExpression="TXN_DATE"
                                                    HeaderText="TXN_DATE" ReadOnly="true"></asp:BoundField>
                                               <%-- <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        Edit
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnEdit1" runat="server" Text="Edit"  CssClass="redbtnbig btnEdit" BackColor="transparent"   
                                                            BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                                                     
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                
                      <input type="hidden" name="GLEntryJSON" runat="server"/>
                    <asp:TextBox ID="txtgridval" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtgetJsonvalue" runat="server"></asp:TextBox>
                    
                     <asp:TextBox ID="texttotalvalue" runat="server"></asp:TextBox>
                    <asp:HiddenField ID="hfTxnSplitOriginNewVal" runat="server" />
                </tr>
            </table>
          
        </ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>
