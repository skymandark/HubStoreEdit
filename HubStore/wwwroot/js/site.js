// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ajaxStart(function () {
    $(document.body).addClass("loading");
    $(".btn-success").prop("disabled", true);
}).ajaxStop(function () {
    $(document.body).removeClass("loading"); // hide the gif image when ajax completes
    $(".btn-success").prop("disabled", false)

});

//get Prev 10 Years after Today Date
function MinDate() {
    debugger;
    var date = new Date();
    Previous10Years = date.getFullYear() - 10;
    return new Date(Previous10Years, 1, 1);
}

//get Next 10 Years after Today Date
function MaxDate() {

    var date = new Date();
    Next10Years = date.getFullYear() + 10;
    return new Date(Next10Years, 1, 1);
}

$(document).keypress(
    function (event) {
        if (event.which == '13') {
            event.preventDefault();
        }
    });
$('.select2').select2();


$.ajaxSetup({
    beforeSend: function () {
        $(':button').prop('disabled', true); // Disable All Buttons
        disableInputButtons(); // Disable All Input Buttons
        hideAllAnchorTags(); // Hide All <a> Tags
        hideAllDxButton();  // Hide All DexExpress Buttons
        $("#loading").css("display", "block"); //ShowLoading
    },
    complete: function () {
        $(':button').prop('disabled', false); // Enable All Button
        enableInputButtons();  // Enable All Input Buttons
        ShowAllAnchorTags();  // Show All <a> Tags Again
        ShowAllDxButton();  // Show All DexExpress Buttons Again
        $("#loading").css("display", "none");  //HideLoading
    }
});


function disableInputButtons() {
    var inputs = document.getElementsByTagName("INPUT");
    for (var i = 0; i < inputs.length; i++) {
        if (inputs[i].type === 'submit') {
            inputs[i].disabled = true;
        }
    }
}

function enableInputButtons() {
    var inputs = document.getElementsByTagName("INPUT");
    for (var i = 0; i < inputs.length; i++) {
        if (inputs[i].type === 'submit') {
            inputs[i].disabled = false;
        }
    }
}

function hideAllAnchorTags() {
    var data = document.getElementsByClassName('dx-link');
    for (var i = 0; i < data.length; i++) {
        data[i].style.display = 'none';
    }
}


function ShowAllAnchorTags() {
    var data = document.getElementsByClassName('dx-link');
    for (var i = 0; i < data.length; i++) {
        data[i].style.display = 'inline-block';
    }
}

function hideAllDxButton() {
    var data = document.getElementsByClassName('dx-button');
    for (var i = 0; i < data.length; i++) {
        data[i].style.display = 'none';
    }
}

function ShowAllDxButton() {
    var data = document.getElementsByClassName('dx-button');
    for (var i = 0; i < data.length; i++) {
        data[i].style.display = 'inline-block';
    }
}

// Transfer Cal 
function GetTransferCalculations(Quantity, ItemCostPrice, ConsumerPrice) {

    debugger;
    let ReturnedObject = {
        TotalValue: 0,
        TotalPrice: 0,
        NetValue: 0,
        DiscountValue: 0,
        MainDiscountPercent: 0
    };

    ReturnedObject.TotalValue = Math.round(ConsumerPrice * Quantity * 100)/100;
    ReturnedObject.TotalPrice = Math.round(ItemCostPrice * Quantity *100)/100;
    ReturnedObject.NetValue =Math.round(ItemCostPrice * Quantity * 100) / 100;
    ReturnedObject.DiscountValue = Math.round((ReturnedObject.TotalValue - ReturnedObject.TotalPrice) * 100) / 100;
    ReturnedObject.MainDiscountPercent = Math.round(((ReturnedObject.DiscountValue / ReturnedObject.TotalValue) * 100) * 100) / 100;

    return ReturnedObject;
}


