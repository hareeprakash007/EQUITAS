<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BRManual.aspx.cs" Inherits="StarRECON.BRManual" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="Scripts/Sorter.js" type="text/javascript"></script>
    <script src="Scripts/quicksearch.js" type="text/javascript"></script>
    <script type="text/javascript" src="Scripts/jquery.searchabledropdown.js"></script>
    <script type="text/javascript">



        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=gvTxn] tr:not(th)", {
                    'testQuery': function (query, txt, row) {
                        console.log('>>>', query, txt, row);
                        if ($('.search_textbox').eq(i).attr('placeholder') == "TXN_UNIQUE_ID") {
                            return $(row).children(":eq(" + 1 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "TXN_DATE") {
                            return $(row).children(":eq(" + 2 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "SET_DATE") {
                            return $(row).children(":eq(" + 3 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "DESCRIPTION") {
                            return $(row).children(":eq(" + 4 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "ACC_NO") {
                            return $(row).children(":eq(" + 5 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "CR_AMT") {
                            return $(row).children(":eq(" + 6 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "ACCOUNT_TIT") {
                            return $(row).children(":eq(" + 7 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "TXN_LIT") {
                            return $(row).children(":eq(" + 8 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "CHEQUE_NO") {
                            return $(row).children(":eq(" + 9 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "DR_AMT") {
                            return $(row).children(":eq(" + 10 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "CLOSING_BL") {
                            return $(row).children(":eq(" + 11 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "ORGIN") {
                            return $(row).children(":eq(" + 12 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "BRANCH") {
                            return $(row).children(":eq(" + 13 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "ENTITY") {
                            return $(row).children(":eq(" + 14 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "DRCR_FLAG") {
                            return $(row).children(":eq(" + 15 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                    }
                });
            });

            var parameter = Sys.WebForms.PageRequestManager.getInstance();

            parameter.add_endRequest(function () {

                $('.search_textbox').each(function (i) {

                    $(this).quicksearch("[id*=gvTxn] tr:not(:has(th))", {
                        'testQuery': function (query, txt, row) {
                            return $(row).children(":eq(" + (i + 1) + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                    });
                });

            });
        });
       
    </script>
    <%--<script type="text/javascript">
         $(function () {
             $('.search_textbox1').each(function (i) {
                 $(this).quicksearch("[id*=GridView1] tr:not(th)", {
                     'testQuery': function (query, txt, row) {
                         return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                     }
                 });
             });

             var parameter = Sys.WebForms.PageRequestManager.getInstance();

             parameter.add_endRequest(function () {

                 $('.search_textbox1').each(function (i) {

                     $(this).quicksearch("[id*=GridView1] tr:not(th)", {
                         'testQuery': function (query, txt, row) {
                             return $(row).children(":eq(" + i + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;

                         }
                     });
                 });

             });
         });
       
    </script>--%>
    <script type="text/javascript">
        $(function () {
            $('.search_textbox1').each(function (i) {
                $(this).quicksearch("[id*=GridView1] tr:not(th)", {
                    'testQuery': function (query, txt, row) {
                        if ($('.search_textbox1').eq(i).attr('placeholder') == "TXN_UNIQUE_ID") {

                            return $(row).children(":eq(" + 1 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "RECEIPT_NO") {
                            return $(row).children(":eq(" + 2 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "ACC_NO") {
                            return $(row).children(":eq(" + 3 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "TXN_DATE") {
                            return $(row).children(":eq(" + 4 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "DR_AMT") {
                            return $(row).children(":eq(" + 5 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "ORGIN") {
                            return $(row).children(":eq(" + 6 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "CR_AMT") {
                            return $(row).children(":eq(" + 7 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "SET_DATE") {
                            return $(row).children(":eq(" + 8 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "DESCRIPTION") {
                            return $(row).children(":eq(" + 9 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "ACCOUNT_TIT") {
                            return $(row).children(":eq(" + 10 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "TXN_LIT") {
                            return $(row).children(":eq(" + 11 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "CHEQUE_NO") {
                            return $(row).children(":eq(" + 12 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "CLOSING_BL") {
                            return $(row).children(":eq(" + 13 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "ENTITY") {
                            return $(row).children(":eq(" + 14 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox1').eq(i).attr('placeholder') == "DRCR_FLAG") {
                            return $(row).children(":eq(" + 15 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }

                    }
                });
            });

            var parameter = Sys.WebForms.PageRequestManager.getInstance();

            parameter.add_endRequest(function () {

                $('.search_textbox1').each(function (i) {
                    $(this).keyup(function () { console.log('test'); });

                    console.log($("[id*=GridView1] tr:not(:has(th))"), $("[id*=GridView1] tr:not(:has(th))").length);
                    $(this).quicksearch("[id*=GridView1] tr:not(:has(th))", {
                        'testQuery': function (query, txt, row) {

                            return $(row).children(":eq(" + (i + 1) + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                    });
                });

            });
        });
       
    </script>
    <%--    <script type="text/javascript">
        $(function () {
            $('.search_textbox').each(function (i) {
                $(this).quicksearch("[id*=GridView2] tr:not(th)", {
                    'testQuery': function (query, txt, row) {
                        if ($('.search_textbox').eq(i).attr('placeholder') == "Id") {
                            return $(row).children(":eq(" + 0 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "Name") {
                            return $(row).children(":eq(" + 1 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                        else if ($('.search_textbox').eq(i).attr('placeholder') == "Country") {
                            return $(row).children(":eq(" + 2 + ")").text().toLowerCase().indexOf(query[0].toLowerCase()) != -1;
                        }
                    }
                });
            });
        });
    </script>--%>
    <script type="text/javascript">

    $(document).ready(function () {
        $("#<%= txtSearch.ClientID %>").bind('paste', function (e) {
            var text = e.event;
            alert(text);
        })
    });
    var tempManualBRChildObjA = {};
    var tempManualBRChildObjB = {};

    var tempManualBRObj = [];
    var tempManualBRChildObj = {};
    var tempManualBRChildObj2 = {};

    function CheckAllProject(altmsg) {
        var dataGrid = document.getElementById("ContentPlaceHolder1_gvTxn");
        var rows = dataGrid.rows;
        for (var index = 0; index < rows.length; index++) {
            var checkBox = $('#ContentPlaceHolder1_gvTxn_chkSelect_' + index);
            var ischeckd = checkBox.prop('checked');
            if (ischeckd)
                $(checkBox).closest('tr').find('td').addClass('rowColor');
        }
        var dataGrid = document.getElementById("ContentPlaceHolder1_GridView1");
        var rows = dataGrid.rows;
        for (var index = 0; index < rows.length; index++) {
            var checkBox = $('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + index);
            var ischeckd = checkBox.prop('checked');
            if (ischeckd)
                $(checkBox).closest('tr').find('td').addClass('rowColor');
        }
        var uni = document.getElementById("ContentPlaceHolder1_txtSearch").value;
        Search_GridviewPostBack(uni);
        alert(altmsg);
    }

    function someFunction() {
        var temp;
        temp = document.getElementById("ContentPlaceHolder1_ddlTxnNature").value;
        if (temp == "A") {
            document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = '';
            document.getElementById("<%= rbMatchtype.ClientID %>").style.display = 'none';
        }
        else {
            document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = 'none';
            document.getElementById("<%= rbMatchtype.ClientID %>").style.display = '';

        }
        var uni = document.getElementById("ContentPlaceHolder1_txtSearch").value;
        Search_GridviewPostBack(uni);
    }
    function trimChar(str, char) {
        var start = 0;
        var end = str.length;
        end -= 1;
        while (str[start] == char) {
            start++;
        }
        while (str[end] == char) {
            end--;
        }
        return (start > 0 || end < str.length - 1) ? str.substr(start, end - start + 1) : str;
    }

   function checkAll_gvTxn(objRef) 
{
 

var GridView = objRef.parentNode.parentNode.parentNode;
var Total = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
	
var uni = document.getElementById("<%= hdnStmtUnique.ClientID %>").value;
var entity = document.getElementById("<%= hdnStmt_entity.ClientID %>").value;
var txnlitt = document.getElementById("<%= hdngvtidfr.ClientID %>").value;
var DRCRR = document.getElementById("<%= hdngvtcrdb.ClientID %>").value;
var remarkk = document.getElementById("<%= hdngvtremark.ClientID %>").value;
var inputList = GridView.getElementsByTagName("input");
  
	for (var i = 0; i < inputList.length; i++) 
	{
		var row = inputList[i].parentNode.parentNode;
		if (inputList[i].type == "checkbox" && objRef != inputList[i])
		{
			var count = 0;
			var Amount = 0;
			var Unique = (row.cells[1].innerText);
			var DRCR = (row.cells[16].innerText);
			var entity_val = (row.cells[15].innerText);
			var txnlit = (row.cells[8].innerText);
            
			//var remark = $("input[id*=remark]"); 
			var remark = row.cells[19].children[0].value;
			var rowIndex = row.rowIndex - 2;
			if (DRCR == "C") 
			{
				Amount = parseFloat(row.cells[7].innerText);
				if (Amount == 0) 
				{
					Amount = parseFloat(row.cells[11].innerText);
					DRCR = "D";
					console.log(Amount, DRCR);
				}
			} else if (DRCR == "D") 
			{
				Amount = parseFloat(row.cells[11].innerText);
				if (Amount == 0)
				{
					Amount = parseFloat(row.cells[7].innerText);
					DRCR = "C";
					console.log(Amount, DRCR);
				}
			}
			if (objRef.checked) 
			{
				if (inputList[i].checked == true) 
				{
               $('#ContentPlaceHolder1_gvTxn_chkSelect_' + rowIndex).closest('tr').find('td').addClass('rowColor');
                    continue;
                }
				else
				{
				var cnt = parseInt(document.getElementById("ContentPlaceHolder1_lblcount").innerHTML);

				if (Total != null)
				{

                        inputList[i].checked = true;
				
                     							tempManualBRChildObjA[Unique] = (DRCR == "D") ? (-1 * Amount) : Amount;
							$('#ContentPlaceHolder1_gvTxn_chkSelect_' + rowIndex).closest('tr').find('td').addClass('rowColor');
							if (DRCR == "D")
							{
								Total += Amount;
								console.log(Total);
								count = cnt + 1;
							} 
							else 
							{
								Total -= Amount;
								count = cnt + 1;
								console.log(Total);
							}
							if (uni == null && uni == "") 
							{
								uni = uni;
							} 
							else 
							{
								uni = uni + "," + Unique;
							}
							tempManualBRChildObj[Unique] = remark;
							txnlitt = txnlitt + txnlit + ",";
							DRCRR = DRCRR + DRCR + ",";
							//remarkk = remarkk + remark + ",";
							if (remarkk == null && remarkk == "") 
							{
								remarkk = remarkk;
							} 
							else 
							{
								remarkk = remarkk + "," + remark;
							}

				}
				}
			}
			
			else 
			{
			
             if (inputList[i].checked == true) 
			 {
				delete tempManualBRChildObjA[Unique];
				console.log([Unique]);
                inputList[i].checked=false;
                 var cnt = parseInt(document.getElementById("ContentPlaceHolder1_lblcount").innerHTML);
				$('#ContentPlaceHolder1_gvTxn_chkSelect_' + rowIndex).closest('tr').find('td').removeClass('rowColor');
				if (DRCR == "D")
				{
					Total -= Amount;
					count = cnt - 1;
				} 
				else 
				{
					Total += Amount;
					count = cnt - 1;
				}
				if (!uni.endsWith(','))
				{
					uni = uni;
					txnlitt = txnlitt + ",";
					DRCRR = DRCRR + ",";
					//remarkk = remarkk + remark + ",";
				}
					delete tempManualBRChildObj[Unique];
					uni = uni.replace(Unique, "");
					uni = uni.replace(",,", ",");
					txnlitt = txnlitt.replace(txnlit + ",", "");
					DRCRR = DRCRR.replace(DRCR + ",", "");
					if (!remarkk.endsWith(',')) 
					{
						remarkk = remarkk;
					}
					remarkk = remarkk.replace(remark, "");
					remarkk = remarkk.replace(",,", ",");
				}
                else{
                $('#ContentPlaceHolder1_gvTxn_chkSelect_' + rowIndex).closest('tr').find('td').removeClass('rowColor');
                continue;
                }
            }
			document.getElementById("ContentPlaceHolder1_hdnStmtUnique").value = trimChar(uni, ',');
			document.getElementById("ContentPlaceHolder1_hdnStmt_entity").value = entity_val;
			document.getElementById("ContentPlaceHolder1_hdnStmtCount").value = count;
			document.getElementById("ContentPlaceHolder1_lblcount").innerHTML = count;
			document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML = Total.toFixed(2);
			document.getElementById("ContentPlaceHolder1_hdnStmtAmount").value = Total.toFixed(2);
			document.getElementById("ContentPlaceHolder1_hdngvtcrdb").value = DRCRR;
			document.getElementById("ContentPlaceHolder1_hdngvtidfr").value = txnlitt;
			document.getElementById("ContentPlaceHolder1_hdngvtremark").value = trimChar(remarkk, ',');
			console.log('>hdngvtremark', document.getElementById("ContentPlaceHolder1_hdngvtremark").value);
			//document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = 'none';
			var stmamt = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
			var ledgeramt = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);
			var dummystmttotal = 0;
			dummystmttotal = (stmamt < 0) ? stmamt * -1 : stmamt;
			dummystmttotal = stmamt;
			var dummylegtotal = 0;
			dummylegtotal = (ledgeramt < 0) ? ledgeramt * -1 : ledgeramt;
			dummylegtotal = ledgeramt;
			var totaldiff = dummystmttotal - dummylegtotal;
			//document.getElementById("ContentPlaceHolder1_Label3").innerHTML = totaldiff.toFixed(2);
			//document.getElementById("ContentPlaceHolder1_hdnAmtDiffer").value = totaldiff.toFixed(2);
			totaldiff22();
		}
	}
}




    function GetSelectedStmtUnique(row) {
        var row = row.parentNode.parentNode;
        var rowIndex = row.rowIndex -1;

        //var checkBox = row.cells[0];
        // var checkBox = $('#gvTxn_chkSelect_' + rowIndex);
        var getCurrentRowId = row.firstElementChild.firstElementChild.id;
        var checkBox = $('#'+getCurrentRowId+'');
      //  var checkBox = $('#ContentPlaceHolder1_gvTxn_chkSelect_' + rowIndex);
        var ischeckd = checkBox.prop('checked');
        var count = 0;
        var Amount = 0;
        var Unique = (row.cells[1].innerText);
        var DRCR = (row.cells[16].innerText);
        var entity_val = (row.cells[15].innerText);
        var txnlit = (row.cells[8].innerText);
        //var remark = $("input[id*=remark]"); 
        var remark = row.cells[19].children[0].value;

        if (DRCR == "C") {
            Amount = parseFloat(row.cells[7].innerText);

            if (Amount == 0) {
                Amount = parseFloat(row.cells[11].innerText);

                DRCR = "D";
                console.log(Amount, DRCR);
            }
        }
        else if (DRCR == "D") {
            Amount = parseFloat(row.cells[11].innerText);
            if (Amount == 0) {
                Amount = parseFloat(row.cells[7].innerText);
                DRCR = "C";
                console.log(Amount, DRCR);
            }
        }
        
        var Total = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
        var cnt = parseInt(document.getElementById("ContentPlaceHolder1_lblcount").innerHTML);
        var uni = document.getElementById("<%= hdnStmtUnique.ClientID %>").value;
        var entity = document.getElementById("<%= hdnStmt_entity.ClientID %>").value;
        var txnlitt = document.getElementById("<%= hdngvtidfr.ClientID %>").value;
        var DRCRR = document.getElementById("<%= hdngvtcrdb.ClientID %>").value;
        var remarkk = document.getElementById("<%= hdngvtremark.ClientID %>").value;
        // alert(remarkk);
        if (Total != null) {
            if (ischeckd) {
                tempManualBRChildObjA[Unique] = (DRCR == "D") ? (-1 * Amount) : Amount;
                $(checkBox).closest('tr').find('td').addClass('rowColor');
                if (DRCR == "D") {
                    Total += Amount;
                    console.log(Total);
                    count = cnt + 1;
                }
                else {
                    Total -= Amount;
                    count = cnt + 1;
                    console.log(Total);
                }
                if (uni == null && uni == "") {
                    uni = uni;
                }
                else {
                    uni = uni + "," + Unique;
                }

                tempManualBRChildObj[Unique] = remark;

                txnlitt = txnlitt + txnlit + ",";
                DRCRR = DRCRR + DRCR + ",";
                //remarkk = remarkk + remark + ",";
                if (remarkk == null && remarkk == "") {
                    remarkk = remarkk;
                }
                else {
                    remarkk = remarkk + "," + remark;
                }
                $("#ContentPlaceHolder1_gvTxn tbody  tr:eq(1)").before(row);
            }
            else {
                delete tempManualBRChildObjA[Unique];
                console.log([Unique]);
                $(checkBox).closest('tr').find('td').removeClass('rowColor');
                if (DRCR == "D") {
                    Total -= Amount;
                    count = cnt - 1;
                }
                else {
                    Total += Amount;
                    count = cnt - 1;
                }
                if (!uni.endsWith(',')) {
                    uni = uni;
                    txnlitt = txnlitt + ",";
                    DRCRR = DRCRR + ",";
                    //remarkk = remarkk + remark + ",";
                }

                delete tempManualBRChildObj[Unique];

                uni = uni.replace(Unique, "");
                uni = uni.replace(",,", ",");
                txnlitt = txnlitt.replace(txnlit + ",", "");
                DRCRR = DRCRR.replace(DRCR + ",", "");

                if (!remarkk.endsWith(',')) {
                    remarkk = remarkk;
                }
                remarkk = remarkk.replace(remark, "");
                remarkk = remarkk.replace(",,", ",");

                //remarkk = remarkk.replace(remark + ",", "");
            }
            document.getElementById("ContentPlaceHolder1_hdnStmtUnique").value = trimChar(uni, ',');
            document.getElementById("ContentPlaceHolder1_hdnStmt_entity").value = entity_val;
            document.getElementById("ContentPlaceHolder1_hdnStmtCount").value = count;
            document.getElementById("ContentPlaceHolder1_lblcount").innerHTML = count;
            document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML = Total.toFixed(2);
            document.getElementById("ContentPlaceHolder1_hdnStmtAmount").value = Total.toFixed(2);
            document.getElementById("ContentPlaceHolder1_hdngvtcrdb").value = DRCRR;
            document.getElementById("ContentPlaceHolder1_hdngvtidfr").value = txnlitt;
            document.getElementById("ContentPlaceHolder1_hdngvtremark").value = trimChar(remarkk, ',');

            console.log('>hdngvtremark', document.getElementById("ContentPlaceHolder1_hdngvtremark").value);
            //document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = 'none';

            var stmamt = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
            var ledgeramt = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);
            var dummystmttotal = 0;
              dummystmttotal = (stmamt < 0) ? stmamt * -1 : stmamt;
            dummystmttotal = stmamt;
            var dummylegtotal = 0;
             dummylegtotal = (ledgeramt < 0) ? ledgeramt * -1 : ledgeramt;
            dummylegtotal = ledgeramt;

            var totaldiff = dummystmttotal - dummylegtotal;

            //document.getElementById("ContentPlaceHolder1_Label3").innerHTML = totaldiff.toFixed(2);
            //document.getElementById("ContentPlaceHolder1_hdnAmtDiffer").value = totaldiff.toFixed(2);
            totaldiff22();
        }
    }
       


function checkAll_GridView1(objRef1)
 {
 
	    var GridView = objRef1.parentNode.parentNode.parentNode.parentNode;
	    var Total = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);
        var uni = document.getElementById("<%= hdnLedgerUnique.ClientID %>").value;
        var entity = document.getElementById("<%= hdnLedger_entity.ClientID %>").value;
        var txnlitt = document.getElementById("<%= hdngv1idfr.ClientID %>").value;
        var DRCRR = document.getElementById("<%= hdngv1crdr.ClientID %>").value;
        var remarkk = document.getElementById("<%= hdngv1remark.ClientID %>").value;           
        var inputList = GridView.getElementsByTagName("input");
		for (var i = 0; i < inputList.length; i++) 
		{
			var row = inputList[i].parentNode.parentNode;
			if (inputList[i].type == "checkbox" && objRef1 != inputList[i])
			{
           
				var count = 0;
				var Amount = 0;
				var Unique = (row.cells[1].innerText);
				var DRCR = (row.cells[16].innerText);
				var txnlit = (row.cells[9].innerText);
				var entity_val = (row.cells[15].innerText);
				var remark = row.cells[19].children[0].value;
				var rowIndex = row.rowIndex - 1;
				if (DRCR == "C") {
					Amount = parseFloat(row.cells[7].innerText);
					}
					else if (DRCR == "D") {
						Amount = parseFloat(row.cells[5].innerText);
					}     
					if (objRef1.checked) 
					{
						if (inputList[i].checked == true) 
						{
                         $('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + rowIndex).closest('tr').find('td').addClass('rowColor');

							continue;
                           
						}
						else
						{
							 var cnt = parseInt(document.getElementById("ContentPlaceHolder1_Label1").innerHTML);
							if (Total != null)
						{

							inputList[i].checked = true;
							tempManualBRChildObjB[Unique] = (DRCR == "D") ? (-1 * Amount) : Amount;
							$('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + rowIndex).closest('tr').find('td').addClass('rowColor');

									if (DRCR == "D")
									{
										Total += Amount;
										count = cnt + 1;
									}
									else 
									{
										Total -= Amount;
										count = cnt + 1;
									}
									tempManualBRChildObj2[Unique] = remark;
									uni = uni + Unique + ",";
									txnlitt = txnlitt + txnlit + ",";
									DRCRR = DRCRR + DRCR + ",";
									//remarkk = remarkk + remark + ",";
								if (remarkk == null && remarkk == "")
								{
									remarkk = remarkk;
								}
								else 
								{
									remarkk = remarkk + "," + remark;
								}
						}
						}
						}
					else 
					{
						//var cnt = parseInt(document.getElementById("ContentPlaceHolder1_Label1").innerHTML);
						if (inputList[i].checked == true) 
						{
                        delete tempManualBRChildObjB[Unique];
							inputList[i].checked=false;
                             var cnt = parseInt(document.getElementById("ContentPlaceHolder1_Label1").innerHTML);
							$('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + rowIndex).closest('tr').find('td').removeClass('rowColor');
	
						  if (DRCR == "D") {
								Total -= Amount;
								count = cnt - 1;
							}
							else {
								Total += Amount;
								count = cnt - 1;
							}
							if (!uni.endsWith(',')) {
								uni = uni + ",";
								txnlitt = txnlitt + ",";
								DRCRR = DRCRR + ",";
								remarkk = remarkk + remark + ",";
							}
							delete tempManualBRChildObj2[Unique];
							
							uni = uni.replace(Unique + ",", "");
							txnlitt = txnlitt.replace(txnlit + ",", "");
							DRCRR = DRCRR.replace(DRCR + ",", "");
							//remarkk = remarkk.replace(remark + ",", "");
							if (!remarkk.endsWith(',')) {
								remarkk = remarkk;
							}
							remarkk = remarkk.replace(remark, "");
							remarkk = remarkk.replace(",,", ",");
						}
                         else{
                         	$('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + rowIndex).closest('tr').find('td').removeClass('rowColor');
	
                         continue;
                         }
					}
					document.getElementById("ContentPlaceHolder1_hdnLedgerUnique").value = uni;
					document.getElementById("ContentPlaceHolder1_hdnLedger_entity").value = entity_val;
					document.getElementById("ContentPlaceHolder1_hdnLegerCount").value = count;
					document.getElementById("ContentPlaceHolder1_Label1").innerHTML = count;
					document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML = Total.toFixed(2);
					document.getElementById("ContentPlaceHolder1_hdnLedgerAmount").value = Total.toFixed(2);
					// document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = 'none';
					document.getElementById("ContentPlaceHolder1_hdngv1crdr").value = DRCRR;
					document.getElementById("ContentPlaceHolder1_hdngv1idfr").value = txnlitt;
					document.getElementById("ContentPlaceHolder1_hdngv1remark").value = trimChar(remarkk, ',');

					var stmamt = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
					var ledgeramt = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);
					var dummystmttotal = 0;
					  dummystmttotal = (stmamt < 0) ? stmamt * -1 : stmamt;
					dummystmttotal = stmamt;

					var dummylegtotal = 0;
					 dummylegtotal = (ledgeramt < 0) ? ledgeramt * -1 : ledgeramt;
					dummylegtotal = ledgeramt;
					var totaldiff = dummystmttotal + dummylegtotal;
					// totaldiff = totaldiff * -1;
					// var dummytotal = stmamt + ledgeramt;
					//                var totaldiff = stmamt + ledgeramt;
					//document.getElementById("ContentPlaceHolder1_Label3").innerHTML = totaldiff.toFixed(2);
					//document.getElementById("ContentPlaceHolder1_hdnAmtDiffer").value = totaldiff.toFixed(2);
					totaldiff22();
				}
		}
		}
	
		


    function GetSelectedLedgerUnique(row) {
       $("gvtxn").remove();
        var row = row.parentNode.parentNode;
        var rowIndex = row.rowIndex -1;

        //var checkBox = row.cells[0];
        // var checkBox = $('#gvTxn_chkSelect_' + rowIndex);
      //  var checkBox = $('#ContentPlaceHolder1_GridView1_GridView1chkSelect_' + rowIndex);
      var getCurrentRowId = row.firstElementChild.firstElementChild.id;
      var checkBox = $('#'+getCurrentRowId+'');
        var ischeckd = checkBox.prop('checked');
        var count = 0;
        console.log('>', row.cells);
        var Amount = parseFloat(row.cells[7].innerText);
        var Unique = (row.cells[1].innerText);
        var DRCR = (row.cells[16].innerText);
        var txnlit = (row.cells[9].innerText);
        var entity_val = (row.cells[15].innerText);
        var remark1 = $('#ContentPlaceHolder1_GridView1_remark_' + rowIndex + 'txt');
        // var remark = $("input[id*=remark]");
        var remark = row.cells[19].children[0].value;

        var Total = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);

        var cnt = parseInt(document.getElementById("ContentPlaceHolder1_Label1").innerHTML);
        var uni = document.getElementById("<%= hdnLedgerUnique.ClientID %>").value;
        var entity = document.getElementById("<%= hdnLedger_entity.ClientID %>").value;
        var txnlitt = document.getElementById("<%= hdngv1idfr.ClientID %>").value;
        var DRCRR = document.getElementById("<%= hdngv1crdr.ClientID %>").value;
        var remarkk = document.getElementById("<%= hdngv1remark.ClientID %>").value;
        //  uni = uni + Unique + ",";

        if (DRCR == "C") {
            Amount = parseFloat(row.cells[7].innerText);
        }
        else if (DRCR == "D") {
            Amount = parseFloat(row.cells[5].innerText);
        }
       
        if (Total != null) {
            if (ischeckd) {
                tempManualBRChildObjB[Unique] = (DRCR == "D") ? (-1 * Amount) : Amount;
                $(checkBox).closest('tr').find('td').addClass('rowColor');
                 $("#ContentPlaceHolder1_GridView1 tbody  tr:eq(0)").before(row);
                if (DRCR == "D") {
                    Total += Amount;
                    count = cnt + 1;
                }
                else {
                    Total -= Amount;
                    count = cnt + 1;
                }
                tempManualBRChildObj2[Unique] = remark;
                uni = uni + Unique + ",";
                txnlitt = txnlitt + txnlit + ",";
                DRCRR = DRCRR + DRCR + ",";
                //remarkk = remarkk + remark + ",";
                if (remarkk == null && remarkk == "") {
                    remarkk = remarkk;
                }
                else {
                    remarkk = remarkk + "," + remark;
                }
            }
            else {
              
                $(checkBox).closest('tr').find('td').removeClass('rowColor');
                if (DRCR == "D") {
                    Total -= Amount;
                    count = cnt - 1;
                }
                else {
                    Total += Amount;
                    count = cnt - 1;
                }
                if (!uni.endsWith(',')) {
                    uni = uni + ",";
                    txnlitt = txnlitt + ",";
                    DRCRR = DRCRR + ",";
                    remarkk = remarkk + remark + ",";
                }
                delete tempManualBRChildObj2[Unique];
                  delete tempManualBRChildObjB[Unique];
                uni = uni.replace(Unique + ",", "");
                txnlitt = txnlitt.replace(txnlit + ",", "");
                DRCRR = DRCRR.replace(DRCR + ",", "");
                //remarkk = remarkk.replace(remark + ",", "");
                if (!remarkk.endsWith(',')) {
                    remarkk = remarkk;
                }
                remarkk = remarkk.replace(remark, "");
                remarkk = remarkk.replace(",,", ",");
            }
            document.getElementById("ContentPlaceHolder1_hdnLedgerUnique").value = uni;
            document.getElementById("ContentPlaceHolder1_hdnLedger_entity").value = entity_val;
            document.getElementById("ContentPlaceHolder1_hdnLegerCount").value = count;
            document.getElementById("ContentPlaceHolder1_Label1").innerHTML = count;
            document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML = Total.toFixed(2);
            document.getElementById("ContentPlaceHolder1_hdnLedgerAmount").value = Total.toFixed(2);
            // document.getElementById("<%= RadioButtonList1.ClientID %>").style.display = 'none';
            document.getElementById("ContentPlaceHolder1_hdngv1crdr").value = DRCRR;
            document.getElementById("ContentPlaceHolder1_hdngv1idfr").value = txnlitt;
            document.getElementById("ContentPlaceHolder1_hdngv1remark").value = trimChar(remarkk, ',');

            var stmamt = parseFloat(document.getElementById("ContentPlaceHolder1_lblstmtamt").innerHTML);
            var ledgeramt = parseFloat(document.getElementById("ContentPlaceHolder1_lblledgeramt").innerHTML);
            var dummystmttotal = 0;
              dummystmttotal = (stmamt < 0) ? stmamt * -1 : stmamt;
            dummystmttotal = stmamt;

            var dummylegtotal = 0;
             dummylegtotal = (ledgeramt < 0) ? ledgeramt * -1 : ledgeramt;
            dummylegtotal = ledgeramt;
            var totaldiff = dummystmttotal + dummylegtotal;
            // totaldiff = totaldiff * -1;
            // var dummytotal = stmamt + ledgeramt;
            //                var totaldiff = stmamt + ledgeramt;
            //document.getElementById("ContentPlaceHolder1_Label3").innerHTML = totaldiff.toFixed(2);
            //document.getElementById("ContentPlaceHolder1_hdnAmtDiffer").value = totaldiff.toFixed(2);
            totaldiff22();
        }
    }

    function totaldiff22()
    {
        let stmtAmt = 0;
        var jsonObjA = tempManualBRChildObjA;
        Object.entries(jsonObjA).forEach(([key, value]) => {
            stmtAmt += value;
            console.log(key, value);
        });

        let ledAmt = 0;
        var jsonObjB = tempManualBRChildObjB;
        Object.entries(jsonObjB).forEach(([key, value]) => {
            ledAmt += value
            console.log(key, value);
        });
        console.log('Final: ' + (stmtAmt + ledAmt));
        var tempDiff=stmtAmt + ledAmt;
        document.getElementById("ContentPlaceHolder1_Label3").innerHTML = tempDiff.toFixed(2).replace("-","");
        document.getElementById("ContentPlaceHolder1_hdnAmtDiffer").value = tempDiff.toFixed(2).replace("-","");
    }


    function BeforePaste_Event() {
        event.returnValue = false;
    }





    function Search_Gridview(strKey) {
        var strGV = '<%= gvTxn.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
        var strGV = '<%= GridView1.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }



    function Search_GridviewPostBack(strKey) {
        var tblData = document.getElementById("ContentPlaceHolder1_gvTxn");
        var strData = strKey.toLowerCase().split(" ");
        // var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
        var tblData = document.getElementById("ContentPlaceHolder1_GridView1");
        var strData = strKey.toLowerCase().split(" ");
        // var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }



    </script>
    <script type="text/javascript" language="javascript">
    function pageLoad() {
   var btnfil=false;
        $(".txtDisputeRegDatePick").datepicker();

        $("#<%= txtStartTxnDate.ClientID %>").unbind();
        $("#<%= txtStartTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
               format:"dd/mm/yy",
                onClose: function (selectedDate) {
                    $("#<%= txtEndTxnDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
        $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= txtEndTxnDate.ClientID %>").unbind();
        $("#<%= txtEndTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTxnDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
        $("#<%= txtEndTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });




        $("#<%= btnReset.ClientID %>").click(function () {
            $("#<%= txtStartTxnDate.ClientID %>").val('');
            $("#<%= txtEndTxnDate.ClientID %>").val('');
            $("#<%= txtStartTxnDate.ClientID %>").val('');
            $("#<%= txtStartTxnDate.ClientID %>").val('');


        });
         $("#<%= btnDownload.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlDownloadRpt.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Report Download option.' + '\n';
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
   
  function hide()
  {  
   var MyRows = $('#ContentPlaceHolder1_GridView1').find('tbody').find('tr');
     var table = document.getElementById("ContentPlaceHolder1_GridView1");
        if(table != null)
   {
   for(var i=0; i<MyRows.length; i++){
   if(i>11)
   {
 
   MyRows[i].classList.add("d-none");
       }
   }
   }

    var Rows = $('#ContentPlaceHolder1_gvTxn').find('tbody').find('tr');
     var tbl = document.getElementById("ContentPlaceHolder1_gvTxn");
        if(tbl != null)
   {
   for(var i=0; i<Rows.length; i++){
   if(i>11)
   {
 
   Rows[i].classList.add("d-none");
       }
   }
   }

$(".scrollpane").scroll(function() {

     var $this = $(this);
     var $results =  $('#ContentPlaceHolder1_div1')
     var scrollrows = $('#ContentPlaceHolder1_GridView1').find('tbody').find('tr.d-none');
    if($this.scrollTop() + $this.height() > $results.height() ) 
  {
    for (var i = 0; i < scrollrows.length; i++) {
 if (i <=10)
 {
  scrollrows[i].classList.remove("d-none");
 scrolled = true;
 }
 else{break;}

 }
 
   
 }
 
});
  sectionScroll = function() {
  };
$(".scrollpane1").scroll(function() {
     var $this = $(this);
        var $results =  $('#ContentPlaceHolder1_divTxnRootGrid')
      var scrollrows = $('#ContentPlaceHolder1_gvTxn').find('tbody').find('tr.d-none');  
    if($this.scrollTop() + $this.height() > $results.height() )  
  {
     for (var i = 0; i < scrollrows.length; i++) {
 if (i <=10)
 {
  scrollrows[i].classList.remove("d-none");
 }
 else{
 break;
 }
 }
  }
  });
  }



    function disableautocompletion(id) {

        var catchControl = document.getElementById(id);
        catchControl.setAttribute("autocomplete", "off");
    }
    

    function updateMyRemark(elem, value, type) {
        var tempUniqueId = elem.getAttribute("data-unique-id");
        if (type == "en") {
            if (tempManualBRChildObj.hasOwnProperty(tempUniqueId)) {
                tempManualBRChildObj[tempUniqueId] = value;
            }
        }
        else if (type == "gl") {
            if (tempManualBRChildObj2.hasOwnProperty(tempUniqueId)) {
                tempManualBRChildObj2[tempUniqueId] = value;
            }
        }
    }

    function ManualBRRecon() {

        var jsonObj = tempManualBRChildObj;
        var jsonObj2 = tempManualBRChildObj2;
        var strAppend2 = "";
        var strAppend2_1 = "";
        var txnnature="";

        Object.entries(jsonObj).forEach(([key, value]) => {
            strAppend2 += (value.trim() == "") ? "[NULL]," : value.replace(",", "[COMMA]") + ",";
        });
        Object.entries(jsonObj2).forEach(([key, value]) => {
            strAppend2_1 += (value.trim() == "") ? "[NULL]," : value.replace(",", "[COMMA]") + ",";
        });

        document.getElementById("<%= hdngvtremark.ClientID %>").value = trimChar(strAppend2, ',');
        document.getElementById("<%= hdngv1remark.ClientID %>").value = trimChar(strAppend2_1, ',');
         
         txnnature=document.getElementById("<%= ddlTransactionNature.ClientID %>").value;
         document.getElementById("<%= hdnbrtxnnature.ClientID %>").value =trimChar(txnnature, ',');
         var bkstacc=document.getElementById("<%= ddlAccountNo.ClientID %>").value;
          var englaccacc=document.getElementById("<%= ddAccountNo1.ClientID %>").value;
          document.getElementById("<%= hdnbkstaccno.ClientID %>").value=bkstacc;
          document.getElementById("<%= hdnglenaccno.ClientID %>").value=englaccacc;
        var uniStmt = document.getElementById("<%= hdnStmtUnique.ClientID %>").value;
        var uniLedger = document.getElementById("<%= hdnLedgerUnique.ClientID %>").value;
        var crdrgvt = document.getElementById("<%= hdngvtcrdb.ClientID %>").value.replace(",", "");
        var crdrgv1 = document.getElementById("<%= hdngv1crdr.ClientID %>").value.replace(",", "");
        var typegvt = document.getElementById("<%= hdngvtidfr.ClientID %>").value.replace(",", "");
        var typegv1 = document.getElementById("<%= hdngv1idfr.ClientID %>").value.replace(",", "");
        var difference = document.getElementById("<%= hdnAmtDiffer.ClientID %>").value.replace(",", "").replace("-", "");
        console.log(crdrgvt.indexOf("D"), crdrgv1.indexOf("C"), crdrgv1.indexOf("D"), crdrgvt.indexOf("C"), crdrgvt, crdrgv1,txnnature,document.getElementById("<%= hdnbrtxnnature.ClientID %>").value );
        var txtRemarks = document.getElementById("<%= txtRemarks.ClientID %>").value;
        //console.log('---', document.getElementById("ContentPlaceHolder1_hdngvremark").value, document.getElementById("ContentPlaceHolder1_hdngv1remark").value);

        if (uniStmt.length == 0 && uniLedger.length == 0) {
            alert('Please choose statement/encolect/host');
            return false;
        }
        if (txtRemarks.length == 0) {
            alert('Please enter remark');
            return false;
        }
        if (!((crdrgvt.indexOf("C") > -1 && crdrgv1.indexOf("D") > -1 && txnnature!='1') || (crdrgvt.indexOf("D") > -1 && crdrgv1.indexOf("C") > -1 && txnnature!='1') || (crdrgv1.indexOf("C") > -1 && crdrgv1.indexOf("D") > -1 && txnnature=='1') || (crdrgv.indexOf("C") > -1 && crdrgv.indexOf("D") > -1 && txnnature=='1'))) {
            alert('Credit should be matched with debit');
            return false;
        }
        //            if (typegvt.indexOf("VF") > -1 && typegv1.indexOf("RETAI") > -1 || typegvt.indexOf("RETAI") > -1 && typegv1.indexOf("VF") > -1) {
        //                alert("VF SHOULD NOT BE MATCHED WITH RETAIL");
        //                return false;
        //            }
        if (difference != "0.00") {
            alert("Amount Difference should be zero");
            return false;
        }
        return true;
    }


    function  filterFunction() {
    $('#ContentPlaceHolder1_ddlAccountNo').searchable();
//   $('#ContentPlaceHolder1_ddlAccountNo').change(function () {
//                    $(this).autocomplete('search', '');
//                });
}

function  filterFunction1() {
        $('#ContentPlaceHolder1_ddAccountNo1').searchable();
//   $('#ContentPlaceHolder1_ddAccountNo1').change(function () {
//                    $(this).autocomplete('search', '');
//                });
//}
}
    </script>
    <style type="text/css">
        .d-none
        {
            display: none;
        }
        .scrollpane
        {
            height: 200px;
        }
        .scrollpane1
        {
            height: 200px;
        }
        .rowColor
        {
            background: #E1729B;
        }
        .reportCard
        {
            display: inline-block;
            color: black;
            font-size: 14px;
            width: 230px;
            font-weight: 800;
        }
        .reportCalc
        {
            font-weight: 900;
            font-size: 13px;
            color: #F44336;
        }
        .radioBtn
        {
            color: black;
            font-size: 14px;
            width: 140px;
            font-weight: 800;
            padding-left: 25px;
        }
        .reportDrpdown
        {
            color: #1c1d1d;
            font-size: Small;
            width: 127px;
            padding: 6px;
            border-radius: 5px;
        }
        .txtManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 17px;
            border: 1px solid #000001;
        }
        .txtDisputeRegDatePick
        {
            font-size: 11px;
            font-family: Verdana;
            width: 153px;
            border: 1px solid #000001;
        }
        .ddlManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 19px;
            border: 1px solid #000001;
        }
        .tdth td
        {
            padding: 4px 2px;
            color: #fff;
            background: #2F90AF;
            border: solid 1px #11E6E6;
            font-size: 11px;
            font-weight: bold;
            font-family: Verdana;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 21%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="300px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Filter Condition
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4"
                                        width="100%" height="100%" border="0">
                                        <tr>
                                            <td>
                                                <div style="height: 595px; width: 100%;">
                                                    <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Financial Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlBankType" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                ToolTip="BankType" OnSelectedIndexChanged="ddlBankType_SelectedIndexChanged">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Value Date
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="To"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="lblsearchd" runat="server">
                                                                        <td>
                                                                            Manual Recon Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlManualrecontype" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                OnSelectedIndexChanged="ddlManualrecontype_SelectedIndexChanged" AutoPostBack="true">
                                                                                <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                <asp:ListItem Value="1" Text="Stattement vs Encollect"></asp:ListItem>
                                                                                <asp:ListItem Value="2" Text="Statement vs GL"></asp:ListItem>
                                                                                <asp:ListItem Value="3" Text="BR_Neft"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <%--  <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="Tr6" runat="server">
                                                                        <td>
                                                                            Bank Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                          
                                                                            <asp:DropDownList ID="ddlbankname" runat="server" CssClass="ddlDropDown" ToolTip="Bank Namw"
                                                                                OnSelectedIndexChanged="ddlbankname_SelectedIndexChanged" AutoPostBack="true" >
                                                                                 <asp:ListItem Value="0" Text="Please Select"> </asp:ListItem>
                                                                                <asp:ListItem Value="1" Text="ESFB"></asp:ListItem>
                                                                                <asp:ListItem Value="2" Text="Non ESFB"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                         <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="Tr1" runat="server">
                                                                        <td>
                                                                            Product Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                          
                                                                            <asp:DropDownList ID="ddlProductType" runat="server" CssClass="ddlDropDown" ToolTip="Product Type"
                                                                                OnSelectedIndexChanged="ddlProductType_SelectedIndexChanged" AutoPostBack="true" >
                                                                                 
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Transaction Nature
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTransactionNature" runat="server" CssClass="ddlDropDown"
                                                                                OnSelectedIndexChanged="ddlTransactionNature_SelectedIndexChanged" AutoPostBack="true"
                                                                                ToolTip="Transaction Nature">
                                                                                <asp:ListItem Value="0" Text="All"> </asp:ListItem>
                                                                                <asp:ListItem Value="1" Text="Reversal"></asp:ListItem>
                                                                                <asp:ListItem Value="2" Text="Non Reversal"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="Tr2" runat="server">
                                                                        <td>
                                                                            Statement Account Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                                                <ContentTemplate>
                                                                                    <asp:DropDownList ID="ddlAccountNo" runat="server" CssClass="ddlDropDown" OnSelectedIndexChanged="ddlAccountNo_SelectedIndexChanged"
                                                                                        AutoPostBack="true" ToolTip="Account Number" onclick="filterFunction()">
                                                                                    </asp:DropDownList>
                                                                                </ContentTemplate>
                                                                                <Triggers>
                                                                                    <asp:AsyncPostBackTrigger ControlID="ddlAccountNo" EventName="SelectedIndexChanged" />
                                                                                </Triggers>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="Tr5" runat="server">
                                                                        <td>
                                                                            Encolect/GL Account Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                                                <ContentTemplate>
                                                                                    <asp:DropDownList ID="ddAccountNo1" runat="server" OnSelectedIndexChanged="ddlAccountNo1_SelectedIndexChanged"
                                                                                        AutoPostBack="true" CssClass="ddlDropDown" ToolTip="Account Number" onclick="filterFunction1()">
                                                                                    </asp:DropDownList>
                                                                                </ContentTemplate>
                                                                                <Triggers>
                                                                                    <asp:AsyncPostBackTrigger ControlID="ddAccountNo1" EventName="SelectedIndexChanged" />
                                                                                </Triggers>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <%--       <tr style="hei
                                                        ght: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Network Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlNetworkName" runat="server" CssClass="ddlDropDown" ToolTip="Network Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <tr id="Tr3" style="height: 10%; width: 100%; width: 100%;" visible="false" runat="server">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Trasaction Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="ddlDropDown" ToolTip="TransactionType">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Device Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlDeviceType" runat="server" CssClass="ddlDropDown" ToolTip="DeviceType">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <%--<tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Trasaction Search From
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTxnSearchFrm" runat="server" CssClass="ddlDropDown" ToolTip="Trasaction Search From" OnSelectedIndexChanged="ddlTxnSearchFrm_SelectedIndexChanged" AutoPostBack="true">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>  --%>
                                                        <%--<tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Bank Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlaccno" runat="server" CssClass="ddlDropDown" ToolTip="Account Number">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <%--<tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="lblsearchd" runat="server">
                                                                        <td>
                                                                            Trasnaction Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltranstype" runat="server" CssClass="ddlDropDown" ToolTip="Account Number">
                                                                             <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                            <asp:ListItem Value="1" Text="Different Entity with Same Amount"></asp:ListItem>
                                                                             <asp:ListItem Value="2" Text="Different Entity with Same Reference1"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <%--<tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr id="Tr1" runat="server">
                                                                        <td>
                                                                            Order by
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlOrderby" runat="server" CssClass="ddlDropDown" ToolTip="Order by">
                                                                             <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                            <asp:ListItem Value="Value_date Asc" Text="Value Date"></asp:ListItem>
                                                                             <asp:ListItem Value="Amount Asc" Text="Amount"></asp:ListItem>
                                                                            //<asp:ListItem Value="DR_CR Asc" Text="D/C"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <%--<tr style="height: 10%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Amount Range
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtAmtFromrng" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="From Range"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtAmtTorng" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="To Range"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>--%>
                                                        <tr align="center">
                                                            <td>
                                                                <table>
                                                                    <tr style="width: 100%;">
                                                                        <td>
                                                                            <%--   <asp:Button ID="btnFilter" runat="Server" Text="Filter" OnClick="btnFilter_Click"
                                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                            </asp:Button>--%>
                                                                            <asp:Button ID="btnReset" runat="Server" Text="Clear" CssClass="redbtn" BackColor="Transparent"
                                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnReset_Click"></asp:Button>
                                                                            <%--  <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export"
                                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                            </asp:Button>--%>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Filter Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="visibility: hidden">
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: px;
                                                                                align: center;">
                                                                                <asp:GridView ID="gvFilterNos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                    CssClass="mGrid" GridLines="Vertical" Width="165px">
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="FIELD_NAME" HeaderText="Field" />
                                                                                        <asp:TemplateField HeaderText="Value">
                                                                                            <ItemTemplate>
                                                                                                <asp:TextBox ID="txtFieldValue" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                    runat="server" CssClass="txtLargeTextBox" MaxLength="20" Width="105px"></asp:TextBox>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; align: center;">
                                                                                <asp:GridView ID="gvTxnPresentAbsent" runat="server" AutoGenerateColumns="False"
                                                                                    CellPadding="4" OnRowDataBound="gvTxnPresentAbsent_RowDataBound" CssClass="tablesorter"
                                                                                    GridLines="Vertical" Width="165px" Visible="false">
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                                                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                                                                        <asp:TemplateField HeaderText="Status">
                                                                                            <ItemTemplate>
                                                                                                <asp:DropDownList ID="ddlTxnPresentAbsent" runat="server" Width="140px" CssClass="ddlDropDown">
                                                                                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Present" Value="P"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Absent" Value="A"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="height: 100%; width: 100%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="100%">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Transaction Details
                                </td>
                            </tr>
                            <tr class="ContainerHeader">
                                <%-- <td style="position:absolute;">
                                
                                </td>--%>
                                <td align="center">
                                    <div style="position: absolute; padding-left: 15px;">
                                        <asp:Label ID="lblStatement" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                            Text="STATEMENT DETAILS :" runat="server"></asp:Label>
                                    </div>
                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                        Text="Search" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtSearch" runat="server" onkeyup="Search_Gridview(this)" AutoPostBack="false"
                                        onkeydown="return (event.keyCode!=13);"></asp:TextBox><br />
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                        border="2" valign="top">
                                        <tr height="100px">
                                            <td align="center" valign="top">
                                                <div id="divTxnRootGrid" runat="server" style="overflow: auto; position: relative;
                                                    width: 1005px; height: 200px; text-align: left; border: 1px solid #2F90AF;" class="scrollpane1">
                                                    <%--       <asp:GridView ID="GridView2" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                                                        runat="server" AutoGenerateColumns="false" OnDataBound="gridview2OnDataBound">
                                                        <Columns>
                                                            <asp:BoundField DataField="Id" HeaderText="Id" ItemStyle-Width="30" />
                                                            <asp:BoundField DataField="Name" HeaderText="Name" ItemStyle-Width="100" />
                                                            <asp:BoundField DataField="Country" HeaderText="Country" ItemStyle-Width="100" />
                                                            <%--    <asp:BoundField DataField="UNIQUE_ID" HeaderText="TXN_UNIQUE_ID" />
                                                            <asp:BoundField DataField="TXN_DATE" HeaderText="TXN_DATE" />
                                                            <asp:BoundField DataField="SET_DATE" HeaderText="SET_DATE" />--%>
                                                    <%--  </Columns>
                                                    </asp:GridView>--%>
                                                    <asp:GridView ID="gvTxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                        AllowPaging="false" OnRowDataBound="gvTxn_RowCreated" OnPageIndexChanging="gvTxn_OnPageIndexChanging"
                                                        OnDataBound="gvTxnOnDataBound" Width="100%" Visible="true">
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CHECK</div>
                                                                    <asp:CheckBox ID="checkAll_gvTxn" runat="server" onclick="checkAll_gvTxn(this);" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" runat="server" onclick="return GetSelectedStmtUnique(this)" />
                                                                    <%--   <asp:HiddenField ID="hdnId" runat="server" Value='<%#Eval("UNIQUE_ID") %>' /> --%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_UNIQUE_ID</div>
                                                                    <asp:TextBox ID="txtUNIQUE_ID" runat="server" placeholder="TXT_UNIQUE_ID" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("UNIQUE_ID") %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_DATE</div>
                                                                    <asp:TextBox ID="txtTXN_DATE" runat="server" placeholder="TXN_DATE" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("TXN_DATE", "{0:dd/MM/yy}")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        SET_DATE/PAYSLIP_DATE</div>
                                                                    <asp:TextBox ID="txtContactName" runat="server" placeholder="SET_DATE" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("SET_DATE", "{0:dd/MM/yy}")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        PAYSLIP_NO/UTR/DESC</div>
                                                                    <asp:TextBox ID="txtDESCRIPTION" runat="server" placeholder="DESCRIPTION" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DESCRIPTION")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        STATUS</div>
                                                                    <asp:TextBox ID="txtCountry" runat="server" placeholder="ENCOLECT_STATUS" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ENCOLECT_STATUS")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ACC_NO</div>
                                                                    <asp:TextBox ID="txtACC_NO" runat="server" placeholder="ACC_NO" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ACC_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CR_AMT/PAYSLIP_AMT</div>
                                                                    <asp:TextBox ID="txtCR_AMT" runat="server" placeholder="CR_AMT" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CR_AMT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ACCOUNT_TIT</div>
                                                                    <asp:TextBox ID="txtACCOUNT_TIT" runat="server" placeholder="ACCOUNT_TIT" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ACCOUNT_TIT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_LIT</div>
                                                                    <asp:TextBox ID="txtTXN_LIT" runat="server" placeholder="TXN_LIT" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("TXN_LIT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CHEQUE_NO</div>
                                                                    <asp:TextBox ID="txtCHEQUE_NO" runat="server" placeholder="CHEQUE_NO" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CHEQUE_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        DR_AMT</div>
                                                                    <asp:TextBox ID="txtDR_AMT" runat="server" placeholder="DR_AMT" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DR_AMT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CLOSING_BL</div>
                                                                    <asp:TextBox ID="txtCLOSING_BL" runat="server" placeholder="CLOSING_BL" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CLOSING_BL")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ORGIN</div>
                                                                    <asp:TextBox ID="txtORGIN" runat="server" placeholder="ORGIN" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ORGIN")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        BRANCH</div>
                                                                    <asp:TextBox ID="txtBRANCH" runat="server" placeholder="BRANCH" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("BRANCH")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ENTITY</div>
                                                                    <asp:TextBox ID="txtENTITY" runat="server" placeholder="ENTITY" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ENTITY")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        DRCR_FLAG</div>
                                                                    <asp:TextBox ID="txtDRCR_FLAG" runat="server" placeholder="DRCR_FLAG" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DRCR_FLAG")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        RECEIPT_NO</div>
                                                                    <asp:TextBox ID="txtRECEIPT_NO" runat="server" placeholder="RECEIPT_NO" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("RECEIPT_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CMS_LOAN_NO</div>
                                                                    <asp:TextBox ID="txtCMS_LOAN_NO" runat="server" placeholder="CMS_LOAN_NO" CssClass="search_textbox"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CMS_LOAN_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        REMARKS</div>
                                                                    <asp:Label ID="Label4" runat="server" Width="100px" Height="17px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="remark" autocomplete="off" runat="server" AutoCompleteType="Disabled"
                                                                        CssClass="txt" ToolTip="add remarks" data-unique-id='<%#Eval("UNIQUE_ID")%>'
                                                                        onkeyup="updateMyRemark(this,this.value,'en')"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>
                                                </div>
                                                <div style="background-color: #2F90AF; width: 1009.34px;" runat="server" id="div4">
                                                    <table style="width: 100%;" border="4">
                                                        <tr>
                                                            <td align="left" style="width: 50%;">
                                                                <asp:Repeater ID="rptPager" runat="server">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkPage" Style="background-color: white; padding: 2px 5px 2px 5px;"
                                                                            runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                                                            Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </td>
                                                            <div style="position: absolute; padding-top: 5px; padding-left: 10px;">
                                                                <asp:Label ID="lblENCOLLECT" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                                    Text="ENCOLLECT OR GL DETAILS :" runat="server"></asp:Label>
                                                            </div>
                                                            <td align="right" style="width: 40%;">
                                                                <span style="color: white;">Total Checked Transaction :</span>
                                                                <asp:Label ID="lblcount" runat="server" ForeColor="White" Text="0"></asp:Label>
                                                                <span style="color: white;">from
                                                                    <%=totalEncolectCount%>
                                                                    record(s)</span>
                                                                <%--<label id="lblcount" runat="server">0</label>--%>
                                                            </td>
                                                            <td align="right" style="width: 10%;">
                                                                <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed"
                                                                    Visible="true">
                                                                    <asp:ListItem Text="10" Value="10" />
                                                                    <asp:ListItem Text="100" Value="100" />
                                                                    <asp:ListItem Text="150" Value="150" />
                                                                    <asp:ListItem Text="200" Value="200" />
                                                                    <asp:ListItem Text="250" Value="250" />
                                                                    <asp:ListItem Text="300" Value="300" />
                                                                    <asp:ListItem Text="350" Value="350" />
                                                                    <asp:ListItem Text="400" Value="400" />
                                                                    <asp:ListItem Text="450" Value="450" />
                                                                    <asp:ListItem Text="500" Value="500" />
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <div id="div1" runat="server" style="overflow: auto; position: relative; width: 1005px;
                                                    text-align: left; border: 1px solid #2F90AF;" class="scrollpane">
                                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                        OnDataBound="GridView1OnDataBound" AllowPaging="false" OnRowDataBound="GridView1_OnRowDataBound"
                                                        OnPageIndexChanging="GridView1_OnPageIndexChanging" Width="100%">
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <%-- <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="GridView1chkSelect" ToolTip="Select View Transaction Status Details" runat="server"
                                                                        OnCheckedChanged="GridView1chkSelect_OnCheckChanged"/>
                                                                         <asp:HiddenField ID="hdID" Value='<%# Eval("UNIQUE_ID") %>' runat="server"  />
                                                                </ItemTemplate>
                                                            </asp:TemplateField> --%>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CHECK</div>
                                                                    <asp:CheckBox ID="checkAll_GridView1" runat="server" onclick="checkAll_GridView1(this);" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="GridView1chkSelect" runat="server" onclick="return GetSelectedLedgerUnique(this)" />
                                                                    <%--<asp:HiddenField ID="hdnId" runat="server" Value='<%#Eval("UNIQUE_ID") %>' />  --%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_UNIQUE_ID</div>
                                                                    <asp:TextBox ID="txtUNIQUE_ID1" runat="server" placeholder="TXN_UNIQUE_ID" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("UNIQUE_ID") %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        REF_NO</div>
                                                                    <asp:TextBox ID="txtBRANCH1" runat="server" placeholder="RECEIPT_NO" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("BRANCH")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ACC_NO</div>
                                                                    <asp:TextBox ID="txtACC_NO1" runat="server" placeholder="ACC_NO" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ACC_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_DATE</div>
                                                                    <asp:TextBox ID="txtTXN_DATE1" runat="server" placeholder="TXN_DATE" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("TXN_DATE", "{0:dd/MM/yy}")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        DR_AMT</div>
                                                                    <asp:TextBox ID="txtDR_AMT1" runat="server" placeholder="DR_AMT" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DR_AMT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ORGIN</div>
                                                                    <asp:TextBox ID="txtORGIN1" runat="server" placeholder="ORGIN" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ORGIN")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <%--                    <asp:TemplateField>       
                                      <HeaderTemplate>
                           <div style="padding-bottom: 5px;border-bottom: 1px solid #11e6e6;margin-bottom: 4px;">ORGIN</div>
                            
                            <asp:TextBox ID="txtORGIN1" runat="server" placeholder="ORGIN" AutoPostBack="true"
                                                                       CssClass="search_textbox" Width="100px" />
                                                    </HeaderTemplate>
                        <ItemTemplate>
                                <%#Eval("ORGIN")%>
                        </ItemTemplate>
                    </asp:TemplateField>   --%>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CR_AMT/PAYSLIP_AMT</div>
                                                                    <asp:TextBox ID="txtCR_AMT1" runat="server" placeholder="CR_AMT" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CR_AMT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        SET_DATE/PAYSLIP_DATE</div>
                                                                    <asp:TextBox ID="txtSET_DATE1" runat="server" placeholder="SET_DATE" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("SET_DATE", "{0:dd/MM/yy}")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        PAYSLIP_NO/UTR/DESC</div>
                                                                    <asp:TextBox ID="txtDESCRIPTION1" runat="server" placeholder="DESCRIPTION" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DESCRIPTION")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        STATUS/DESC</div>
                                                                    <asp:TextBox ID="txtENCOLECT_STATUS1" runat="server" placeholder="ENCOLECT_STATUS"
                                                                        CssClass="search_textbox1" Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ENCOLECT_STATUS")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ACCOUNT_TIT</div>
                                                                    <asp:TextBox ID="txtACCOUNT_TIT1" runat="server" placeholder="ACCOUNT_TIT" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ACCOUNT_TIT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        TXN_LIT</div>
                                                                    <asp:TextBox ID="txtTXN_LIT1" runat="server" placeholder="TXN_LIT" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("TXN_LIT")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CHEQUE_NO</div>
                                                                    <asp:TextBox ID="txtCHEQUE_NO1" runat="server" placeholder="CHEQUE_NO" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CHEQUE_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CLOSING_BL</div>
                                                                    <asp:TextBox ID="txtCLOSING_BL1" runat="server" placeholder="CLOSING_BL" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CLOSING_BL")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        ENTITY</div>
                                                                    <asp:TextBox ID="txtENTITY1" runat="server" placeholder="ENTITY" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("ENTITY")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        DRCR_FLAG</div>
                                                                    <asp:TextBox ID="txtDRCR_FLAG1" runat="server" placeholder="DRCR_FLAG" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("DRCR_FLAG")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        RECEIPT_NO</div>
                                                                    <asp:TextBox ID="txtRECEIPT_NO1" runat="server" placeholder="RECEIPT_NO" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("RECEIPT_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        CMS_LOAN_NO</div>
                                                                    <asp:TextBox ID="txtCMS_LOAN_NO1" runat="server" placeholder="CMS_LOAN_NO" CssClass="search_textbox1"
                                                                        Width="100px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("CMS_LOAN_NO")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div style="padding-bottom: 5px; border-bottom: 1px solid #11e6e6; margin-bottom: 4px;">
                                                                        REMARKS</div>
                                                                    <asp:Label ID="Label4" runat="server" Width="100px" Height="17px" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="remark" autocomplete="off" runat="server" AutoCompleteType="Disabled"
                                                                        CssClass="txt" ToolTip="add remarks" data-unique-id='<%#Eval("UNIQUE_ID")%>'
                                                                        onkeyup="updateMyRemark(this,this.value,'gl')"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>
                                                </div>
                                                <div style="background-color: #2F90AF; width: 1009.34px;" runat="server" id="div2">
                                                    <table style="width: 100%;" border="4">
                                                        <tr>
                                                            <td align="left" style="width: 50%;">
                                                                <asp:Repeater ID="Repeater1" runat="server">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkPage" Style="background-color: white; padding: 2px 5px 2px 5px;"
                                                                            runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                                                            Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </td>
                                                            <td align="right" style="width: 40%;">
                                                                <span style="color: white;">Total Checked Transaction :</span>
                                                                <asp:Label ID="Label1" runat="server" ForeColor="White" Text="0"></asp:Label>
                                                                <span style="color: white;">from
                                                                    <%=totalLedgerCount%>
                                                                    record(s)</span>
                                                                <%--<asp:Label Text="" ID="Label1" runat="server" ForeColor="White"></asp:Label>--%>
                                                                <%-- <label id="Label1">0</label>--%>
                                                            </td>
                                                            <td align="right" style="width: 10%;">
                                                                <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed"
                                                                    Visible="true">
                                                                    <asp:ListItem Text="10" Value="10" />
                                                                    <asp:ListItem Text="100" Value="100" />
                                                                    <asp:ListItem Text="150" Value="150" />
                                                                    <asp:ListItem Text="200" Value="200" />
                                                                    <asp:ListItem Text="250" Value="250" />
                                                                    <asp:ListItem Text="300" Value="300" />
                                                                    <asp:ListItem Text="350" Value="350" />
                                                                    <asp:ListItem Text="400" Value="400" />
                                                                    <asp:ListItem Text="450" Value="450" />
                                                                    <asp:ListItem Text="500" Value="500" />
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                </td>
                                <td align="left" valign="middle" style="background: #def5fd;">
                                    <table>
                                        <td align="right" valign="center">
                                            <tbody>
                                                <tr align="center">
                                                    <td>
                                                        <asp:Label ID="lblStmtAmount" runat="server" Text="Statement Total Amount" CssClass="search reportCard"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblstmtamt" class="reportCalc" runat="server" Text="0"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblledgerAmount" runat="server" Text="Encollect Total Amount" CssClass="search reportCard"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblledgeramt" class="reportCalc" runat="server">0</asp:Label>
                                                        <%--<label id="lblledgeramt" class="reportCalc">0</label>--%>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label2" runat="server" Text="Difference Amount" CssClass="search reportCard"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label3" class="reportCalc" runat="server">0</asp:Label>
                                                        <%--<label id="lblledgeramt" class="reportCalc">0</label>--%>
                                                    </td>
                                                </tr>
                                                <%-- <td>
                                                                        <asp:Label ID="lblstmtunique" runat="server" Text="1253" CssClass="search" Width="150px"
                                                                            ForeColor="blue" Font-Size="Small"></asp:Label>--%>
                                                <%-- </td>--%>
                                                <%-- <td>
                                                                        <asp:Label ID="Label4" runat="server" Text="Entity" Width="50px" CssClass="search" 
                                                                            ForeColor="blue" font-size="14px"></asp:Label>
                                                                            <label id="lblTotal">0</label>
                                                                    </td>--%>
                                                <tr>
                                                    <table>
                                                        <tr>
                                                            <td style="padding-left: 17px;">
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Manual Remarks :" CssClass="search reportCard"
                                                                    Width="140px"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" Enabled="true" Width="200"
                                                                    runat="server" ToolTip="Remarks" TextMode="SingleLine" Height="20px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </tr>
                                                <td id="Td1" visible="false" runat="server">
                                                    <asp:Label ID="lblEntity" runat="server" Text="Entity" CssClass="search reportCard"
                                                        Width="130px"></asp:Label>
                                                </td>
                                                <td id="Td2" visible="false" runat="server">
                                                    <asp:DropDownList ID="ddlTxnNature" runat="server" CssClass="ddl reportDrpdown" onchange="someFunction()">
                                                        <asp:ListItem Text="Please Select" Value="" />
                                                        <asp:ListItem Text="Same Entity" Value="A" />
                                                        <asp:ListItem Text="Different Entity" Value="B" />
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="Td3" visible="false" runat="server">
                                                    <asp:RadioButtonList ID="RadioButtonList1" CssClass="radioBtn" runat="server">
                                                        <asp:ListItem Text="STATEMENT" Value="S"></asp:ListItem>
                                                        <asp:ListItem Text="LEGER" Value="L"> </asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                            </tr>
                            <tr id="Tr4" align="center" visible="false" runat="server">
                                <td>
                                    <asp:Label ID="lblAmountDifference" runat="server" Text="Match Type" CssClass="search reportCard"
                                        Width="130px"></asp:Label>
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbMatchtype" runat="server" RepeatDirection="Horizontal"
                                        Font-Bold="true">
                                        <asp:ListItem Text="1-1" Value="1" style="margin-right: 20px"></asp:ListItem>
                                        <asp:ListItem Text="1-M" Value="2" style="margin-right: 20px"> </asp:ListItem>
                                        <asp:ListItem Text="M-M" Value="3" style="margin-right: 20px"> </asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                        </tbody>
                    </td>
            </table>
            <tr>
                <td colspan="4" align="center">
                    <asp:DropDownList ID="ddlDownloadRpt" runat="server" Width="140px" Height="25px"
                        CssClass="ddlDropDownSmall" ToolTip="Manual Report ">
                        <asp:ListItem Text="Please Select" Value="0" />
                        <asp:ListItem Text=" STATEMENT" Value="1" />
                        <asp:ListItem Text="Encolect_or_GL" Value="2" />
                    </asp:DropDownList>
                    <asp:Button ID="btnDownload" runat="Server" Text="Download " CssClass="bluebtn" BackColor="Transparent"
                        OnClick="btnDownload_Click" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                    <asp:Button ID="btnManualRecon" OnClick="btnManualRecon_Click" OnClientClick="return ManualBRRecon()"
                        runat="Server" Text="Manual Reconciliation" CssClass="bluebtn135" BackColor="Transparent"
                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                    <asp:Button ID="Button1" runat="Server" Text="Clear" CssClass="redbtn" BackColor="Transparent"
                        BorderStyle="None" BorderColor="Transparent" OnClick="btnGridClear_Click"></asp:Button>
                </td>
            </tr>
            </td> </tr> </table> </td> </tr> </table> </td> </tr> </table>
            <asp:HiddenField ID="hdnStmtUnique" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnLedgerUnique" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnStmt_entity" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnLedger_entity" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnStmtAmount" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnLedgerAmount" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnStmtCount" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnLegerCount" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnAmtDiffer" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngvtcrdb" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngv1crdr" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngvtidfr" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngv1idfr" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngvtremark" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdngv1remark" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnbrtxnnature" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnbkstaccno" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnglenaccno" runat="server" Value=""></asp:HiddenField>
        </ContentTemplate>
        <Triggers>
            <%--    <asp:PostBackTrigger ControlID="Btnexport" />--%>
            <asp:PostBackTrigger ControlID="btnDownload"></asp:PostBackTrigger>
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="UserMode" runat="server" />
</asp:Content>
