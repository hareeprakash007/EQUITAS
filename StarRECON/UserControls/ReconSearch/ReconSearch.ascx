<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ReconSearch.ascx.cs"
    Inherits="StarRecon.UserControls.ReconSearch.ReconSearch" %>
<style type="text/css"> 
   
    
    .TextBox-Search
{
	border: 2px solid #ccc;
	-moz-border-radius: 5px;
	-webkit-border-radius: 5px;
	border-radius: 5px;
	-moz-box-shadow: 2px 2px 3px #666;
	-webkit-box-shadow: 2px 2px 3px #666;
	box-shadow: 2px 2px 3px #666;
	font-size: 12px;
	padding: 4px 7px;
	outline: 0;
	width: 250px;
	height: 18px;
	font-family: Verdana;
	-webkit-appearance: none;
	font-size: 11px;
	font-weight: bold;
	color: Maroon;
	background-color: #D4FFFF;
}

.TextBox-Search:focus
{
	border-color: #000000;
}
    
    .QSGrid-Row-Hand
    {
        height: 20px;
        border-right: solid 0px black;
        border-top: solid 1px #b5c2a9;
        border-left: solid 1px #b5c2a9;
        border-bottom: solid 0px #b5c2a9;
        font-size: 9pt;
        font-family: Arial;
        color: #1a2940;
        background-color: #ffffff;
        cursor: pointer;
    }
    .QSGrid-AlternateRow-Hand
    {
        height: 20px;
        border-right: solid 0px #b5c2a9;
        border-top: solid 1px #b5c2a9;
        border-left: solid 1px #b5c2a9;
        border-bottom: solid 0px #b5c2a9;
        font-size: 10pt;
        font-family: Arial;
        background-color: #f4f2f3;
        cursor: pointer;
        color: #1a2940;
    }
    .Freezing
    {
        height: 20px;
        cellpadding: =="1";border-right:#CAEEFF0pxsolid;border-top:#CAEEFF0pxsolid;border-left:#007c882pxsolid;border-bottom:#CAEEFF0pxsolid;background-color:#007c88;font-family:Arial;font-size:10pt;font-weight:bold;color:#ffffff;/* background-color:skyblue;*/position:relative;top:expression(this.offsetParent.scrollTop);z-index=10;
    }
    .Freezing th a
    {
        text-decoration: none;
    }
    .GVFixedFooter
    {
        /*font-weight:bold; position:relative;background-color:lightblue;*/
        border-right: #b5c2a9 0px solid;
        border-top: #b5c2a9 1px solid;
        border-left: #b5c2a9 1px solid;
        border-bottom: #b5c2a9 0px solid;
        background-color: #436981;
        font-family: Arial;
        font-size: 10pt;
        font-weight: bold;
        color: #dce5c6;
        font-family: Arial;
        position: relative;
        bottom: expression(getScrollBottom(this.parentNode.parentNode.parentNode.parentNode)); /*bottom:expression(getScrollBottom(this.offsetParent));*/
    }
</style>
<script type="text/javascript">

    function SerchEvent(Obj) {
        try {
            SearchTextLostFocus(Obj);
        }
        catch (e) {
        }
    }

    function NewSerchEvent(Obj, sval) {

        try {

            Searchresult(Obj, sval);
        }
        catch (e) {
        }
    }

    function HideGrid(Obj) {
        try {
            SearchGridOnFocus(Obj);
        }
        catch (e) { }
    }


    function getXmlRequestObject() {

        var xmlHttp;
        try {
            xmlHttp = new XMLHttpRequest();     // Firefox, Opera 8.0+, Safari  
        }
        catch (e) {
            try {
                xmlHttp = new ActiveXObject("Msxml2.XMLHTTP");  // Internet Explorer  
            }
            catch (e) {
                try {
                    xmlHttp = new ActiveXObject("Microsoft.XMLHTTP");
                }
                catch (e) {
                    alert("Your browser does not support AJAX!");
                    return false;
                }
            }
        }
        return xmlHttp;
    }

    function ConvertCase(obj, e) {
        var key;
        if (window.event) // IE
        {
            key = e.keyCode;
        }
        else if (e.which) // Netscape/Firefox/Opera
        {
            key = e.which;
        }
        if (key >= 97 && key <= 122) {
            key -= 32;
        }

        if (window.event) // IE
        {
            e.keyCode = key;
        }
        else if (e.which) // Netscape/Firefox/Opera
        {
            e.which = key;
        }

    }




    function QAFun_keyDown(obj, sql, PanelName, BindObj, BindCol, PalGridID, ClearObj, HObj, IsNum, e) {
        try {

            var key;
            if (window.event) // IE
            {
                key = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                key = e.which;
            }

            if (key == 27) {
                if ((document.getElementById(obj).value.length) == 0)
                    document.getElementById(PalGridID).style.visibility = "hidden";
                return false;
            }

            if (key != 16 && key != 36 && key != 35 && key != 9 && key != 17 && key != 91 && key !== 20 && key != 18 && key != 37 && key != 38 && key != 39 && key != 40) {
                BindObjectClear(BindObj, ClearObj, HObj, obj);
            }

            if (IsNum == 1)   // Alpha
            {
                if (!(key >= 65 && key <= 91) && key != 46 && key != 16 && key != 36 && key != 35 && key != 32 && key != 8 && key != 16 && key != 9 && key != 17 && key != 91 && key !== 20 && key != 27 && key != 18 && key != 37 && key != 38 && key != 39 && key != 40) {
                    return false;
                }
            }
            if (IsNum == 2)  // Numeric
            {
                if (!(key >= 48 && key <= 57) && !(key >= 96 && key <= 105) && key != 46 && key != 16 && key != 36 && key != 35 && key != 8 && key != 16 && key != 9 && key != 17 && key != 91 && key !== 20 && key != 27 && key != 18 && key != 37 && key != 38 && key != 39 && key != 40) {
                    return false;
                }
            }

            if (key == 9) {
                selectRecord(obj, PalGridID, BindObj, BindCol, obj, PalGridID, key);
                if (document.getElementById(PalGridID).style.visibility != "hidden")
                    document.getElementById(PalGridID).style.visibility = "hidden";
                var sval = document.getElementById(obj).value;
                NewSerchEvent(obj, sval);
                // SerchEvent(obj)                  
                return true;
            }
            if (key == 13) {
                return false;
            }

            var SearchGrid = document.getElementById("SGrid1_" + obj);
            if (key == 40) {
                for (var inc = 1; inc < SearchGrid.rows.length; inc++) {
                    if (SearchGrid.rows[inc].style.backgroundColor == "skyblue") {
                        if (inc != SearchGrid.rows.length - 1) {
                            if (inc % 2 == 0)
                                SearchGrid.rows[inc].style.backgroundColor = "#f4f2f3";
                            else
                                SearchGrid.rows[inc].style.backgroundColor = "#ffffff";
                            SearchGrid.rows[inc + 1].style.backgroundColor = "skyblue";
                            document.getElementById(PalGridID).scrollTop = 20 + document.getElementById(PalGridID).scrollTop;
                            break;
                        }
                        else
                            SearchGrid.rows[inc].style.backgroundColor = "skyblue";
                    }
                }
                return false;
            }
            else if (key == 38) {
                for (var inc = 1; inc < SearchGrid.rows.length; inc++) {
                    if (SearchGrid.rows[inc].style.backgroundColor == "skyblue") {
                        if (inc != 1) {
                            if (inc % 2 == 0)
                                SearchGrid.rows[inc].style.backgroundColor = "#f4f2f3";
                            else
                                SearchGrid.rows[inc].style.backgroundColor = "#ffffff";
                            SearchGrid.rows[inc - 1].style.backgroundColor = "skyblue";

                            document.getElementById(PalGridID).scrollTop = document.getElementById(PalGridID).scrollTop - 20;
                            break;
                        }
                        else
                            SearchGrid.rows[inc].style.backgroundColor = "skyblue";
                    }
                }
                return false;
            }
        }

        catch (e) {
            //         alert(e.message);
        }

        if (document.getElementById(obj) != null) {
            //alert(document.getElementById(obj).value.length);
            if ((document.getElementById(obj).value.length) == 0)
                document.getElementById(PalGridID).style.visibility = "hidden";
        }
    }
    function QuickAjaxFunction(obj, sql, PanelName, BindObj, BindCol, PalGridID, Qshid, e) {

        try {
            //var key = event.keyCode; 
            var key;
            if (window.event) // IE
            {
                key = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                key = e.which;
            }

            if (key != 9) {
                if (key == 46)
                    return true;

                if (key == 13) {
                    selectRecord(obj, PalGridID, BindObj, BindCol, obj, PalGridID, key);
                    SerchEvent(obj);
                    return false;
                }
                if (key == 27) {
                    if ((document.getElementById(obj).value.length) == 0)
                        document.getElementById(PalGridID).style.visibility = "hidden";
                    return false;
                }

                var txtser = document.getElementById(obj).value;
                if (txtser.length == 0) {
                    document.getElementById(PalGridID).style.visibility = "hidden";
                }
                var ser = document.getElementById(obj).value;
                var objID = document.getElementById(obj).id;

                var xmlHttp = getXmlRequestObject();
                //alert(xmlHttp.onreadystatechange);

                xmlHttp.onreadystatechange = function () {

                    if (xmlHttp.readyState == 4) {

                        var result = xmlHttp.responseText.substring(0, xmlHttp.responseText.indexOf('<!DOCTYPE') - 1);

                        document.getElementById(PanelName).innerHTML = result;

                        document.getElementById(PalGridID).scrollTop = 0;

                        try {
                            if (document.getElementById(PanelName).childNodes[0].rows.length > 1)
                                document.getElementById(PanelName).style.visibility = "visible";
                            else
                                document.getElementById(PanelName).style.visibility = "hidden";
                        }
                        catch (e)
                { }

                        if (document.getElementById(obj) != null) {
                            //alert(document.getElementById(obj).value.length);
                            if ((document.getElementById(obj).value.length) == 0)
                                document.getElementById(PalGridID).style.visibility = "hidden";
                        }
                    }
                }
            }
        }
        catch (e) {
            alert(e.message);
        }
        try {
            if (key != 9) {
                var rnd = Math.random();
                var Rootpath = document.getElementById("<%= hidden_RootPath.ClientID %>").value;

                var Qsh
                if (document.getElementById(Qshid).value != null)
                    Qsh = document.getElementById(Qshid).value;
                else
                    Qsh = "";
            }
        }
        catch (e) {
            alert(e.message);
        }
        if (key != 9) {
            if (key == 40 || key == 38) return false;
            xmlHttp.open("GET", Rootpath + "UserControls/ReconSearch/ReconSearchAjax.aspx?sql=" + sql + "&Search=" + ser + "&Bobj=" + BindObj + "&BCol=" + BindCol + "&txtSearch=" + objID + "&PalGridID=" + PalGridID + "&Qshid=" + Qsh + "&rnd=" + rnd, true);
            xmlHttp.send(null);

        }
    }

    function selectRecord(Obj, Gobj, BindObj, BC, txtSearch, PalGridID, KeyCode) {
        try {
            var key, Gval, Header, BindCol, Fcol;
            var findstr;
            findstr = '';
            BindCol = BC + ",";
            Gval = '';
            Fcol = '';
            try {
                if (document.getElementById(Gobj).style.visibility != "hidden") {
                    // var SearchGrid = document.getElementById("SGrid1_"+obj);
                    var gridobj = document.getElementById(PalGridID).childNodes[0];
                    for (var r = 1; r < gridobj.rows.length; r++)   //gridobj.rows.length
                    {
                        if (gridobj.rows[r].style.backgroundColor == "skyblue") {
                            for (var c = 0; c < gridobj.rows[r].cells.length; c++) {
                                Header = gridobj.rows[0].cells[c].innerHTML + ',';
                                Fcol = gridobj.rows[r].cells[0].innerHTML;
                                Header = Header.toUpperCase();
                                BindCol = BindCol.toUpperCase();
                                if (BindCol.match(Header) != null)
                                    Gval = Gval + gridobj.rows[r].cells[c].innerHTML + "||";
                            }
                            break;
                        }
                    }

                    if (KeyCode == 13) {

                        SetValuenew(Gval, BindObj, BC, txtSearch, Fcol);
                        document.getElementById(Gobj).style.visibility = "hidden"
                    }
                    else {
                        // SetValuenew(Gval,BindObj,BC,txtSearch,Fcol);                          
                        document.getElementById(Gobj).style.visibility = "hidden"
                        if (Fcol == document.getElementById(txtSearch).value) {
                            SetValuenew(Gval, BindObj, BC, txtSearch, Fcol);
                            SerchEvent(Obj);
                        }
                    }
                }
            }
            catch (e) {
                //alert(e.message);                
            }
            // SerchEvent(Searchtxt,'true');                  
        }
        catch (e) {
            //alert(e.message);        
        }
    }

    //Mouse click 
    function selectRow(selectedRow, BindObj, BindCol, SearchText, PalGridID) {
        try {

            var cell_text = "";
            BindCol = BindCol + ",";
            var Fcol;
            for (var i = 0; i < selectedRow.cells.length; i++) {
                var Header = selectedRow.parentNode.parentNode.rows[0].cells[i].innerHTML;
                Fcol = selectedRow.cells[0].innerHTML;
                //                alert("Header : " + Header);
                //                alert("BindCol : " + BindCol);
                if (BindCol.match(Header) != null) {
                    //alert("selectedRow INNERT : " + selectedRow.cells[i].innerHTML);
                    cell_text = cell_text + selectedRow.cells[i].innerHTML + "||";
                    //  alert("cell_text : " + cell_text);
                }



                else {
                    cell_text = cell_text + "||";
                
                }
            }
            

            SetValuenew(cell_text, BindObj, BindCol, SearchText, Fcol);
            document.getElementById(PalGridID).style.visibility = "hidden";
            SerchEvent(SearchText);
        }
        catch (e) {
            //  alert(e.message);
        }
    }


    function SetValuenew(SelVal, Bj, Bl, Scid, FCol) {
        try {
            //            alert("SelVal " + SelVal);
            //            alert("Bj " + Bj);
            //            alert("Bl " + Bl);
            //            alert("Scid " + Scid);
            //            alert("FCol " + FCol);
            if (SelVal != null) {
                var Ele;
                var msg = Bj;
                var msgary = msg.split(",");
                var Bcolmsg = SelVal.split("||");
//                alert(msgary);
//                alert(SelVal);
                var i;
                var x;
                for (i = 0; i < 50; i++) {
                    if (msgary[i] != null) {

                        if (Bcolmsg[i] != "&nbsp;") {
                            if (document.getElementById(msgary[i]) != null) {
                                Bcolmsg[i] = Bcolmsg[i].replace("&amp;", "&");
                                if (document.getElementById(msgary[i]).type == "text" || document.getElementById(msgary[i]).type == "hidden")
                                    document.getElementById(msgary[i]).value = Bcolmsg[i];
                                else
                                    document.getElementById(msgary[i]).innerHTML = Bcolmsg[i];
//                                alert(msgary[i]);
//                                alert(Bcolmsg[i]);
                            }
                        }
                    }
                }
                document.getElementById(Scid).value = FCol;

                // SerchEvent(Scid);  

            }
            return false;
        }
        catch (e) {
            //            alert(e.message);             
        }
    }

    function BindObjectClear(BindObject, ClearObj, HObj, obj) {
        try {
            var i;
            var msg = BindObject;
            var msgary = msg.split(",");

            if (ClearObj.toUpperCase() == "TRUE") {
                try {
                    ClearFieldsOnSearchTextDelete(obj); // Can be called from front end.
                }
                catch (e) { }
            }

            for (i = 0; i < 50; i++) {
                if (msgary[i] != null) {
                    if (document.getElementById(msgary[i]) != null) {
                        if (document.getElementById(msgary[i]).type == "text" || document.getElementById(msgary[i]).type == "hidden") {
                            if (document.getElementById(msgary[i]).type == "text" && ClearObj.toUpperCase() == "TRUE") {
                                document.getElementById(msgary[i]).value = "";
                            }
                            if (document.getElementById(msgary[i]).type == "hidden" && HObj.toUpperCase() == "TRUE") {
                                document.getElementById(msgary[i]).value = "";
                            }
                        }
                        else
                            document.getElementById(msgary[i]).innerHTML = "";
                    }
                }
            }
        }
        catch (e) {
            //             alert(e.message);
        }
    }          
</script>
<div>
    <asp:TextBox ID="txtSearch" runat="server" Style="z-index: 100; left: 12px; position: absolute;
        top: 3px" CssClass="TextBox-Search" AutoCompleteType="Disabled"></asp:TextBox>
</div>
<div id="PalGrid" runat="server" style="position: absolute; background-color: White;
    visibility: hidden; border: solid 1px; top: 24px; left: 12px; overflow: scroll">
</div>
<asp:HiddenField ID="QSHidden" runat="server" />
<asp:HiddenField ID="hidden_RootPath" runat="server" />
