var helpButtonData = '<div>' +
    '    <div class="row">' +
    '        <div class="col">' +
    '            <table class="table table-stripped">' +
    '                <tr>' +
    '                    <td>موافقة التنبيهات</td>' +
    '                    <td>enter</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>خروج من التنبيهات</td>' +
    '                    <td>escape</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>الانتقال إلي جريد</td>' +
    '                    <td>ctrl + رقم الجريد</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>فتح شاشة جديدة</td>' +
    '                    <td>ctrl+T</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>غلق الشاشة الحالية</td>' +
    '                    <td>ctrl+w</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>إعادة فتح الشاشة المغلقة</td>' +
    '                    <td>ctrl+shift+T</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>فتح نفس الشاشة في شاشة أخري</td>' +
    '                    <td>alt+D then alt+enter</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>ملئ الشاشة</td>' +
    '                    <td>F11</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>التنقل بين المدخلات بالعكس</td>' +
    '                    <td>shift+tab</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>التنقل بين الشاشات بالعكس</td>' +
    '                    <td>ctrl+shift+tab</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>بداية/نهاية الشاشة</td>' +
    '                    <td>Home/End</td>' +
    '                </tr>' +
    '            </table>' +
    '        </div>' +
    '        <div class="col">' +
    '            <table class="table table-stripped">' +
    '                <tr>' +
    '                    <td>مساعدة</td>' +
    '                    <td>F1</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>فتح/غلق الإضافة</td>' +
    '                    <td>F2</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>بحث عن نص</td>' +
    '                    <td>F3/ctrl+f</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>إعادة تحميل الصفحة</td>' +
    '                    <td>F5/ctrl+R</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>إضافة صنف</td>' +
    '                    <td>F7</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>حذف صنف</td>' +
    '                    <td>ctrl+D</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>حفظ</td>' +
    '                    <td>ctrl+S</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>تكبير/تصغير الشاشة</td>' +
    '                    <td>ctrl+ / ctrl-</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>التنقل بين المدخلات</td>' +
    '                    <td>tab</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>التنقل بين الشاشات</td>' +
    '                    <td>ctrl+tab</td>' +
    '                </tr>' +
    '                <tr>' +
    '                    <td>تمرير صفحة صعوداً أو هبوطاً</td>' +
    '                    <td>PageUp/PageDown</td>' +
    '                </tr>' +
    '            </table>' +
    '        </div>' +
    '    </div>' +
    '' +
    '    <table class="table table-stripped">' +
    '    </table>' +
    '</div>';




var alertClicked = 0;
var addClicked = 0;

$(document).ready(function () {

    //Focus On First Load
    setTimeout(function () { $(".firstFocusOnSave").focus(); }, 2000);


    //Help
    hotkeys('f1', function (event, handler) {
        event.preventDefault();
        if (alertClicked == 1) {
            alertClicked = 0;
            if ($(".jconfirm-buttons").find(".btn-default").length > 0) {
                $(".jconfirm-buttons").find(".btn-default")[0].click();
            }
        } else {
            $.alert({
                title: "مساعدة",
                animation: 'RotateX',
                content: helpButtonData,
                columnClass: 'col-12',
                smoothContent: true
            });
            alertClicked = 1;
        }

    });

    //escape Popups
    hotkeys('escape', function (event, handler) {
        event.preventDefault();
        if ($(".jconfirm-buttons").find(".btn-default").length > 0) {
            $(".jconfirm-buttons").find(".btn-default")[0].click();
        }
        debugger;
        $(".escapeShortCut").click();
    });


    //Commit Popups
    hotkeys('enter', function (event, handler) {
        event.preventDefault();
        if ($(".jconfirm-buttons").find(".btn-green").length > 0) {
            $(".jconfirm-buttons").find(".btn-green")[0].click();
        }
        if ($(".jconfirm-buttons").find(".btn-blue").length > 0) {
            $(".jconfirm-buttons").find(".btn-blue")[0].click();
        }
        if ($(".jconfirm-buttons").find(".btn-red").length > 0) {
            $(".jconfirm-buttons").find(".btn-red")[0].click();
        }
        if ($(".bootbox").find(".btn-danger").length > 0) {
            $(".bootbox").find(".btn-danger")[0].click();
        }
    });

    //Submit Form
    hotkeys('ctrl+s', function (event, handler) {
        event.preventDefault();
        $(".submitShortCut").click();
    });


    //Open PopUp
    hotkeys('f2', function (event, handler) {
        debugger;
        event.preventDefault();
        if (addClicked == 1) {
            $('.modal').slice(-1).remove();
            $('.modal-backdrop').slice(-1).remove();
            $('body').removeClass('modal-open');
            addClicked = 0;
        } else {
            $(".fa-plus").click();
            addClicked = 1;
        }
    });

    //Close PopUp

    hotkeys('f2', function (event, handler) {
        event.preventDefault();
        $("#cancelShortCut").click();
    });


    //Go To Grid 1
    hotkeys('ctrl+1', function (event, handler) {
        event.preventDefault();
        var grid = $(".grid1").dxDataGrid("instance");
        grid.focus(grid.getCellElement(0, 0));
    });

    //Go To Grid 2
    hotkeys('ctrl+2', function (event, handler) {
        event.preventDefault();
        var grid = $(".grid2").dxDataGrid("instance");
        grid.focus(grid.getCellElement(0, 0));
    });


    //Go To Grid 3
    hotkeys('ctrl+3', function (event, handler) {
        event.preventDefault();
        var grid = $(".grid3").dxDataGrid("instance");
        grid.focus(grid.getCellElement(0, 0));
    });

    //And So On..  :)



    //AddRow
    hotkeys('f7', function (event, handler) {
        event.preventDefault();
        event.target.parentElement.lastElementChild.lastElementChild.click();
    });


    //DeleteRow
    hotkeys('ctrl+d', function (event, handler) {
        event.preventDefault();
        event.target.parentElement.lastElementChild.lastElementChild.click();
    });

});







//Backup Code To Do It In Pure/Vanilla JavaScript
//Just For Learning...   :)

 //$(document).keypress(
 //   function (e) {
 //       debugger;
 //       if (e.shiftKey && e.keyCode == 'S'.charCodeAt(0)) {
 //           e.preventDefault();
                //Do Something Here
 //       }
 //   });
