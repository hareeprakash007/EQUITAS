<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="Config_OutFileDetail.aspx.cs" Inherits="StarRecon.Config_OutFileDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= ddlFieldType.ClientID %>").change(function (event) {

                if ($("#<%= ddlFieldType.ClientID %>").val() == "D") {
                    $('#<%= txtFieldFormat.ClientID %>').removeAttr('disabled', 'disabled');
                    $('#<%= ddlExtDateFormat.ClientID %>').removeAttr('disabled', 'disabled');
                }
                else {
                    $('#<%= txtFieldFormat.ClientID %>').attr('disabled', 'disabled');
                    $('#<%= ddlExtDateFormat.ClientID %>').attr('disabled', 'disabled  ');
                }
            });
        }

        function Validate() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlOutFileType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the OutFile Type' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordType.ClientID %>").val() == "--Select--") {
                Msg = Msg + Count + '. Please select the Record Type' + '\n';
                Count++;
            }
            if ($("#<%= ddlFieldName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Field Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtFieldPlace.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Field Place.' + '\n';
                Count++;
            }

            if ($("#<%= txtFieldStartPos.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Field Start pos.' + '\n';
                Count++;
            }
            if ($("#<%= txtFieldLength.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Field Length.' + '\n';
                Count++;
            }
            if ($("#<%= ddlFieldType.ClientID %>").val() == "D") {
                $("#<%= ddlExtDateFormat.ClientID %>").removeAttr("Disabled", "Disabled");
                //Msg = Msg + Count + '. Please select the Field Type' + '\n';
                //Count++;
                if ($("#<%= txtFieldFormat.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Field Format.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlExtDateFormat.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Date Format' + '\n';
                    Count++;
                }
            }

            //            if ($("#<%= ddlFldManip.ClientID %>").val() == "N") {
            //                Msg = Msg + Count + '. Please select the Field Manip' + '\n';
            //                Count++;
            //            }
            //            if ($("#<%= txtPadding.ClientID %>").val() == "") {
            //                Msg = Msg + Count + '. Enter txt Padding.' + '\n';
            //                Count++;
            //            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }


        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        OutFile Detail
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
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
                                            <td align="left" valign="top">
                                                <table>
                                                    <tr>
                                                        <td style="width: 2%;">
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            OutFile Type
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlOutFileType" Width="116px" runat="server" AutoPostBack="True"
                                                                CssClass="ddl" OnSelectedIndexChanged="ddlOutFileType_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Record Type
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlRecordType" TabIndex="5" runat="server" Width="116px" CssClass="ddl"
                                                                AutoPostBack="true" ToolTip="Record Type">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Field Name
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                     <%--   <td>
                                                            <asp:TextBox ID="txtFieldName" TabIndex="6" runat="server" Width="111px" CssClass="txt"
                                                                ToolTip="Field Name" meta:resourcekey="txtFieldNameResource1" AutoCompleteType="Disabled"
                                                                onfocus="disableautocompletion(this.id);"></asp:TextBox>

                                                        </td>--%>
                                                         <td>
                                                          <asp:DropDownList ID="ddlFieldName" runat="server" Width="116px" TabIndex="10" CssClass="ddl"
                                                                ToolTip="Field Type"></asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Field Place
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtFieldPlace" TabIndex="7" runat="server" Width="111px" CssClass="txt"
                                                                AutoPostBack="True" ToolTip="Field Place" meta:resourcekey="txtFieldPlaceResource1"
                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Field Format
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFieldFormat" TabIndex="11" runat="server" Width="111px" CssClass="txt"
                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" AutoPostBack="True"
                                                                Enabled="false" ToolTip="Field Format" ForeColor="Blue" meta:resourcekey="txtFieldFormatResource1"></asp:TextBox>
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
                                                            <asp:TextBox ID="txtFieldStartPos" TabIndex="8" runat="server" Width="111px" CssClass="txt"
                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" ToolTip="Field Length"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Field Length
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td align="left">
                                                            <asp:TextBox ID="txtFieldLength" TabIndex="9" runat="server" Width="111px" CssClass="txt"
                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" ToolTip="Field Length"></asp:TextBox>
                                                        </td>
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
                                                            <asp:DropDownList ID="ddlFieldType" runat="server" Width="116px" TabIndex="10" CssClass="ddl"
                                                                ToolTip="Field Type">
                                                                <asp:ListItem Text="AlphaNumeric" Value="AlphaNumeric"></asp:ListItem>
                                                                <asp:ListItem Text="Numeric" Value="Numeric"></asp:ListItem>
                                                                <asp:ListItem Text="Date" Value="Date"></asp:ListItem>
                                                                <asp:ListItem Text="SpecialCharacter" Value="SpecialCharacter"></asp:ListItem>
                                                                <asp:ListItem Text="AlphaNumeric-SplChar" Value="AlphaNumeric-SplChar"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Output Format
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlExtDateFormat" runat="server" Width="116px" CssClass="ddl"
                                                                TabIndex="12" Enabled="false">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Field Manip
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td align="left">
                                                            <asp:DropDownList ID="ddlFldManip" runat="server" CssClass="ddl" Width="116px" meta:resourcekey="ddlFldManipResource1"
                                                                TabIndex="18">
                                                                <asp:ListItem Value="N" Text="None"></asp:ListItem>
                                                                <asp:ListItem Value="S" Text="Sum"></asp:ListItem>
                                                                <asp:ListItem Value="C" Text="Count"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                        <td class="lbl">
                                                            Space Padding
                                                        </td>
                                                        <td>
                                                            :
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPadding" TabIndex="16" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                runat="server" Width="111px" CssClass="txt" ToolTip="Space Padding"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            &nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                        </td>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                ToolTip="Financial ID"></asp:TextBox>
                                                            <asp:HiddenField ID="HReason" runat="server" />
                                                            <asp:HiddenField ID="HRemarks" runat="server" />
                                                        </td>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                        </td>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                        </td>
                                                        <td>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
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
                            <tr>
                                <td>
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 40%;">
                                                <table cellspacing="0" style="width: 100%;" cellpadding="0" bgcolor="#ffffff" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                                            </td>
                                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                                background-repeat: repeat-x">
                                                                <div style="width: auto" class="subTitle">
                                                                    Mapped Table(s)</div>
                                                            </td>
                                                            <td style="width: 15px">
                                                                <img height="25" alt="" src="Images/cureve_05.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 51px" valign="top" background="Images/cureve_06.jpg">
                                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 51px" align="center">
                                                                <div id="divTables" runat="server">
                                                                    <asp:RadioButtonList ID="rblTableMap" TabIndex="20" runat="server" CssClass="rbl"
                                                                        AutoPostBack="True" ToolTip="Mapped Table(s)" BorderWidth="1px" BorderStyle="None"
                                                                        BorderColor="Black" meta:resourcekey="rblTableMapResource1">
                                                                    </asp:RadioButtonList>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15px; height: 51px" background="Images/cureve_08.jpg">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 15px" background="Images/cureve_12.jpg">
                                                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                            </td>
                                                            <td style="width: 15px; height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <td style="width: 60%;">
                                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                                            </td>
                                                            <td align="left" background="Images/cureve_03.jpg">
                                                                <div class="subTitle">
                                                                    <asp:Label ID="lblMsg" runat="server" Text="Fields of "></asp:Label>
                                                                    <asp:Label ID="lblTableName" runat="server" ForeColor="#ce181e"></asp:Label>
                                                                </div>
                                                            </td>
                                                            <td>
                                                                <img height="25" alt="" src="Images/cureve_05.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" background="Images/cureve_06.jpg" height="100%">
                                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                                            </td>
                                                            <td>
                                                                <div style="left: 0px; overflow: auto; width: 650px; position: relative; height: 51px"
                                                                    id="div1" align="left" runat="server">
                                                                    <asp:CheckBoxList ID="cblFieldMap" TabIndex="21" runat="server" CssClass="cbl" AutoPostBack="True"
                                                                        ToolTip="Field Name" RepeatDirection="Horizontal" RepeatColumns="4">
                                                                    </asp:CheckBoxList>
                                                                </div>
                                                            </td>
                                                            <td background="Images/cureve_08.jpg">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                                                            </td>
                                                            <td background="Images/cureve_12.jpg">
                                                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                            </td>
                                                            <td>
                                                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="divButtons" runat="server" visible="true">
                                        <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                        <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                        <asp:Button ID="btnInsert" OnClick="btnInsert_Click" runat="server" Text="Insert"
                                            CssClass="bluebtn" OnClientClick="return Validate()" BackColor="Transparent"
                                            ToolTip="Insert" BorderStyle="None" BorderColor="Transparent" meta:resourcekey="btnInsertResource1">
                                        </asp:Button>
                                        <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                            BackColor="Transparent" ToolTip="Save" Visible="False" BorderStyle="None" BorderColor="Transparent"
                                            meta:resourcekey="btnSaveResource1"></asp:Button>
                                        <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                            CssClass="redbtnbig" BackColor="Transparent" ToolTip="Delete" Visible="False"
                                            BorderStyle="None" BorderColor="Transparent" meta:resourcekey="btnDeleteResource1">
                                        </asp:Button>
                                        <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                            CssClass="redbtnbig" BackColor="Transparent" ToolTip="Cancel" BorderStyle="None"
                                            BorderColor="Transparent" meta:resourcekey="btnCancelResource1"></asp:Button>
                                        <asp:Button ID="btnSwap" OnClick="btnSwap_Click" runat="server" Text="Swap Field Palce"
                                            CssClass="bluebtn135" BackColor="Transparent" Visible="false" ToolTip="Swap Field Place"
                                            BorderStyle="None" BorderColor="Transparent" meta:resourcekey="btnSwapResource1">
                                        </asp:Button>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div style="position: relative; overflow: auto; width: 800px; height: 100px;">
                                        <asp:GridView ID="grvFieldStructure" runat="server" CellPadding="7" CssClass="mGrid"
                                            AutoGenerateColumns="false" EnableViewState="true" GridLines="Vertical" EmptyDataText="No Records Found"
                                            OnSelectedIndexChanged="grvFieldStructure_SelectedIndexChanged" OnRowDataBound="grvFieldStructure_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_ID" HeaderText="Fin ID" SortExpression="FIN_ID">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FILEGEN_ID" HeaderText="FILEGEN_ID" SortExpression="FILEGEN_ID">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECORD_TYPE" HeaderText="Record Type" SortExpression="RECORD_TYPE">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_NAME" HeaderText="Field Name" SortExpression="FLD_NAME">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_PLACE" HeaderText="Field Place" SortExpression="FLD_PLACE">
                                                    <ControlStyle Font-Bold="False" />
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_TYPE" HeaderText="Field Type" SortExpression="FLD_TYPE">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_LEN" HeaderText="Field Length" SortExpression="FLD_LEN">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TBL_FLD_MAP" HeaderText="Table Map" SortExpression="TBL_FLD_MAP">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_POSITION" HeaderText="Start Position" SortExpression="FLD_POSITION">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_MANIP" HeaderText="Field Manip " SortExpression="FLD_MANIP">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_FORMAT" HeaderText="Field Format" SortExpression="FLD_FORMAT">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FLD_EXTRACT_FORMAT" HeaderText="Field Extraction Format"
                                                    SortExpression="FLD_EXTRACT_FORMAT">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SPACEPAD" HeaderText="Space Padding" SortExpression="SPACEPAD">
                                                    <ItemStyle Width="110px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                    <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                    </ItemStyle>
                                                </asp:CommandField>
                                                <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                    HeaderText="Delete Status"></asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                            <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                            <PagerStyle BackColor="#ece1e1" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <center>
                                <asp:Label ID="lblOutfiledetailVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                    Width="700" Font-Bold="True" Font-Size="13pt"></asp:Label></center>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
