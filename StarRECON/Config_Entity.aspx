<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_Entity.aspx.cs" Inherits="StarRecon.Config_Entity" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%=DivEntityGrid.ClientID %>").css("width", $(window).width() * 90 / 100 + "px");
            $("#<%=gvEntityConfig.ClientID %>").css("width", $(window).width() * 90 / 100 + "px");

            $('#<%=txtEntityName.ClientID %>').keyup(function () {
                SetTableName();
            });
            $('#<%=btnCancel.ClientID %>').click(function () {
                SetTableName();
            });
            $('#<%=btnShowPopUp.ClientID %>').click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please Select Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtEntityName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtEntityDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter Entity Description.' + '\n';
                    Count++;
                }
                if ($('#<%=chkTblUpload.ClientID %>').prop('checked') == false && $('#<%=chkTblDuplicate.ClientID %>').prop('checked') == false && $('#<%=chkTblPending.ClientID %>').prop('checked') == false && $('#<%=chkTblReconcile.ClientID %>').prop('checked') == false && $('#<%=chkTblReversal.ClientID %>').prop('checked') == false && $('#<%=chkTblException.ClientID %>').prop('checked') == false && $('#<%=chkTblHistory.ClientID %>').prop('checked') == false && $('#<%=chkTblClearing.ClientID %>').prop('checked') == false && $('#<%=chkTblDispute.ClientID %>').prop('checked') == false) {
                    Msg = Msg + Count + '. Select Atleast one table.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
        }
        function SetTableName() {
            var EntityName = $('#<%=txtEntityName.ClientID %>').val();
            var FinId = $('#<%=hfFinId.ClientID %>').val();
            if (FinId == "")
                FinId = $('#<%=hfFinId.ClientID %>').val();
            if (EntityName != "") {
                if ($('#<%=rbtnOurEntity.ClientID%> input:checked').val() == "N") EntityName = "MEMBER"; else EntityName = EntityName.toUpperCase();
                $("#<%=lblchkTblUpload.ClientID %>").text('RECON_' + EntityName + '_UPLOAD_' + FinId);
                $("#<%=lblchkTblDuplicate.ClientID %>").text('RECON_' + EntityName + '_DUPLICATE_' + FinId);
                $("#<%=lblchkTblPending.ClientID %>").text('RECON_' + EntityName + '_PENDING_' + FinId);
                $("#<%=lblchkTblReconcile.ClientID %>").text('RECON_' + EntityName + '_MATCHED_' + FinId);
                $("#<%=lblchkTblReversal.ClientID %>").text('RECON_' + EntityName + '_RVSL_PENDING_' + FinId);
                $("#<%=lblchkTblException.ClientID %>").text('RECON_' + EntityName + '_EXCEPTION_' + FinId);
                $("#<%=lblchkTblHistory.ClientID %>").text('RECON_' + EntityName + '_MATCHED_HIST_' + FinId);
                $("#<%=lblchkTblClearing.ClientID %>").text('RECON_' + EntityName + '_CLEARING_' + FinId);
                $("#<%=lblchkTblDispute.ClientID %>").text('RECON_' + EntityName + '_DISPUTE_' + FinId);
                $("#<%=hflblchkTblUpload.ClientID %>").val('RECON_' + EntityName + '_UPLOAD_' + FinId);
                $("#<%=hflblchkTblDuplicate.ClientID %>").val('RECON_' + EntityName + '_DUPLICATE_' + FinId);
                $("#<%=hflblchkTblPending.ClientID %>").val('RECON_' + EntityName + '_PENDING_' + FinId);
                $("#<%=hflblchkTblReconcile.ClientID %>").val('RECON_' + EntityName + '_MATCHED_' + FinId);
                $("#<%=hflblchkTblReversal.ClientID %>").val('RECON_' + EntityName + '_RVSL_PENDING_' + FinId);
                $("#<%=hflblchkTblException.ClientID %>").val('RECON_' + EntityName + '_EXCEPTION_' + FinId);
                $("#<%=hflblchkTblHistory.ClientID %>").val('RECON_' + EntityName + '_MATCHED_HIST_' + FinId);
                $("#<%=hflblchkTblClearing.ClientID %>").val('RECON_' + EntityName + '_CLEARING_' + FinId);
                $("#<%=hflblchkTblDispute.ClientID %>").val('RECON_' + EntityName + '_DISPUTE_' + FinId);
            }
            else {
                $("#<%=lblchkTblUpload.ClientID %>").text('');
                $("#<%=lblchkTblDuplicate.ClientID %>").text('');
                $("#<%=lblchkTblPending.ClientID %>").text('');
                $("#<%=lblchkTblReconcile.ClientID %>").text('');
                $("#<%=lblchkTblReversal.ClientID %>").text('');
                $("#<%=lblchkTblException.ClientID %>").text('');
                $("#<%=hflblchkTblUpload.ClientID %>").val('');
                $("#<%=hflblchkTblDuplicate.ClientID %>").val('');
                $("#<%=hflblchkTblPending.ClientID %>").val('');
                $("#<%=hflblchkTblReconcile.ClientID %>").val('');
                $("#<%=hflblchkTblReversal.ClientID %>").val('');
                $("#<%=hflblchkTblException.ClientID %>").val('');
                $("#<%=hflblchkTblHistory.ClientID %>").val('');
                $("#<%=hflblchkTblClearing.ClientID %>").val('');
                $("#<%=hflblchkTblDispute.ClientID %>").val('');
            }
        }
        function FillFields(EntityId, EntityName, EntityDesc, EntityType, UploadTbl, ReconcileTbl, PendingTbl, DuplicateTbl, ReversalTbl, ExceptionTbl, FinID, DeleteFlag, is_primary,HistoryTbl,ClearingTbl,DisputeTbl,txnviwer) {
            
            $("#<%=hfEntityId.ClientID %>").val(EntityId);
            $("#<%=txtEntityName.ClientID %>").val(EntityName);
            $("#<%=txtEntityName.ClientID %>").attr('disabled', 'disabled');
            $("#<%=txtEntityDesc.ClientID %>").val(EntityDesc);
            $("#<%=rbtnOurEntity.ClientID %>").find("input[value='" + EntityType + "']").attr("checked", true);
            $("#<%=rbtntranscationviewer.ClientID %>").find("input[value='" + txnviwer + "']").attr("checked", true);
            $("#<%=rbtnIsPrimary.ClientID %>").find("input[value='" + is_primary + "']").attr("checked", true);
           
            SetTableName();
            if (UploadTbl == "") $("#<%=chkTblUpload.ClientID %>").attr("checked", false);
            if (DuplicateTbl == "") $("#<%=chkTblDuplicate.ClientID %>").attr("checked", false);
            if (PendingTbl == "") $("#<%=chkTblPending.ClientID %>").attr("checked", false);
            if (ReconcileTbl == "") $("#<%=chkTblReconcile.ClientID %>").attr("checked", false);
            if (ReversalTbl == "") $("#<%=chkTblReversal.ClientID %>").attr("checked", false);
            if (ExceptionTbl == "") $("#<%=chkTblException.ClientID %>").attr("checked", false);
            if (HistoryTbl == "") $("#<%=chkTblHistory.ClientID %>").attr("checked", false);
            if (ClearingTbl == "") $("#<%=chkTblClearing.ClientID %>").attr("checked", false);
            if (DisputeTbl == "") $("#<%=chkTblDispute.ClientID %>").attr("checked", false);
            $("#<%=ddlFinancialId.ClientID %>").val(FinID);
            
            $("#<%=HDeleteFlag.ClientID %>").val(DeleteFlag);
            var sessval = '<%=Session["MODE"] %>';
            if (sessval == 'M')
                $("#<%=btnShowPopUp.ClientID %>").val('Update');
            if (sessval == 'D')
                $("#<%=btnShowPopUp.ClientID %>").val('Update');
            return false;
        }
        function ClearFields() {
            $("#<%=txtEntityName.ClientID %>").val('');
            $("#<%=txtEntityDesc.ClientID %>").val('');
            $("#<%=rbtnOurEntity.ClientID %>").find("input[value='Y']").attr("checked", true);
            $("#<%=rbtntranscationviewer.ClientID %>").find("input[value='N']").attr("checked", true);
            $("#<%=lblchkTblUpload.ClientID %>").text('');
            $("#<%=lblchkTblDuplicate.ClientID %>").text('');
            $("#<%=lblchkTblPending.ClientID %>").text('');
            $("#<%=lblchkTblReconcile.ClientID %>").text('');
            $("#<%=lblchkTblReversal.ClientID %>").text('');
            $("#<%=lblchkTblException.ClientID %>").text('');
            $("#<%=lblchkTblHistory.ClientID %>").text('');
            $("#<%=lblchkTblClearing.ClientID %>").text('');
            $("#<%=lblchkTblDispute.ClientID %>").text('');
            $("#<%=hflblchkTblUpload.ClientID %>").val('');
            $("#<%=hflblchkTblDuplicate.ClientID %>").val('');
            $("#<%=hflblchkTblPending.ClientID %>").val('');
            $("#<%=hflblchkTblReconcile.ClientID %>").val('');
            $("#<%=hflblchkTblReversal.ClientID %>").val('');
            $("#<%=hflblchkTblException.ClientID %>").val('');
            $("#<%=hflblchkTblHistory.ClientID %>").val('');
            $("#<%=hflblchkTblClearing.ClientID %>").val('');
            $("#<%=hflblchkTblDispute.ClientID %>").val('');
            $("#<%=hfEntityId.ClientID %>").val('');
            $("#<%=chkTblUpload.ClientID %>").attr("checked", true);
            $("#<%=chkTblDuplicate.ClientID %>").attr("checked", true);
            $("#<%=chkTblPending.ClientID %>").attr("checked", true);
            $("#<%=chkTblReconcile.ClientID %>").attr("checked", true);
            $("#<%=chkTblReversal.ClientID %>").attr("checked", true);
            $("#<%=chkTblException.ClientID %>").attr("checked", true);
            $("#<%=chkTblHistory.ClientID %>").attr("checked", true);
            $("#<%=chkTblClearing.ClientID %>").attr("checked", true);
            $("#<%=chkTblDispute.ClientID %>").attr("checked", true);
            $("#<%=ddlFinancialId.ClientID %>").val('0');
            $("#<%=HDeleteFlag.ClientID %>").val('');
            $("#<%=txtEntityName.ClientID %>").removeAttr('disabled');
            $("#<%=btnShowPopUp.ClientID %>").val('Save');
            return false;
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopUpExtender" runat="server" TargetControlID="btnDummy"
                PopupControlID="pnlpopup" CancelControlID="btnCancel" BackgroundCssClass="modalBackground"></ajaxToolkit:ModalPopupExtender>
            <div align="center">
                <table bgcolor="#ffffff" style="position: relative; width: 100%; height: 100%;" border="0"
                    cellpadding="0" cellspacing="0" align="center">
                    <tr>
                        <td>
                            <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                        </td>
                        <td align="left" background="Images/cureve_03.jpg" width="100%">
                            <div class="subTitle">
                                Entity Configuration</div>
                        </td>
                        <td>
                            <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <td background="Images/cureve_06.jpg" height="100%" valign="top">
                            <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                        </td>
                        <td align="left" width="100%" valign="top" align="center">
                            <table style="height: 100%; width: 100%;">
                                <tr>
                                    <td style="overflow: auto; border: 1px solid #000001; background-color: #D6E4E1;
                                        height: 100%; width: 30%;">
                                        <table style="overflow: auto; height: 75%; width: 100%; border-style: none;">
                                            <tr id="trddlFin" runat="server">
                                                <td class="lbl">
                                                    Financial Name
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlFinancialId" TabIndex="2" CssClass="ddl" runat="server"
                                                        Width="150px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Entity Name
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEntityName" onblur="SetTableName();" MaxLength="8" onkeypress="return isAlphabetic(this,event);"
                                                        ToolTip="Entity Name"  AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                        TabIndex="2" runat="server" CssClass="txt" Width="150px" ></asp:TextBox>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Entity Desc
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEntityDesc" MaxLength="300" onkeypress="return isAlphaNumeric(this,event);"
                                                        AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" TabIndex="2"
                                                        runat="server" CssClass="txt" TextMode="MultiLine" Width="150px"></asp:TextBox>
                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Entity Type
                                                </td>
                                                <td>
                                                    <asp:RadioButtonList ID="rbtnOurEntity" TabIndex="3" RepeatDirection="Horizontal"
                                                        runat="server" CssClass="rbl" onclick="SetTableName();" Width="150px">
                                                        <asp:ListItem Text="Internal" Value="Y" Selected="True"></asp:ListItem>
                                                        <asp:ListItem Text="External" Value="N"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Base Entity
                                                </td>
                                                <td>
                                                    <asp:RadioButtonList ID="rbtnIsPrimary" TabIndex="3"  onclick="SetTableName();" RepeatDirection="Horizontal"
                                                        runat="server" CssClass="rbl" Width="150px">
                                                        <asp:ListItem Text="Yes" Value="P"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="S" Selected="True"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>

                                            <tr id="TranscationViewer" runat="server">
                                                <td class="lbl">
                                                    TranscationViewer
                                                </td>
                                                <td>
                                                    <asp:RadioButtonList ID="rbtntranscationviewer" TabIndex="4"  onclick="SetTableName();" RepeatDirection="Horizontal"
                                                        runat="server" CssClass="rbl" Width="150px">
                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>

                                            <tr id="trreason" runat="server">
                                                <td class="lbl">
                                                    Reason
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReason" TabIndex="2" CssClass="ddl" runat="server" Width="150px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr id="trremarks" runat="server">
                                                <td class="lbl">
                                                    Remarks
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" MaxLength="300" onkeypress="return isAlphaNumeric(this,event);"
                                                        AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" TabIndex="2"
                                                        runat="server" CssClass="txt" TextMode="MultiLine" Width="150px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="height: 100%; width: 100%;">
                                        <div style="overflow: auto; height: 200px; width: 100%;">
                                            <table style="height: 100%; width: 100%; border: 1px solid #000001; background-color: #D6E4E1;
                                                border-style: dotted;">
                                                <tr>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Upload Table
                                                    </td>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Pending Table
                                                    </td>
                                                     <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Reconcile Table
                                                    </td>
                                                    
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblUpload" Checked="true" TabIndex="5" runat="server" CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblUpload" Text="" CssClass="lbl" runat="server"></asp:Label>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblPending" Checked="true" TabIndex="7" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblPending" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblReconcile" Checked="true" TabIndex="8" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblReconcile" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    
                                                </tr>
                                                <tr>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Duplicate Table
                                                    </td>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Reversal Table
                                                    </td>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Exception Table
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblDuplicate" Checked="true" TabIndex="6" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblDuplicate" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblReversal" Checked="true" TabIndex="9" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblReversal" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblException" Checked="true" TabIndex="10" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblException" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                  
                                                </tr>
                                                <tr>
                                                <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        History Table
                                                    </td>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px;  color: White">
                                                        Clearing Table
                                                    </td>
                                                    <td class="lbl" style="background-color: #2F90AF; font-weight: bold; width: 250px; color: White">
                                                        Dispute Table
                                                    </td>
                                                    <asp:HiddenField ID="PFinId" runat="server" />
                                                </tr>
                                                <tr>
                                                   <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblHistory" Checked="true" TabIndex="9" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblHistory" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblClearing" Checked="true" TabIndex="10" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblClearing" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                    <td>
                                                        <div style="overflow: auto; width: 250px;">
                                                            <asp:CheckBox ID="chkTblDispute" Checked="true" TabIndex="10" runat="server" Text=""
                                                                CssClass="cbl" />
                                                            <asp:Label ID="lblchkTblDispute" Text="" CssClass="lbl" runat="server"></asp:Label></div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td background="Images/cureve_08.jpg">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                        </td>
                        <td background="Images/cureve_12.jpg">
                            <img height="15" src="Images/cureve_12.jpg" alt="" width="1" />
                        </td>
                        <td>
                            <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <asp:Button ID="btnsv" runat="Server" Text="Authorize" OnClick="btnsv_Click" CssClass="bluebtn"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnShowPopUp" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None" OnClick="btnShowPopUp_Click"></asp:Button>
                            <asp:Button ID="btnDummy" runat="Server" Text="" Style="display: none;" CssClass="bluebtn"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnCncl" runat="Server" Text="Cancel" OnClick="btnCncl_Click" CssClass="redbtnbig"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnClear" runat="Server" Text="Clear" CssClass="redbtnbig" BackColor="Transparent"
                                BorderColor="Transparent" OnClientClick="return ClearFields();" BorderStyle="None">
                            </asp:Button>
                            <asp:Button ID="btnCancel1" runat="Server" Text="Cancel" OnClick="btnCancel1_Click" CssClass="redbtnbig"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <div id="DivEntityGrid" runat="server" style="height: 200px; position: relative;
                                border: solid 1px #2F90AF; overflow: auto; width: 500px;">
                                <asp:GridView ID="gvEntityConfig" DataKeyNames="ENTITY_ID" runat="server" EmptyDataRowStyle-ForeColor="White"
                                    EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-BackColor="#1e7c98" EmptyDataRowStyle-Font-Names="Times New Roman"
                                    EmptyDataRowStyle-Font-Size="14px" EmptyDataText="No Records Found" CssClass="mGrid"
                                    GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false" OnRowDataBound="gvEntityConfig_RowDataBound"
                                    OnRowDeleting="gvEntityConfig_RowDeleting">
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
                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="Entity Id"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity Name"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_DESC" HeaderText="Entity Desc"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_TYPE" HeaderText="Our Entity"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_UPLOAD_TBLNAME" HeaderText="Upload Table"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_RECONCILE_TBLNAME" HeaderText="Reconcile Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_PENDING_TBLNAME" HeaderText="Pending Table"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_DUPLICATE_TBLNAME" HeaderText="Duplicate Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_RVSL_PENDING_TBLNAME" HeaderText="Reversal Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_EXCEPTION_TBLNAME" HeaderText="Exception Table">
                                        </asp:BoundField>
                                       
                                        <asp:BoundField DataField="FIN_ID" HeaderText="Financial Name"></asp:BoundField>
                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status"></asp:BoundField>
                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="DELETE_FLAG" SortExpression="DELETE_FLAG" HeaderText="Deleted/Not Deleted">
                                        </asp:BoundField>                                                                             
                                        <asp:BoundField DataField="is_primary" SortExpression="is_primary" HeaderText="is_primary">
                                        </asp:BoundField>                                        
                                         <asp:BoundField DataField="ENTITY_HISTORY_TBLNAME" HeaderText="History Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_CLEARING_TBLNAME" HeaderText="Clearing Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_DISPUTE_TBLNAME" HeaderText="Dispute Table">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="TXN_VIEWER_FLAG" SortExpression="TXN_VIEWER_FLAG" HeaderText="TXN VIEWER FLAG">
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            <asp:Panel ID="pnlpopup" runat="server" BackColor="White" Height="320px" Width="500px"
                Style="display: none">
                <table width="100%" style="border: Solid 3px #2E8FAF; width: 100%; height: 100%"
                    cellpadding="0" cellspacing="0">
                    <tr style="background-color: #2E8FAF">
                        <td style="height: 10%; color: White; font-weight: bold; font-size: larger" align="center">
                            Source Details
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 100%">
                            <div style="height: 250px; position: relative; width: 480px; border: solid 1px #2F90AF;
                                overflow: auto;" align="center">
                                <asp:GridView ID="gvSourceDetails" Width="480px" runat="server" EmptyDataRowStyle-ForeColor="White"
                                    EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-BackColor="#1e7c98" EmptyDataRowStyle-Font-Names="Times New Roman"
                                    EmptyDataRowStyle-Font-Size="14px" EmptyDataText="No Records Found" CssClass="mGrid"
                                    GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false" OnRowDataBound="gvSourceDetails_RowDataBound">
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="true" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SOURCE_ID" HeaderText="Id"></asp:BoundField>
                                        <asp:BoundField DataField="SOURCE_NAME" HeaderText="Source Name"></asp:BoundField>
                                        <asp:BoundField DataField="SOURCE_DESC" HeaderText="Description"></asp:BoundField>
                                        <asp:BoundField DataField="Flag" HeaderText="Flag"></asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnSave" runat="Server" Text="Map" CssClass="bluebtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnCancel" runat="Server" Text="Cancel" CssClass="redbtnbig" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None"></asp:Button>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblEntityVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="901px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfFinId" runat="server" />
    <asp:HiddenField ID="hfEntityId" runat="server" />
    <asp:HiddenField ID="HDeleteFlag" runat="server" />
    <asp:HiddenField ID="hflblchkTblUpload" runat="server" />
    <asp:HiddenField ID="hflblchkTblDuplicate" runat="server" />
    <asp:HiddenField ID="hflblchkTblPending" runat="server" />
    <asp:HiddenField ID="hflblchkTblReconcile" runat="server" />
    <asp:HiddenField ID="hflblchkTblReversal" runat="server" />
    <asp:HiddenField ID="hflblchkTblException" runat="server" />
    <asp:HiddenField ID="hflblchkTblHistory" runat="server" />
    <asp:HiddenField ID="hflblchkTblClearing" runat="server" />
    <asp:HiddenField ID="hflblchkTblDispute" runat="server" />
</asp:Content>
