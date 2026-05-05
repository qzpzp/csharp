

$(document).ready(function () {

    //realTimeData = window.setInterval(getTimerJson, 5000);

    var cid = '201614';
    var unitid = '000000';
    var userid = 'gdoa';

    var turl = "/PublicHtml/CoureStudyLm/" + cid + "/Plan/" + unitid + "_" + cid + "_" + userid + "_Test.html";
    //alert("turl=" + turl);
    $.ajax({
        type: "Get",
        url: turl,
        dataType: "html",
        cache: false,
        success: function (data) {
            $('.tab_menu_con').html(data);
            //加载成绩
            load_tcenteruscore();
            var ulen = $('#kdlmlst ul li').length;
            if (ulen > 0) {

                var roled = '512';
                if (roled == "512") {
                    $('.Text_stat').hide();
                }
                if (roled != "128") {
                    $('.vpreport').hide();
                }

                //为每个tab选项卡增加点击加载内容
                $('.tab_title').on('click', "li", function () {
                    $(this).addClass('active').siblings().removeClass('active');
                });

                $('.AddTestBtn').on('click', function () {
                    var url = '/Shiti/HomeShiti';
                    loadduedivurl(url, 500, null);
                });

                Reg_GdoaPagerFun("kdlmlst", "sitepager", kd_load_testlst);
                $('.tab_title li').eq(0).click();

            } else {

                var nhtm = $('#testnul').html();
                $('.tab_menu_con').html(nhtm);
            }

            /* $("#CS0000002200901603273193794179072  .vpaper").hide();*/
        },
        error: function (e) {

            var nhtm = $('#testshch').html();
            $('.tab_menu_con').html(nhtm);
        }
    });

    $('.TestAllCenter').on('click', '.vpaper', function () {

        var vimg = $(this).attr("src");
        if (vimg.indexOf("wcsda") != -1) {
            alert("提交一次成绩后方显示答案");
        }
    });

    /* alert("bjvern=【" + compareVersion("1.1.112.2", "1.1.113.2") + "】");*/

});
///加载测试中心用户成绩
function load_tcenteruscore() {
    load_contenttxt("/TCenter/UScoreCStudy", function (data) {


        var js = JSON.parse(data);
        if (js.success) {
            if (js.uslist != null) {

                for (var idx = 0; idx < js.uslist.length; idx++) {
                    var lmguid = js.uslist[idx].lmguid;
                    var testshu = js.uslist[idx].submitshu;
                    var testscore = js.uslist[idx].testscore;
                    var examfs = js.uslist[idx].examfs;
                    var studfs = js.uslist[idx].studfs;
                    var testdate = js.uslist[idx].testdate;
                    var videostatus = js.uslist[idx].videorate;

                    $("#" + lmguid + " .testshu").html(testshu);

                    $("#" + lmguid + " .testdate").html(testdate);
                    $("#" + lmguid + " .examfs").html(examfs);
                    $("#" + lmguid + " .studfs").html(studfs);
                    


                } //成绩遍历结束

                


            }
        }
    });
}
load_tcenteruscore()