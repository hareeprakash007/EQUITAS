//Allow Alphabet Only -->onkeypress="return isAlphabetic(this,event);"
function isAlphabetic(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;

    if (k == 46 || k == 32 || (k >= 65 && k <= 90) || (k >= 97 && k <= 122) || k == 8 || k == 0 || (k == 116) || (k == 13))    
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}


function isFloatNumeric(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if (k == 46 || (k >= 48 && k <= 57) || (k == 8) || (k == 127) || (k == 0) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}


//Allow Numeric and Alphabet  -->onkeypress="return isAlphaNumeric(this,event);"
function isAlphaNumeric(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if (k == 32 || (k >= 48 && k <= 57) || (k >= 65 && k <= 90) || (k == 0) || (k == 8) || (k == 127) || (k > 96 && k < 123) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

//Allow Numeric and Alphabet and File Name Supported Characters  -->onkeypress="return isFileNameAlphaNumeric(this,event);"
function isFileNameAlphaNumeric(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if ((k == 0) || (k == 8) || (k == 127) || (k >= 48 && k <= 57) || (k >= 64 && k <= 90) || (k >= 97 && k <= 123) || (k == 33) || (k == 32) || (k >= 35 && k <= 41) || (k >= 43 && k <= 46) || (k == 59) || (k == 61) || (k == 91) || (k >= 93 && k <= 96) || (k == 125) || (k == 126) || (k == 116) || (k == 13))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

function isFileNameNumeric(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if (k == 45 || (k >= 48 && k <= 57) || (k == 0) || (k == 8) || (k == 127) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

function FileNameExtension(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if ((k >= 48 && k <= 57) || (k >= 65 && k <= 90) || (k >= 97 && k <= 122) || (k == 0) || (k == 8) || (k == 127) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

//Allow Numeric Only  -->onkeypress="return isNumeric(this,event);"
function isNumeric(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if ((k >= 48 && k <= 57) || (k == 0) || (k == 8) || (k == 127) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

//Login Event

function isSplCharNum(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;

    if ((k == 0) || (k == 8) || (k == 127) || (k >= 48 && k <= 57) || (k >= 65 && k <= 90) || (k >= 97 && k <= 122) || (k == 33) || (k >= 35 && k <= 37) || (k == 40) || (k == 41) || (k == 43) || (k >= 45 && k <= 47) || (k == 58) || (k == 63) || (k == 64) || (k >= 91 && k <= 95) || (k == 123) || (k == 125) || (k == 126) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

function isOnlySpChar(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if ((k == 0) || (k == 8) || (k == 127) || (k == 33) || (k >= 35 && k <= 37) || (k == 40) || (k == 41) || (k == 43) || (k >= 45 && k <= 47) || (k == 58) || (k == 63) || (k == 64) || (k >= 91 && k <= 95) || (k == 123) || (k == 125) || (k == 126) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}


function isOnlyAlphabet(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;
    if (((k==32)||k >= 65 && k <= 90) || (k >= 97 && k <= 122) || (k == 0) || (k == 8) || (k == 127) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

function isSplNum(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;

    if ((k == 0) || (k == 8) || (k == 127) || (k >= 48 && k <= 57) || (k == 33) || (k >= 35 && k <= 37) || (k == 40) || (k == 41) || (k == 43) || (k >= 45 && k <= 47) || (k == 58) || (k == 63) || (k == 64) || (k >= 91 && k <= 95) || (k == 123) || (k == 125) || (k == 126) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

function isSplChar(obj, eve) {
    var k;
    if (window.event)
        k = event.keyCode;
    else
        k = eve.which;

    if ((k == 0) || (k == 8) || (k == 127) || (k >= 65 && k <= 90) || (k >= 97 && k <= 122) || (k == 33) || (k >= 35 && k <= 37) || (k == 40) || (k == 41) || (k == 43) || (k >= 45 && k <= 47) || (k == 58) || (k == 63) || (k == 64) || (k >= 91 && k <= 95) || (k == 123) || (k == 125) || (k == 126) || (k == 116)||(k==13 ))
        return true;
    else {
        if (window.event)
            event.returnValue = false;
        else
            return false;
    }
}

//For Email Validation
function EMailValidation(mail) {
    if (mail != "") {
        var arr = new Array('.com', '.net', '.org', '.biz', '.coop', '.info', '.museum', '.name', '.pro'
                , '.edu', '.gov', '.int', '.mil', '.ac', '.ad', '.ae', '.af', '.ag', '.ai', '.al',
                '.am', '.an', '.ao', '.aq', '.ar', '.as', '.at', '.au', '.aw', '.az', '.ba', '.bb',
                '.bd', '.be', '.bf', '.bg', '.bh', '.bi', '.bj', '.bm', '.bn', '.bo', '.br', '.bs',
                '.bt', '.bv', '.bw', '.by', '.bz', '.ca', '.cc', '.cd', '.cf', '.cg', '.ch', '.ci',
                '.ck', '.cl', '.cm', '.cn', '.co', '.cr', '.cu', '.cv', '.cx', '.cy', '.cz', '.de',
                '.dj', '.dk', '.dm', '.do', '.dz', '.ec', '.ee', '.eg', '.eh', '.er', '.es', '.et',
                '.fi', '.fj', '.fk', '.fm', '.fo', '.fr', '.ga', '.gd', '.ge', '.gf', '.gg', '.gh',
                '.gi', '.gl', '.gm', '.gn', '.gp', '.gq', '.gr', '.gs', '.gt', '.gu', '.gv', '.gy',
                '.hk', '.hm', '.hn', '.hr', '.ht', '.hu', '.id', '.ie', '.il', '.im', '.in', '.io',
                '.iq', '.ir', '.is', '.it', '.je', '.jm', '.jo', '.jp', '.ke', '.kg', '.kh', '.ki',
                '.km', '.kn', '.kp', '.kr', '.kw', '.ky', '.kz', '.la', '.lb', '.lc', '.li', '.lk',
                '.lr', '.ls', '.lt', '.lu', '.lv', '.ly', '.ma', '.mc', '.md', '.mg', '.mh', '.mk',
                '.ml', '.mm', '.mn', '.mo', '.mp', '.mq', '.mr', '.ms', '.mt', '.mu', '.mv', '.mw',
                '.mx', '.my', '.mz', '.na', '.nc', '.ne', '.nf', '.ng', '.ni', '.nl', '.no', '.np',
                '.nr', '.nu', '.nz', '.om', '.pa', '.pe', '.pf', '.pg', '.ph', '.pk', '.pl', '.pm',
                '.pn', '.pr', '.ps', '.pt', '.pw', '.py', '.qa', '.re', '.ro', '.rw', '.ru', '.sa',
                '.sb', '.sc', '.sd', '.se', '.sg', '.sh', '.si', '.sj', '.sk', '.sl', '.sm', '.sn',
                '.so', '.sr', '.st', '.sv', '.sy', '.sz', '.tc', '.td', '.tf', '.tg', '.th', '.tj',
                '.tk', '.tm', '.tn', '.to', '.tp', '.tr', '.tt', '.tv', '.tw', '.tz', '.ua', '.ug',
                '.uk', '.um', '.us', '.uy', '.uz', '.va', '.vc', '.ve', '.vg', '.vi', '.vn', '.vu',
                '.ws', '.wf', '.ye', '.yt', '.yu', '.za', '.zm', '.zw');
        var mai = mail;
        var val = true;

        var dot = mai.lastIndexOf(".");
        var ext = mai.substring(dot, mai.length);
        var at = mai.indexOf("@");
        var dom = dot - at;
        var sp = mai.indexOf(" ");

        if (dom >= 4 && at > 1 && sp == -1) {
            for (var i = 0; i < arr.length; i++) {
                if (ext == arr[i]) {
                    val = true;
                    break;
                }
                else {
                    val = false;
                }
            }
            if (val == false) {
                return false;
            }
        }
        else {
            return false;
        }
        return true;
    }

}
