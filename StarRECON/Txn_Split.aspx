<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Txn_Split.aspx.cs" Inherits="StarRecon.Txn_Split" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $(document).ready(function () {
                $('#<%=txtgridval.ClientID%>').hide();
                $('#Div1').hide();
                $('#<%=txtfilterAmount.ClientID%>').hide();
                var amount = $('#<%=txtfilterAmount.ClientID%>').val();
                $('#tblGrid').on("keyup change", ".tblamount", function () {
                    var txtBox1 = $('#<%=grvFilter.ClientID%>').find('input[type="text"]');
                    var fixedTxnAmount = txtBox1.val();
                    var MyRows = $('#tblGrid').find('tbody').find('tr');
                    var tAmount = 0;
                    for (var i = 0; i < MyRows.length; i++) {

                        tAmount += parseFloat(($(MyRows[i]).find('td:eq(3) input[type="text"]').val() ? $(MyRows[i]).find('td:eq(3) input[type="text"]').val() : 0));
                    }
               
                    var TOT = amount - tAmount;
                    txtBox1.val(TOT);
                });

                $('#<%=btnFilter.ClientID%>').click(function () {
                    if ($("#<%= txtUnique_Id.ClientID %>").val() == "" || $("#<%= txtUnique_Id.ClientID %>").val() == null) {
                        alert("Please Enter Txn_Unique_id");
                        return false;
                    }
                    else {
                        return true;
                    }
                });

                $("#tblGrid").on('click', '.btnDelete', function () {

                    $(this).closest('tr').remove();
                    var txtBox1 = $('#<%=grvFilter.ClientID%>').find('input[type="text"]');
                    var fixedTxnAmount = txtBox1.val();
                    var MyRows = $('#tblGrid').find('tbody').find('tr');
                    var tAmount = 0;
                    for (var i = 0; i < MyRows.length; i++) {

                        tAmount += parseFloat(($(MyRows[i]).find('td:eq(3) input[type="text"]').val() ? $(MyRows[i]).find('td:eq(3) input[type="text"]').val() : 0));

                    }
                    var TOT = amount - tAmount;
                    txtBox1.val(TOT);
                });
                $('#<%=btnAddRow.ClientID%>').click(function () {
                    $('#Div1').show();
                    emptyrow();
                    return false;
                });

                var row_i = 0;
                function emptyrow() {
                    row_i++;
                    var MyRows = $('table#tblBinGrid').find('tbody').find('tr');
                    for (var i = 0; i < MyRows.length; i++) {
                        var tdate = $(MyRows[i]).find('td:eq(2)').text();
                        var tAcNum = $(MyRows[i]).find('td:eq(3)').text();
                        var tAmount = $(MyRows[i]).find('td:eq(4) input[type="text"]').val();

                        var tRefNum = $(MyRows[i]).find('td:eq(5)').text();
                        $("#tblGrid > tbody").append("<tr class='tblGridsplitcls' height='15px;' id=" + row_i + " ><td style='width: 5%' align='center'><input type='checkbox'   checked onclick='return false;'/></td><td style='width: 20%' align='center'>" + tdate + "</td><td style='width: 20%' align='center'>" + tAcNum + "</td><td style='width: 20%' align='center'><input type='text' value='" + tAmount + "' id='tblinput" + row_i + "' class='tblamount'/></td><td style='width: 20%' align='center'>" + tRefNum + "</td><td><button type='button' class='btnDelete' style='background-color:#2F90AF;color:white;border:1px;width:78px;height:15px;'>Delete</button></td></tr>");
                    }
                }

            });
        }
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        //        function BtnFilterfn() {
        //            var Msg = '';
        //            var Count = 1;


        //            if ($("#<%= txtUnique_Id.ClientID %>").val() =="" || $("#<%= txtUnique_Id.ClientID %>").val() ==null ) {
        //                Msg = Msg + Count + '. Please Enter Transaction Unique Id' + '\n';
        //                Count++;
        //            }

        //            if (Msg != '') {
        //                alert(Msg);
        //                return false;
        //            }
        //            else
        //                return true;
        //        
        //        }
        function GetTableValues() {
            document.getElementById('info').innerHTML = "";
            var myTab = document.getElementById('tblGrid');
            document.getElementById('<%=hfTxnSplitOriginNewVal.ClientID%>').value = document.getElementById('ContentPlaceHolder1_grvFilter_TextBox1_0').value;
            if (myTab.rows.length > 1) {
                for (i = 1; i < myTab.rows.length; i++) {
                    var objCells = myTab.rows.item(i).cells;
                    for (var j = 0; j < objCells.length; j++) {
                        if (j == '3') {
                            var txtcell = objCells.item(j).firstChild.value;
                            info.innerHTML = info.innerText + '|' + txtcell;
                        }
                    }

                    var tblData = info.innerHTML;
                    $('#<%=txtgridval.ClientID%>').val(tblData);
                }
            }
            else {
                alert('Please Click Split Row Button');
                return false;
            }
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
                        Transaction Split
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
                                                                <asp:Label ID="lblState_Encolect" runat="server" Text="State Encolect" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlEntity" runat="server" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTxn_Uid" runat="server" Text="Txn_Unique_Id" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtUnique_Id" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Uniqueid"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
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
                                                <%--   <asp:Button ID="btnSplit" OnClick="btnSplit_Click" runat="Server" Text="Split" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>   
                                                --%>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" OnClientClick="return GetTableValues();"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnException" OnClick="btnException_Click" runat="server" Text="Move To Exception"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Style="width: 123px; background-size: 100% 100%;"></asp:Button>
                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 20%" align="center">
                                    <div style="position: relative; padding-top: 5px; ">
                                        <asp:Label ID="lblENCOLLECT" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                            Text="STATEMENT CHILD TRANSACTIONS :" runat="server" Style="width: 600px;"></asp:Label>
                                    </div>
                                    <div id="Div2" style="overflow: auto; position: relative; width: 600px; height: 70px; overflow-y: scroll;
                                        text-align: left;">
                                        <asp:GridView ID="GridTxnSplit" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                            Width="100%" CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical"
                                            EmptyDataText="No records Found" DataKeyNames="TXN_UNIQUE_ID">
                                            <HeaderStyle Wrap="false" />
                                            <%-- OnRowCancelingEdit="GridTxnSplit_RowCancelingEdit"
                                            OnRowDeleting="GridTxnSplit_RowDeleting" OnRowEditing="GridTxnSplit_RowEditing"
                                            OnRowUpdating="GridTxnSplit_RowUpdating"--%>
                                            <Columns>
                                                <asp:BoundField DataField="TXN_UNIQUE_ID" SortExpression="TXN_UNIQUE_ID" HeaderText="TXN UNIQUE ID"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="T_DATE" SortExpression="T_DATE" DataFormatString="{0:dd/MM/yyyy}"
                                                    HeaderText="DATE" ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="REFNUM" SortExpression="REFNUM" HeaderText="REF NUM" ReadOnly="true">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT_SOURCE" HeaderText="AMOUNT SOURCE">
                                                </asp:BoundField>
                                                <%-- <asp:CommandField ShowEditButton="true" />
                                                <asp:CommandField ShowDeleteButton="true" />--%>
                                            </Columns>
                                            <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <p id="info">
                                    </p>
                                    <asp:Button ID="btnAddRow" runat="server" Text="Split Row" CssClass="bluebtn" BackColor="transparent"
                                        BorderStyle="None" BorderColor="transparent"></asp:Button>
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 840px; padding-bottom: 14px;
                                        text-align: left;">
                                        <asp:GridView ID="grvFilter" runat="server" Width="840px" AutoGenerateColumns="False"
                                            OnDataBound="grvFilter_DataBound" GridLines="Vertical" CellPadding="5" CssClass="mGrid"
                                            EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <table cellpadding="0" id="tblBinGrid" cellspacing="0" width="100%" border="0">
                                                            <tr class="nr">
                                                                <td style="width: 5%" align="center">
                                                                    <asp:CheckBox ID="chkTxnT1" runat="server" CssClass="cbl" Checked="true" onclick="return false;" />
                                                                </td>
                                                                <td style="width: 20%; overflow: auto;" id="tdStatus" runat="server">
                                                                    <%#Eval("T_NO")%>
                                                                </td>
                                                                <td style="width: 15%" align="left" id="tdSize" runat="server">
                                                                    <%#Eval("T_DATE")%>
                                                                </td>
                                                                <td style="width: 20%" align="center">
                                                                    <%#Eval("T_ACC_NO")%>
                                                                </td>
                                                                <td style="width: 20%" align="center">
                                                                    <asp:TextBox ID="TextBox1" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                        CssClass="txt" ToolTip="Uniqueid" Value='<%#Eval("T_AMT")%>' ReadOnly="true"></asp:TextBox>
                                                                </td>
                                                                <td style="width: 20%" align="center">
                                                                    <%#Eval("T_REFNUM")%>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                    <HeaderTemplate>
                                                        <table id="Table1" class="" runat="server" cellpadding="0" cellspacing="0" width="100%"
                                                            border="0">
                                                            <tr class="">
                                                                <td class="" style="width: 10%; border: 0; color: white" align="center">
                                                                    &nbsp;
                                                                </td>
                                                                <td class="" style="width: 20%; border: 0; color: white" align="left">
                                                                    Txn Unique ID
                                                                </td>
                                                                <td class="" style="width: 10%; border: 0; color: white" align="left">
                                                                    Date
                                                                </td>
                                                                <td class="" style="width: 20%; border: 0; color: white" align="left">
                                                                    Acc Number
                                                                </td>
                                                                <td class="" style="width: 20%; border: 0; color: white" align="right">
                                                                    Amount
                                                                </td>
                                                                <td class="" style="width: 20%; border: 0; color: white" align="right">
                                                                    Ref Number
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>

                                        <td align="center">
                                            <div id="Div1" style=" position: relative; width: 840px; padding-bottom: 14px; 
                                                text-align: left;">
                                                <%--<table class="tblGridsplit" id="tblGrid"  cellpadding="0" cellspacing="0" width="100%"
                                                            border="0">--%>
                                                <table align="center" id="tblGrid" border="1" style="cursor: pointer; " class="mGrid">
                                                    <thead>
                                                        <tr>
                                                            <th class="" style="width: 5%; border: 0; color: white" align="center">
                                                                &nbsp;
                                                            </th>
                                                            <th class="" style="width: 10%; border: 0; color: white" align="center">
                                                                Date
                                                            </th>
                                                            <th class="" style="width: 10%; border: 0; color: white" align="center">
                                                                Acc Number
                                                            </th>
                                                            <th class="" style="width: 10%; border: 0; color: white" align="center">
                                                                Amount
                                                            </th>
                                                            <th class="" style="width: 10%; border: 0; color: white" align="center">
                                                                Ref Number
                                                            </th>
                                                            <th class="" style="width: 5%; border: 0; color: white" align="center">
                                                            </th>
                                                        </tr>
                                                    </thead>
                                                    <tbody class="td">
                                                    </tbody>
                                                </table>
                                            </div>
                                        </td>
                            </tr>
                        </table>
                    </td>
                    <asp:TextBox ID="txtgridval" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtfilterAmount" runat="server"></asp:TextBox>
                    <asp:HiddenField ID="hfTxnSplitOriginNewVal" runat="server" />
                </tr>
            </table>
            <%-- <div id="Div2" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lbl" Height="30px" Width="861px"
                                Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
