using System;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Newtonsoft.Json;

namespace Common
{
    public class DecDemo
    {
        public static string decHleper(string s)
        {
            using (var engine = new V8ScriptEngine())
            {
                engine.Execute(@"


var deskey = ""avarewew""


function stringToHex(s) {
    if (s == null)
        return """";
    var r = '';
    var hexes = new Array('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f');
    for (var i = 0; i < (s.length) ; i++) { r += hexes[s.charCodeAt(i) >> 4] + hexes[s.charCodeAt(i) & 0xf]; }
    return r;
}

function HexTostring(s) {
    if (s == null)
        return """";
    var r = '';
    for (var i = 0; i < s.length; i += 2) {
        var sxx = parseInt(s.substring(i, i + 2), 16);
        r += String.fromCharCode(sxx);
    }
    return r;
}
function clearNull(str) {
    var rs = """";
    for (var i = 0; i < str.length; i++) {
        var charval = parseInt(str.charCodeAt(i).toString(16));
        if (charval < 1)
            continue;
        rs = rs + str.substr(i, 1).replace(""\x00"", """");
    }
    return rs;
}

function DesEncodeKey( k,s) {
    return stringToHex(des(k, s, 1, 0));
}
function DesEncode(s) {
    return DesEncodeKey(deskey,s);
}

function DesDecodeKey( k,s) {
    return des(k, HexTostring(s), 0, 0);
}
function DesDecode(s) {
    var data = DesDecodeKey(deskey, s);
    data = clearNull(data);
    return data;
}









function getRandomString(len) {
    len = len || 32;
    var $chars = 'ABCDEFGHJKMNPQRSTWXYZabcdefhijkmnprstwxyz2345678'; // 默认去掉了容易混淆的字符oOLl,9gq,Vv,Uu,I1
    var maxPos = $chars.length;
    var pwd = '';
    for (i = 0; i < len; i++) {
        pwd += $chars.charAt(Math.floor(Math.random() * maxPos));
    }
    return pwd;
}

function getQueryString() {
    var result = location.search.match(new RegExp(""[\?\&][^\?\&]+=[^\?\&]+"", ""g""));
    if (!result)
        return """";
    for (var i = 0; i < result.length; i++) {
        result[i] = result[i].substring(1);
    }
    return result;
}

function getQueryStringByName(name) {
    var result = location.search.match(new RegExp(""[\?\&]"" + name + ""=([^\&]+)"", ""i""));
    if (result == null || result.length < 1) {
        return """";
    }
    return result[1];
}

function getHashStringByName(name) {
    var result = location.hash.match(new RegExp(""[#]"" + name + ""=([^#]+)"", ""i""));
    if (result == null || result.length < 1) {
        return """";
    }
    return result[1];
}

function urlrnd(url)
{
    if (url == """")
        return url;
    if(url.indexOf(""?"")>0)
    {
        url += ""&rnd="" + getRandomString(12);
    }
    else
    {
        url += ""?rnd="" + getRandomString(12);
    }
    return url;
}

function get_current_pagename() {
    var url = window.location.href;
    var pagename = url.substring(url.lastIndexOf(""/"") + 1);
    var wh = pagename.indexOf(""?"");
    var pname = pagename;
    if (wh > 0)
        pname = pagename.substring(0, wh);
    return pname;
}
function get_dep() {
    var path = window.location.pathname;
    var t = path.split('/');
    if (t.length > 1)
        return t.length - 1;
    else
        return 1;
}
function b_ie() {

    var browser = $.support;

    if (browser.msie) {
        return true;
    }
    else {
        return false;
    }

}

function copyToClipboard(txt) {
    if (window.clipboardData) {
        window.clipboardData.clearData();
        window.clipboardData.setData(""Text"", txt);
        alert(""已经成功复制到剪帖板上！"");
    } else if (navigator.userAgent.indexOf(""Opera"") != -1) {
        window.location = txt;
    } else if (window.netscape) {
        try {
            netscape.security.PrivilegeManager.enablePrivilege(""UniversalXPConnect"");
        } catch (e) {
            alert(""被浏览器拒绝！\n请在浏览器地址栏输入'about:config'并回车\n然后将'signed.applets.codebase_principal_support'设置为'true'"");
        }
        var clip = Components.classes['@mozilla.org/widget/clipboard;1'].createInstance(Components.interfaces.nsIClipboard);
        if (!clip) return;
        var trans = Components.classes['@mozilla.org/widget/transferable;1'].createInstance(Components.interfaces.nsITransferable);
        if (!trans) return;
        trans.addDataFlavor('text/unicode');
        
        var len = new Object();
        var str = Components.classes[""@mozilla.org/supports-string;1""].createInstance(Components.interfaces.nsISupportsString);
        var copytext = txt;
        str.data = copytext;
        trans.setTransferData(""text/unicode"", str, copytext.length * 2);
        var clipid = Components.interfaces.nsIClipboard;
        if (!clip) return false;
        clip.setData(trans, null, clipid.kGlobalClipboard);
        alert(""已经成功复制到剪帖板上！"");

    }
}

function get_loadingimg() {
    return ""<img src=\""../Style/Jq/Img/loading.gif\"" width=\""100\"" height=\""100\"">"";
}
function absPos(bid) {
    var node = document.getElementById(bid)
    var x = y = 0;
    do {
        x += node.offsetLeft;
        y += node.offsetTop;
    } while (node = node.offsetParent);
    return {
        'x': x,
        'y': y
    };
}


function GdoaDivCenter(selecter) {
    var top = ($(window).height() - $(selecter).height()) / 2;
    var left = ($(window).width() - $(selecter).width()) / 2;

    var scrollTop = $(document).scrollTop();
    var scrollLeft = $(document).scrollLeft();
    $(selecter).css({ position: 'absolute', 'top': top + scrollTop, left: left + scrollLeft });
}

function show_div(bid, dselecter, wid) {
    var left = ($(window).width() - parseInt($(dselecter).css(""width""))) / 2;
    var height = parseInt($(dselecter).outerHeight(true));
    var btntop = absPos(bid).y;
    var top = btntop - (height) / 2;
    if (top < 80)
        top = 80;
    $(dselecter).css(""width"", wid + ""px"");
    $(dselecter).css(""display"", ""block"");
    $(dselecter).css(""left"", left + ""px"");
    $(dselecter).css(""top"", top + ""px"");
}

function show_div_center(dselecter, wid) {

  
        $(dselecter).css(""position"", ""absolute"");
        $(dselecter).css(""width"", parseFloat(wid) + ""px"");
        //alert($(window).width() + ""|"" + parseFloat(wid));
        var left = (parseFloat($(window).width()) - parseFloat(wid)) / 2;
        var height = parseInt($(dselecter).outerHeight(true));
        var btntop = $(window).height();

        var top = (btntop - (height)) / 2;

        if (top < 80)
            top = 80;
        $(dselecter).css(""display"", ""block"");

        $(dselecter).css(""left"", left + ""px"");
        //alert(""2|"" + left);
        $(dselecter).css(""top"", (btntop) + ""px"");
        $(dselecter).css({
            marginTop: (-btntop / 2 - 80) + 'px'

        });
   
}
function showduediv(wid) {
    show_div_center(""#duediv"", wid);
}
function loadduediv(data, wid) {
    $(""#duediv"").html(data);
    show_div_center(""#duediv"", wid);
}
function loadduedivurl(url, wid, fn) {
    loadcontent('#duediv', url, function () {
        show_div_center(""#duediv"", wid);
        $('#duediv').show();
        if (typeof fn == 'number') {
            $('.change_update').eq(fn).show().siblings().hide();
        } else {
            fn();
        }
    });

}



function show_div_AllPage(dselecter) {
        $(dselecter).css({
            position: 'absolute', 
            width: $(window).width() + 'px',
            minHeight: $(document).height() + 'px',
            top: 0,
            left: 0,
            margin: 0,
            zIndex:9999
        });
        $('#duediv').show();
}

function Allloadduediv(data) {
    $(""#duediv"").html(data);
    show_div_AllPage(""#duediv"")
}
function Allloadduedivurl(url,fn) {
    loadcontent('#duediv', url, function () {
        show_div_AllPage(""#duediv"");
        if(fn){
        if (typeof fn == 'number') {
            $('.change_update').eq(fn).show().siblings().hide();
        } else {
            fn();
        }
    }
    });

}
function hideduediv()
{

    
    $(""#duediv"").removeAttr(""style"");
    $('#duediv').css(
        {
            'minHeight': 'auto',
            'position': 'static'
        });
    close_div(""#duediv"");

}
function hidesecdiv() {

    $(""#secdiv"").removeAttr(""style"");
    $('#secdiv').css(
        {
            'minHeight': 'auto',
            'position': 'static',
            'background-color': '#fff',
            'z-index': '8000'
        });
    close_div(""#secdiv"");

}

function close_div(dselecter)
{
    $(dselecter).css(""display"", ""none"");
}
function load_url_jq(jqobj, url) {
    var cpa = getQueryStringByName(""cpa"");
    if (url.indexOf(""?"") >= 0)
        url = url + ""&cpa="" + cpa + ""&rnd="" + getRandomString(10);
    else
        url = url + ""?cpa="" + cpa + ""&rnd="" + getRandomString(10);
    jqobj.attr(""location"", url);

}

function loadDataList(viewName) {
    var url = '/User/' + viewName;
    loadcontent('#Stu_Man', url, function () {
      
    });
}
function replaceall(txt, find, rep) {
    var raRegExp = new RegExp(find.replace(/([\(\)\[\]\{\}\^\$\+\-\*\?\.\""\'\|\/\\])/g, ""\\$1""), ""ig"");
    var ret = txt.replace(raRegExp, rep);
    return ret;
}

function format_int(val) {
    if (val > 9)
        return val;
    else
        return ""0"" + val;
}
function loadJs(jsurl) {
    jsurl=jsurl+ ""?rv="" + getRandomString(20);
    var iHead = document.getElementsByTagName('HEAD').item(0);
    var iScript = document.createElement(""script"");
    iScript.type = ""text/javascript"";
    iScript.charset = ""gb2312"";
    iScript.src = jsurl;
    iHead.appendChild(iScript);
}

function get_jdimg()
{
    var img = ""<div style=\""text-align:center;\""><img src=\""../Content/Img/loading/loading1.gif\"" style=\""display:inline-block;text-align:center;\"" /></div>"";
    return img;
}

function openUrl(url) {
    var f = document.createElement(""form"");
    f.setAttribute(""action"", url);
    f.setAttribute(""method"", 'post');
    f.setAttribute(""target"", '_black');
    document.body.appendChild(f)
    f.submit();
}

function get_selection(no) {
    switch (no) {
        case 1: return ""A"";
        case 2: return ""B"";
        case 3: return ""C"";
        case 4: return ""D"";
        case 5: return ""E"";
        case 6: return ""F"";
        case 7: return ""G"";
        case 8: return ""H"";
        case 9: return ""I"";
        case 10: return ""J"";
        case 11: return ""K"";
        case 12: return ""L"";
        case 13: return ""N"";
        case 14: return ""M"";
        case 15: return ""O"";
        case 16: return ""P"";
        case 17: return ""Q"";
        case 18: return ""R"";
        case 19: return ""S"";
        case 20: return ""T"";
        case 21: return ""U"";
        case 22: return ""V"";
        case 23: return ""W"";
        case 24: return ""X"";
        case 25: return ""Y"";
        case 26: return ""Z"";
        default: return ""?"";
    }
}
function load_jindu(selecter)
{

    $(selecter).html(get_jdimg());
}



function Reg_GdoaPager(did, pageclass, pageurl) {

    var alist = $(""."" + pageclass + "" .pidx"");
    alist.each(function (i) {
        $(this).click(function () {

            var pidx = $(this).attr(""pidx"");
            var url = getUrlQuery(pageurl, pidx);
            load_content(did, url, null)
        });
    });
}
function Reg_GdoaPagerFun(did, pageclass, loadpage) {

    var alist = $(""."" + pageclass + "" .pidx"");

    alist.each(function (i) {
        $(this).click(function () {

            var pidx = $(this).attr(""pidx"");

            if (loadpage != null)
                loadpage(pidx);
        });
    });
}

function select_all(obj) {

    var staut = $(obj).prop('checked');


    var ele = $(obj).parents('tr').siblings().find('.check_item');
    if (staut) {
        ele.attr('checked', 'checked');
    } else {
        ele.attr('checked', false);
    }
}

function OpenAlter(title,content,wid) {
    var url = '/PublicHtml/Common/alert.html';

    loadcontent('#alertdiv', url, function () {

        if (title != '') {
            $('#warnTitle').html(title);
        }
        $('#warnContent').html(content);
        $(""#warnOk"").click(function () {
            CloseAlter();
        });
    });
}

function OpenAlterQr(title, content, cback) {

    var url = '/PublicHtml/Common/alert.html';
    loadcontent('#alertdiv', url, function (data) {

        if (title != '') {
            $('#warnTitle').html(title);
        }
        $('#warnContent').html(content);
        $(""#warnOk"").click(function () {
            if (cback)
                cback(data);
        });
    });
}

function Alphadiv()
{
    var div = $(""<div id='alphadiv'></div>"");
    div.css({
        width: $(document).width(),
        height: $(document).height(),
        position: 'absolute',
        top: 0,
        left: 0,
        background: '#000',
        filter: 'alpha(opacity=40)',
        opacity: 0.4,
        zIndex: 9998


    });
    $('body').append(div);
}
function AlphadivClose()
{
    $(""#alphadiv"").remove();
}


function OpenScore(jsondata, cback) {

    if (jsondata.lmid == 3)
    {
        var url = ""/TCenter/ScoreMess"";
        ScrollCenDiv(url, ""#alertdiv"", function (data) {
            $(""#warnOk"").click(function () {
                if (cback)
                {
                    cback(data);
                }
            });

            var studfs = jsondata.studfs;
            //console.log(""studfs="" + studfs);
            studfs = studfs.toString().indexOf(""."") >-1 ? studfs.toFixed(1) : studfs;

            $(""#ScoreMess .uname"").html(jsondata.username);
            $(""#ScoreMess .examfs"").html(jsondata.examfs);
            $(""#ScoreMess .studfs"").html(studfs);
            $(""#ScoreMess .testscore"").html(jsondata.testscore);
            $(""#ScoreMess .time"").html(jsondata.testdate);

            var ts=parseFloat(jsondata.testscore);
            if (ts >= 60)
                $(""#ScoreMess .scoreimg"").attr(""src"", ""/Content/Img/icon/pass.png"");
            else
                $(""#ScoreMess .scoreimg"").attr(""src"", ""/Content/Img/icon/Nopass.png"");
            var lefttime = parseInt($(""#usertscore .second"").html());
            initusertestcounter(lefttime, cback);
            Alphadiv();
        });
    }
    else
    {
        var url = ""/TCenter/ScoreInform"";
        ScrollCenDiv(url, ""#alertdiv"", function (data) {
            $(""#warnOk"").click(function () {
                if (cback)
                    cback(data);
                
            });
            $(""#ScoreInform .uname"").html(jsondata.username);
            $(""#ScoreInform .time"").html(jsondata.testdate);
            var lefttime = parseInt($(""#usertscore .second"").html());
            initusertestcounter(lefttime, cback);
            Alphadiv();
        });
    }
    
}
var testscorecounter = null;
function initusertestcounter(timeSeconds, cback) {

    function usertestcounter() {
        timeSeconds--;
        $(""#usertscore .second"").html(timeSeconds);
        if (timeSeconds==undefined||timeSeconds <= 0) {
            if (testscorecounter!=null)
                clearInterval(testscorecounter);
            if(!(cback==undefined||cback==null))
            {
                cback();
            }
        }
    }
    testscorecounter = setInterval(function () {
        usertestcounter();
    }, 1000);
}


function OpenConfirm(title, content, cback) {



    var url = '/PublicHtml/Common/confirm.html';
    loadcontent('#alertdiv', url, function () {
        if (title != '') {
            $('#comfirmTitle').html(title); ///更改con为com
        }
        $('#comfirmContent').html(content);
        $(""#warnOk"").click(function () {
            if (cback) { cback(); }            
        });
        $("".canncle"").click(function () {
            $(""#warnAlert"").hide();
        }); 
        $(""#closeConfirm"").click(function () {
            $(""#warnAlert"").hide();
        });
        
    });
}

function CloseAlter()
{
    $('#alertdiv').html('');
}

function OpenMessAlert(num,text) {
    var url = '/PublicHtml/Common/mess.html';
    loadcontent('#alertdiv', url, function () {
        $('.MessAlert').eq(num).show().find('span').text(text);
        setTimeout(function () {
            $('.MessAlert').eq(num).hide(100);
        },2000);
    });
}


function rePage(className, fn) {
    $(className).each(function (i, v) {

        var idget = getQueryStringByName(""id"");
        if (idget == null || idget < 1)
            idg = 0;

        var mid = $(this).attr('mid');
        if (idget == i) {
            fn(v);
        }
    });
}

function rePageCourse(className, fn) {
   
    var idget = getQueryStringByName(""id"");
    if (idget == null || idget < 1) {

        fn($(className + "":first"").get(0));
    }
    else {
        $(className).each(function (i, v) {
         
            var mid = parseInt($(this).attr('mid'));
            if (idget == mid) {
                switch(mid)
                {
                    case 2:
                        {
                            var lgid = getQueryStringByName(""lgid"");
                            var fs = getQueryStringByName(""fs"");
                            if ((lgid == undefined) || (lgid == """"))
                            {
                                fn(v);
                            }
                            else
                            {
                                if (fs != undefined && parseInt(fs) == 1) {
                                    cinfoplanCont(lgid, '');
                                }
                                else {
                                    fn(v);
                                }
                            }
                            break;
                        }
                    default:
                        {
                            fn(v);
                            break;
                        }
                }
                
            }
        });
    }
    
}

//重载另个页面
function crePage(className, name, fn, flag) {
    var idget = '';
    $(className).each(function (i, v) {

        if (flag == 1) {

           idget = getQueryStringByName(name);
           
        } else {

            idget = getHashStringByName(name);
        }
        if (idget == null||idget=='')
        {
            if (i == 0) {
                idget = $(v).attr(name);
  
                if (flag == 1) {
                    window.location.search = name+'='+idget;

                } else {
                  

                    window.location.hash = name + '=' + idget;
                }
            }
      
        }
        if (idget == $(v).attr(name))
        {
            fn(v); 
        }   
});
}

function CharNum(val) {
    return val.replace(/[\u4e00-\u9fa5]/g, ""aa"").length;
}
function getCharNum(str, maxlen) {
    var retstr = """";
    var realLength = 0, len = str.length, charCode = -1;
    for (var i = 0; i < len; i++) {
        charCode = str.charCodeAt(i);
        if (charCode >= 0 && charCode <= 128)
            realLength += 1;
        else
            realLength += 2;
        if (realLength < maxlen) {
            retstr += String.fromCharCode(charCode);
        }
        else {
            return retstr;
        }
    }
    return retstr;
}

function limitText(obj, length) {

    $(obj).blur(function () {
        var $this = $(this),
            _val = $this.val();
        
        var retval = getCharNum(_val, length*2);
        if (_val != retval) {
            $this.val(retval);
                alert(""字数限制在"" + length + ""个字以内。"");
        }
    });

}

function loadduedivurlb(url, wid, cback) {
    loadcontent('#duediv', url, function () {
        show_div_center(""#duediv"", wid);
        if (cback != null) cback();
    });

}
function show_divonly(dselecter, display) {

    if (display == null || display == undefined)
        $(dselecter).css(""display"", ""block"");
    else
        $(dselecter).css(""display"", display);
}

function getRightH(select, right) {
    var height = $(right).height();
    alert(height);
    $(select).height(height);
}

function ScrollCenDiv(url, select, fn) {

    loadcontent(select, url, function (data) {
        $(select).show();
        GdoaDivCenter(select);
        var left = ($(window).width() - $(select).width()) / 2;
        $(select).css({
            left: left,
            marginTop: 0,
            zIndex: 9999
        });
        if (fn != undefined && fn != null) fn(data);
    });
}

function KindEditorInit(boxid) {

    var ctl = $('#' + boxid).length;
    if (ctl > 0) {
        var options = {
            items: [""source"", ""|"", ""undo"", ""redo"", ""|"", ""preview"", ""print"", ""code"", ""cut"", ""copy"", ""paste"", ""|"", ""justifyleft"", ""justifycenter"", ""justifyright"", ""justifyfull"", ""indent"", ""outdent"", ""clearhtml"", ""quickformat"", ""selectall"",
                ""fontsize"", ""|"", ""forecolor"", ""hilitecolor"", ""bold"", ""italic"", ""underline"", ""strikethrough"", ""lineheight"", ""|"", ""bareheadimage"", ""table"", ""hr"", ""pagebreak"", ""|"", ""fullscreen""],
            minWidth:500,
            afterBlur: function () {
                this.sync();

            }
        };
        editor = KindEditor.create('textarea[name=""' + boxid + '""]', options);   //正确
    }
}

function ManyDataCenter(select, url, fn) {
    loadcontent(select, url, function () {
        $(select).show();
        GdoaDivAbso(select);
        var w1 = $(select).width();
        var left = (parseFloat($(window).width()) - parseFloat(w1)) / 2;
        $(select).css({
            left: left
        });
        if (fn) { fn() }
    });
}

function GdoaDivAbso(selecter) {
    var top = Math.abs($(window).height() - $(selecter).height()) / 2;
    var left = ($(window).width() - $(selecter).width()) / 2;

    var scrollTop = $(document).scrollTop();
    var scrollLeft = $(document).scrollLeft();
    $(selecter).css({ position: 'absolute', 'top': top + scrollTop, left: left + scrollLeft });
}

function loadselectdivurl(url, wid, select, fn) {
    loadcontent(select, url, function () {
        ;
        GdoaDivAbso(select);
        $(select).show();
        if (fn) {
            fn();
        }
    });

}

function getSiteVideoUrl() {

    var sitehost = window.location.host;
    var protocol = window.location.protocol;
    var siteurl = protocol + '//' + sitehost; 
    var lastchar = siteurl.substr(siteurl.length - 1, 1);
    if (lastchar && lastchar == ""/"") {
        siteurl = siteurl.substr(0, siteurl.length - 1);
    }
    var jsonstr = $(""#videourlbox"").val();
    //alert(""jsonstr="" + jsonstr);
    var videositeurl = JSON.parse(jsonstr);
    if (videositeurl == null || videositeurl.lst==null || videositeurl.lst.length < 1) {
        return siteurl;
    }
    var firsturl = """";
    for (var idx = 0; idx < videositeurl.lst.length; idx++) {
        //console.debug(videositeurl.lst[idx].lstid + ""|"" + videositeurl.lst[idx].lsttitle);
        var vurl = videositeurl.lst[idx].lsttitle;
        if (!vurl && vurl == """")
            continue;
        var vurllast = vurl.substr(vurl.length - 1, 1);
        if (vurllast && vurllast == ""/"") {
            vurl = vurl.substr(0, vurl.length - 1);
        }
        if (firsturl == siteurl)
            return siteurl;
        if (firsturl == """")
            firsturl = vurl;
    }
    return firsturl;
}



function createmaskdiv() {
    var length = $(""#createmask"").length;
    if (length > 0) {
        $(""#createmask"").show();

    } else {
        var div = ""<div id='createmask'></div>"";
        $(""body"").append(div);
        var height = $(window).height();
        $(""#createmask"").height(height);
        $(""body"").css({
            overflowY: ""hidden"",
            overflowY: ""hidden""
        });
    }

}

function delemaskdiv() {
    $(""#createmask"").hide();
    $(""body"").css({
        overflowY: ""auto""

    });
}





function ScrollCenMaskDiv(url, select, fn) {

    loadcontent(select, url, function (data) {
        $(select).show();
        createmaskdiv();
        GdoaDivCenter(select);
        var left = ($(window).width() - $(select).width()) / 2;
        $(select).css({
            left: left,
            marginTop: 0,
            zIndex: 9998
        });

        if (fn != undefined && fn != null) fn(data);

    });
}

function hideduemaskdiv() {
    $(""#duediv"").hide();
    delemaskdiv();
}


function des(beinetkey, message, encrypt, mode, iv) {
    //declaring this locally speeds things up a bit
    var spfunction1 = new Array(0x1010400, 0, 0x10000, 0x1010404, 0x1010004, 0x10404, 0x4, 0x10000, 0x400, 0x1010400, 0x1010404, 0x400, 0x1000404, 0x1010004, 0x1000000, 0x4, 0x404, 0x1000400, 0x1000400, 0x10400, 0x10400, 0x1010000, 0x1010000, 0x1000404, 0x10004, 0x1000004, 0x1000004, 0x10004, 0, 0x404, 0x10404, 0x1000000, 0x10000, 0x1010404, 0x4, 0x1010000, 0x1010400, 0x1000000, 0x1000000, 0x400, 0x1010004, 0x10000, 0x10400, 0x1000004, 0x400, 0x4, 0x1000404, 0x10404, 0x1010404, 0x10004, 0x1010000, 0x1000404, 0x1000004, 0x404, 0x10404, 0x1010400, 0x404, 0x1000400, 0x1000400, 0, 0x10004, 0x10400, 0, 0x1010004);
    var spfunction2 = new Array(-0x7fef7fe0, -0x7fff8000, 0x8000, 0x108020, 0x100000, 0x20, -0x7fefffe0, -0x7fff7fe0, -0x7fffffe0, -0x7fef7fe0, -0x7fef8000, -0x80000000, -0x7fff8000, 0x100000, 0x20, -0x7fefffe0, 0x108000, 0x100020, -0x7fff7fe0, 0, -0x80000000, 0x8000, 0x108020, -0x7ff00000, 0x100020, -0x7fffffe0, 0, 0x108000, 0x8020, -0x7fef8000, -0x7ff00000, 0x8020, 0, 0x108020, -0x7fefffe0, 0x100000, -0x7fff7fe0, -0x7ff00000, -0x7fef8000, 0x8000, -0x7ff00000, -0x7fff8000, 0x20, -0x7fef7fe0, 0x108020, 0x20, 0x8000, -0x80000000, 0x8020, -0x7fef8000, 0x100000, -0x7fffffe0, 0x100020, -0x7fff7fe0, -0x7fffffe0, 0x100020, 0x108000, 0, -0x7fff8000, 0x8020, -0x80000000, -0x7fefffe0, -0x7fef7fe0, 0x108000);
    var spfunction3 = new Array(0x208, 0x8020200, 0, 0x8020008, 0x8000200, 0, 0x20208, 0x8000200, 0x20008, 0x8000008, 0x8000008, 0x20000, 0x8020208, 0x20008, 0x8020000, 0x208, 0x8000000, 0x8, 0x8020200, 0x200, 0x20200, 0x8020000, 0x8020008, 0x20208, 0x8000208, 0x20200, 0x20000, 0x8000208, 0x8, 0x8020208, 0x200, 0x8000000, 0x8020200, 0x8000000, 0x20008, 0x208, 0x20000, 0x8020200, 0x8000200, 0, 0x200, 0x20008, 0x8020208, 0x8000200, 0x8000008, 0x200, 0, 0x8020008, 0x8000208, 0x20000, 0x8000000, 0x8020208, 0x8, 0x20208, 0x20200, 0x8000008, 0x8020000, 0x8000208, 0x208, 0x8020000, 0x20208, 0x8, 0x8020008, 0x20200);
    var spfunction4 = new Array(0x802001, 0x2081, 0x2081, 0x80, 0x802080, 0x800081, 0x800001, 0x2001, 0, 0x802000, 0x802000, 0x802081, 0x81, 0, 0x800080, 0x800001, 0x1, 0x2000, 0x800000, 0x802001, 0x80, 0x800000, 0x2001, 0x2080, 0x800081, 0x1, 0x2080, 0x800080, 0x2000, 0x802080, 0x802081, 0x81, 0x800080, 0x800001, 0x802000, 0x802081, 0x81, 0, 0, 0x802000, 0x2080, 0x800080, 0x800081, 0x1, 0x802001, 0x2081, 0x2081, 0x80, 0x802081, 0x81, 0x1, 0x2000, 0x800001, 0x2001, 0x802080, 0x800081, 0x2001, 0x2080, 0x800000, 0x802001, 0x80, 0x800000, 0x2000, 0x802080);
    var spfunction5 = new Array(0x100, 0x2080100, 0x2080000, 0x42000100, 0x80000, 0x100, 0x40000000, 0x2080000, 0x40080100, 0x80000, 0x2000100, 0x40080100, 0x42000100, 0x42080000, 0x80100, 0x40000000, 0x2000000, 0x40080000, 0x40080000, 0, 0x40000100, 0x42080100, 0x42080100, 0x2000100, 0x42080000, 0x40000100, 0, 0x42000000, 0x2080100, 0x2000000, 0x42000000, 0x80100, 0x80000, 0x42000100, 0x100, 0x2000000, 0x40000000, 0x2080000, 0x42000100, 0x40080100, 0x2000100, 0x40000000, 0x42080000, 0x2080100, 0x40080100, 0x100, 0x2000000, 0x42080000, 0x42080100, 0x80100, 0x42000000, 0x42080100, 0x2080000, 0, 0x40080000, 0x42000000, 0x80100, 0x2000100, 0x40000100, 0x80000, 0, 0x40080000, 0x2080100, 0x40000100);
    var spfunction6 = new Array(0x20000010, 0x20400000, 0x4000, 0x20404010, 0x20400000, 0x10, 0x20404010, 0x400000, 0x20004000, 0x404010, 0x400000, 0x20000010, 0x400010, 0x20004000, 0x20000000, 0x4010, 0, 0x400010, 0x20004010, 0x4000, 0x404000, 0x20004010, 0x10, 0x20400010, 0x20400010, 0, 0x404010, 0x20404000, 0x4010, 0x404000, 0x20404000, 0x20000000, 0x20004000, 0x10, 0x20400010, 0x404000, 0x20404010, 0x400000, 0x4010, 0x20000010, 0x400000, 0x20004000, 0x20000000, 0x4010, 0x20000010, 0x20404010, 0x404000, 0x20400000, 0x404010, 0x20404000, 0, 0x20400010, 0x10, 0x4000, 0x20400000, 0x404010, 0x4000, 0x400010, 0x20004010, 0, 0x20404000, 0x20000000, 0x400010, 0x20004010);
    var spfunction7 = new Array(0x200000, 0x4200002, 0x4000802, 0, 0x800, 0x4000802, 0x200802, 0x4200800, 0x4200802, 0x200000, 0, 0x4000002, 0x2, 0x4000000, 0x4200002, 0x802, 0x4000800, 0x200802, 0x200002, 0x4000800, 0x4000002, 0x4200000, 0x4200800, 0x200002, 0x4200000, 0x800, 0x802, 0x4200802, 0x200800, 0x2, 0x4000000, 0x200800, 0x4000000, 0x200800, 0x200000, 0x4000802, 0x4000802, 0x4200002, 0x4200002, 0x2, 0x200002, 0x4000000, 0x4000800, 0x200000, 0x4200800, 0x802, 0x200802, 0x4200800, 0x802, 0x4000002, 0x4200802, 0x4200000, 0x200800, 0, 0x2, 0x4200802, 0, 0x200802, 0x4200000, 0x800, 0x4000002, 0x4000800, 0x800, 0x200002);
    var spfunction8 = new Array(0x10001040, 0x1000, 0x40000, 0x10041040, 0x10000000, 0x10001040, 0x40, 0x10000000, 0x40040, 0x10040000, 0x10041040, 0x41000, 0x10041000, 0x41040, 0x1000, 0x40, 0x10040000, 0x10000040, 0x10001000, 0x1040, 0x41000, 0x40040, 0x10040040, 0x10041000, 0x1040, 0, 0, 0x10040040, 0x10000040, 0x10001000, 0x41040, 0x40000, 0x41040, 0x40000, 0x10041000, 0x1000, 0x40, 0x10040040, 0x1000, 0x41040, 0x10001000, 0x40, 0x10000040, 0x10040000, 0x10040040, 0x10000000, 0x40000, 0x10001040, 0, 0x10041040, 0x40040, 0x10000040, 0x10040000, 0x10001000, 0x10001040, 0, 0x10041040, 0x41000, 0x41000, 0x1040, 0x1040, 0x40040, 0x10000000, 0x10041000);


    var keys = des_createKeys(beinetkey);
    var m = 0, i, j, temp, temp2, right1, right2, left, right, looping;
    var cbcleft, cbcleft2, cbcright, cbcright2
    var endloop, loopinc;
    var len = message.length;
    var chunk = 0;

    var iterations = keys.length == 32 ? 3 : 9; 
    if (iterations == 3) { looping = encrypt ? new Array(0, 32, 2) : new Array(30, -2, -2); }
    else { looping = encrypt ? new Array(0, 32, 2, 62, 30, -2, 64, 96, 2) : new Array(94, 62, -2, 32, 64, 2, 30, -2, -2); }

    message += '\0\0\0\0\0\0\0\0'; 

    result = '';
    tempresult = '';

    if (mode == 1) {//CBC mode
        cbcleft = (iv.charCodeAt(m++) << 24) | (iv.charCodeAt(m++) << 16) | (iv.charCodeAt(m++) << 8) | iv.charCodeAt(m++);
        cbcright = (iv.charCodeAt(m++) << 24) | (iv.charCodeAt(m++) << 16) | (iv.charCodeAt(m++) << 8) | iv.charCodeAt(m++);
        m = 0;
    }


    while (m < len) {
        if (encrypt) {
            left = (message.charCodeAt(m++) << 16) | message.charCodeAt(m++);
            right = (message.charCodeAt(m++) << 16) | message.charCodeAt(m++);
        } else {
            left = (message.charCodeAt(m++) << 24) | (message.charCodeAt(m++) << 16) | (message.charCodeAt(m++) << 8) | message.charCodeAt(m++);
            right = (message.charCodeAt(m++) << 24) | (message.charCodeAt(m++) << 16) | (message.charCodeAt(m++) << 8) | message.charCodeAt(m++);
        }

        if (mode == 1) { if (encrypt) { left ^= cbcleft; right ^= cbcright; } else { cbcleft2 = cbcleft; cbcright2 = cbcright; cbcleft = left; cbcright = right; } }


        temp = ((left >>> 4) ^ right) & 0x0f0f0f0f; right ^= temp; left ^= (temp << 4);
        temp = ((left >>> 16) ^ right) & 0x0000ffff; right ^= temp; left ^= (temp << 16);
        temp = ((right >>> 2) ^ left) & 0x33333333; left ^= temp; right ^= (temp << 2);
        temp = ((right >>> 8) ^ left) & 0x00ff00ff; left ^= temp; right ^= (temp << 8);
        temp = ((left >>> 1) ^ right) & 0x55555555; right ^= temp; left ^= (temp << 1);

        left = ((left << 1) | (left >>> 31));
        right = ((right << 1) | (right >>> 31));

 
        for (j = 0; j < iterations; j += 3) {
            endloop = looping[j + 1];
            loopinc = looping[j + 2];
 
            for (i = looping[j]; i != endloop; i += loopinc) {
                right1 = right ^ keys[i];
                right2 = ((right >>> 4) | (right << 28)) ^ keys[i + 1];

                temp = left;
                left = right;
                right = temp ^ (spfunction2[(right1 >>> 24) & 0x3f] | spfunction4[(right1 >>> 16) & 0x3f] | spfunction6[(right1 >>> 8) & 0x3f] | spfunction8[right1 & 0x3f] | spfunction1[(right2 >>> 24) & 0x3f] | spfunction3[(right2 >>> 16) & 0x3f] | spfunction5[(right2 >>> 8) & 0x3f] | spfunction7[right2 & 0x3f]);
            }
            temp = left; left = right; right = temp; 
        }


        left = ((left >>> 1) | (left << 31));
        right = ((right >>> 1) | (right << 31));


        temp = ((left >>> 1) ^ right) & 0x55555555; right ^= temp; left ^= (temp << 1);
        temp = ((right >>> 8) ^ left) & 0x00ff00ff; left ^= temp; right ^= (temp << 8);
        temp = ((right >>> 2) ^ left) & 0x33333333; left ^= temp; right ^= (temp << 2);
        temp = ((left >>> 16) ^ right) & 0x0000ffff; right ^= temp; left ^= (temp << 16);
        temp = ((left >>> 4) ^ right) & 0x0f0f0f0f; right ^= temp; left ^= (temp << 4);

        if (mode == 1) { if (encrypt) { cbcleft = left; cbcright = right; } else { left ^= cbcleft2; right ^= cbcright2; } }
        if (encrypt) {
            tempresult += String.fromCharCode((left >>> 24), ((left >>> 16) & 0xff), ((left >>> 8) & 0xff), (left & 0xff), (right >>> 24), ((right >>> 16) & 0xff), ((right >>> 8) & 0xff), (right & 0xff));
        }
        else {
            tempresult += String.fromCharCode(((left >>> 16) & 0xffff), (left & 0xffff), ((right >>> 16) & 0xffff), (right & 0xffff));
        } 
        encrypt ? chunk += 16 : chunk += 8;
        if (chunk == 512) { result += tempresult; tempresult = ''; chunk = 0; }
    } 


    return result + tempresult;
}

function des_createKeys(beinetkey) {

    pc2bytes0 = new Array(0, 0x4, 0x20000000, 0x20000004, 0x10000, 0x10004, 0x20010000, 0x20010004, 0x200, 0x204, 0x20000200, 0x20000204, 0x10200, 0x10204, 0x20010200, 0x20010204);
    pc2bytes1 = new Array(0, 0x1, 0x100000, 0x100001, 0x4000000, 0x4000001, 0x4100000, 0x4100001, 0x100, 0x101, 0x100100, 0x100101, 0x4000100, 0x4000101, 0x4100100, 0x4100101);
    pc2bytes2 = new Array(0, 0x8, 0x800, 0x808, 0x1000000, 0x1000008, 0x1000800, 0x1000808, 0, 0x8, 0x800, 0x808, 0x1000000, 0x1000008, 0x1000800, 0x1000808);
    pc2bytes3 = new Array(0, 0x200000, 0x8000000, 0x8200000, 0x2000, 0x202000, 0x8002000, 0x8202000, 0x20000, 0x220000, 0x8020000, 0x8220000, 0x22000, 0x222000, 0x8022000, 0x8222000);
    pc2bytes4 = new Array(0, 0x40000, 0x10, 0x40010, 0, 0x40000, 0x10, 0x40010, 0x1000, 0x41000, 0x1010, 0x41010, 0x1000, 0x41000, 0x1010, 0x41010);
    pc2bytes5 = new Array(0, 0x400, 0x20, 0x420, 0, 0x400, 0x20, 0x420, 0x2000000, 0x2000400, 0x2000020, 0x2000420, 0x2000000, 0x2000400, 0x2000020, 0x2000420);
    pc2bytes6 = new Array(0, 0x10000000, 0x80000, 0x10080000, 0x2, 0x10000002, 0x80002, 0x10080002, 0, 0x10000000, 0x80000, 0x10080000, 0x2, 0x10000002, 0x80002, 0x10080002);
    pc2bytes7 = new Array(0, 0x10000, 0x800, 0x10800, 0x20000000, 0x20010000, 0x20000800, 0x20010800, 0x20000, 0x30000, 0x20800, 0x30800, 0x20020000, 0x20030000, 0x20020800, 0x20030800);
    pc2bytes8 = new Array(0, 0x40000, 0, 0x40000, 0x2, 0x40002, 0x2, 0x40002, 0x2000000, 0x2040000, 0x2000000, 0x2040000, 0x2000002, 0x2040002, 0x2000002, 0x2040002);
    pc2bytes9 = new Array(0, 0x10000000, 0x8, 0x10000008, 0, 0x10000000, 0x8, 0x10000008, 0x400, 0x10000400, 0x408, 0x10000408, 0x400, 0x10000400, 0x408, 0x10000408);
    pc2bytes10 = new Array(0, 0x20, 0, 0x20, 0x100000, 0x100020, 0x100000, 0x100020, 0x2000, 0x2020, 0x2000, 0x2020, 0x102000, 0x102020, 0x102000, 0x102020);
    pc2bytes11 = new Array(0, 0x1000000, 0x200, 0x1000200, 0x200000, 0x1200000, 0x200200, 0x1200200, 0x4000000, 0x5000000, 0x4000200, 0x5000200, 0x4200000, 0x5200000, 0x4200200, 0x5200200);
    pc2bytes12 = new Array(0, 0x1000, 0x8000000, 0x8001000, 0x80000, 0x81000, 0x8080000, 0x8081000, 0x10, 0x1010, 0x8000010, 0x8001010, 0x80010, 0x81010, 0x8080010, 0x8081010);
    pc2bytes13 = new Array(0, 0x4, 0x100, 0x104, 0, 0x4, 0x100, 0x104, 0x1, 0x5, 0x101, 0x105, 0x1, 0x5, 0x101, 0x105);


    var iterations = beinetkey.length >= 24 ? 3 : 1;

    var keys = new Array(32 * iterations);

    var shifts = new Array(0, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 0);

    var lefttemp, righttemp, m = 0, n = 0, temp;

    for (var j = 0; j < iterations; j++) {
        left = (beinetkey.charCodeAt(m++) << 24) | (beinetkey.charCodeAt(m++) << 16) | (beinetkey.charCodeAt(m++) << 8) | beinetkey.charCodeAt(m++);
        right = (beinetkey.charCodeAt(m++) << 24) | (beinetkey.charCodeAt(m++) << 16) | (beinetkey.charCodeAt(m++) << 8) | beinetkey.charCodeAt(m++);

        temp = ((left >>> 4) ^ right) & 0x0f0f0f0f; right ^= temp; left ^= (temp << 4);
        temp = ((right >>> -16) ^ left) & 0x0000ffff; left ^= temp; right ^= (temp << -16);
        temp = ((left >>> 2) ^ right) & 0x33333333; right ^= temp; left ^= (temp << 2);
        temp = ((right >>> -16) ^ left) & 0x0000ffff; left ^= temp; right ^= (temp << -16);
        temp = ((left >>> 1) ^ right) & 0x55555555; right ^= temp; left ^= (temp << 1);
        temp = ((right >>> 8) ^ left) & 0x00ff00ff; left ^= temp; right ^= (temp << 8);
        temp = ((left >>> 1) ^ right) & 0x55555555; right ^= temp; left ^= (temp << 1);


        temp = (left << 8) | ((right >>> 20) & 0x000000f0);

        left = (right << 24) | ((right << 8) & 0xff0000) | ((right >>> 8) & 0xff00) | ((right >>> 24) & 0xf0);
        right = temp;


        for (i = 0; i < shifts.length; i++) {

            if (shifts[i]) { left = (left << 2) | (left >>> 26); right = (right << 2) | (right >>> 26); }
            else { left = (left << 1) | (left >>> 27); right = (right << 1) | (right >>> 27); }
            left &= -0xf; right &= -0xf;


            lefttemp = pc2bytes0[left >>> 28] | pc2bytes1[(left >>> 24) & 0xf]
| pc2bytes2[(left >>> 20) & 0xf] | pc2bytes3[(left >>> 16) & 0xf]
| pc2bytes4[(left >>> 12) & 0xf] | pc2bytes5[(left >>> 8) & 0xf]
| pc2bytes6[(left >>> 4) & 0xf];
            righttemp = pc2bytes7[right >>> 28] | pc2bytes8[(right >>> 24) & 0xf]
| pc2bytes9[(right >>> 20) & 0xf] | pc2bytes10[(right >>> 16) & 0xf]
| pc2bytes11[(right >>> 12) & 0xf] | pc2bytes12[(right >>> 8) & 0xf]
| pc2bytes13[(right >>> 4) & 0xf];
            temp = ((righttemp >>> 16) ^ lefttemp) & 0x0000ffff;
            keys[n++] = lefttemp ^ temp; keys[n++] = righttemp ^ (temp << 16);
        }
    } 
    return keys;
} 


function setComCookie(name, value, hours, path) {

    var name = escape(name);
    var value = escape(value);
    var expires = new Date();
    expires.setTime(expires.getTime() + hours * 3600000);
    path = path == """" ? """" : "";path="" + path;
    _expires = (typeof hours) == ""string"" ? """" : "";expires="" + expires.toUTCString();
    document.cookie = name + ""="" + value + _expires + path;
}

function getComCookieValue(name) {
    var name = escape(name);
   
    var allcookies = document.cookie;
  
    name += ""="";
    var pos = allcookies.indexOf(name);

    if (pos != -1) {                                       
        var start = pos + name.length;                 
        var end = allcookies.indexOf("";"", start);       
        if (end == -1) end = allcookies.length;       
        var value = allcookies.substring(start, end); 
        return unescape(value);                          
    }
    else return """";                                        
}
function aaa(s){
     return DesEncode(s)

}");
                    // 调用 JavaScript 函数 'aaa' 并传入参数 's'
                    return engine.Script.aaa(s);
                     
                
               
            }

            
        }
    }
}