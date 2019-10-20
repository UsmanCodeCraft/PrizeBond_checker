// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Restricts input for each element in the set of matched elements to the given inputFilter.
(function ($) {
    $.fn.inputFilter = function (inputFilter) {
        return this.on("input keydown keyup mousedown mouseup select contextmenu drop", function () {
            if (inputFilter(this.value)) {
                this.oldValue = this.value;
                this.oldSelectionStart = this.selectionStart;
                this.oldSelectionEnd = this.selectionEnd;
            } else if (this.hasOwnProperty("oldValue")) {
                this.value = this.oldValue;
                this.setSelectionRange(this.oldSelectionStart, this.oldSelectionEnd);
            }
        });
    };
}(jQuery));

const htmlForNewElementOfMultiplePB = '<div class="col-6 col-md-3 col-lg-2 mb-3">' +
    '<div class="mb-3">' +
    '    <div class="position-relative">' +
    '        <img src="./images/reactions/happy.svg" height="25" class="position-absolute" id="reaction-icon" data-reaction="happy">' +
    '            <input type="text" maxlength="6" placeholder="123456" data-multiple="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold pbNumber">' +
    '                        </div>' +
    '                    </div>' +
    '    </div>';
const htmlForNewElementOfSeiesPB = '<div class="row">' +
    '<div class="col-5 col-md-4 mx-auto mb-3">'+
'    <div class="mb-3">' +
    '        <div class="position-relative">' +
    '            <input type="text" maxlength="6" placeholder="123456" data-series="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold text-center">' +
    '        </div>' +
    '    </div>' +
    '</div>' +
    '<div class="col px-2 px-md-4">' +
    '    <hr class="horizontal-divider">' +
    '</div>' +
    '<div class="col-5 col-md-4 mx-auto mb-3">' +
    '    <div class="mb-3">' +
    '        <div class="position-relative">' +
    '            <input type="text" maxlength="6" placeholder="123456" data-series="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold text-center pbNumber">' +
    '        </div>' +
    '    </div>' +
    '</div>' +
    '<div class="row">'+
    '    <div class="col-auto mx-auto">'+
    '        <button onclick="removeInputForSeriesPB()" class="btn btn-danger btn-circle">'+
    '            <i class="fa fa-times"></i>'+
    '        </button>'+
    '    </div>'+
    '</div>'+
    '</div>';

$(function () {

    $("#pbSingleNumber").focus();
    // Restrict input to digits by using a regular expression filter.
    $("#pbSingleNumber").inputFilter(function (value) {
        return /^\d*$/.test(value);
    });
    subscribePBInfo();
    // Restrict input to digits by using a regular expression filter.
    $(".pbNumber").inputFilter(function (value) {
        return /^\d*$/.test(value);
    });

    $(".pdType").click(function () {
        const _ = this;
        const showValue = $(_).data("show-value"),
            value = $(_).data("value");
        // debugger;
        $("#pbType").html(value);
        $("#pbType").attr("data-value", showValue);

        $.ajax({
            method: "GET",
            url: "/Home/DenominationDraws?denominationID=" + showValue,
            success: function (data) {
                $("#pbDrawsDDL").empty();
                $("#pbDrawsDDL").append(data);
                subscribePBInfo();
            },
            error: function (data) {
                debugger;
            }
        });
    });



    function subscribePBInfo() {
        // Clear old subscriptions
        // Create new subscriptions
        $(".pbDrawListItem").click(function () {
            const _ = this;
            // debugger;
            const showValue = $(_).data("show-value"),
                value = $(_).data("value");
            $("#pbDrawsDDLItem").html(value);
            $("#pbDrawsDDLItem").attr("data-value", showValue);
        });

    }


    window.scroll(0, 0);
});

function addInputForMultiplePB() {

    $("#divMultiplePB").append(htmlForNewElementOfMultiplePB);

    // Restrict input to digits by using a regular expression filter.
    $(".pbNumber").inputFilter(function (value) {
        return /^\d*$/.test(value);
    });
}

function addInputForSeriesPB() {
    $("#divSeriesPB").append(htmlForNewElementOfSeiesPB);

    // Restrict input to digits by using a regular expression filter.
    $(".pbNumber").inputFilter(function (value) {
        return /^\d*$/.test(value);
    });
}

function checkIsDataValid(listOfPrizeBond) {

    var isValidData = false;

    if (typeof (listOfPrizeBond) == "object" && listOfPrizeBond.length != undefined) {
        for (var i = 0; i < listOfPrizeBond.length; i++) {
            if (listOfPrizeBond[i].length != 6) {
                isValidData = false;
                break;
            }
            isValidData = true;
        }
    }

    return isValidData;
}

function searchForSinglePB() {
    const pbNumbers = [];
    pbNumbers.push($("#pbSingleNumber").val());

    if (!checkIsDataValid(pbNumbers)) {
        alert("Invalid data");
        return;
    }

    const url = "/Home/SearchPrizeBond",
        data = {
            DenominationID: $("#pbType").attr("data-value"),
            DrawNumber: $("#pbDrawsDDLItem").attr("data-value"),
            PrizeBondNumbers : pbNumbers
        };

    AJAXForSearchPrizeBond(
        url,
        data,
        function (result, context) {
            $("#pbSingleDrawResult").empty();
            $("#pbSingleDrawResult").append(result);

            $('html, body').animate({
                scrollTop: $("#pbSearchResult").offset().top
            }, 500, 'linear');
        },
        function (error) {

        },
        function (xhr, status, context) {

        },
    );
}

function searchForMultiplePB() {
    const  denominationID = $("#pbType").attr("data-value"),
        drawNumber = $("#pbDrawsDDLItem").attr("data-value"),
        pbNumbers = [];
    $("*[data-multiple='true']").each(function (i, elem) { pbNumbers.push($(elem).val()); });

    if (!checkIsDataValid(pbNumbers)) {
        alert("Invalid data");
        return;
    }

    // also check for duplicate data    

    const url = "/Home/SearchPrizeBond",
        data = {
            DenominationID: denominationID,
            DrawNumber: drawNumber,
            PrizeBondNumbers : pbNumbers
        };

    AJAXForSearchPrizeBond(
        url,
        data,
        function (result, context) {
            $("#pbMultipleDrawResult").empty();
            $("#pbMultipleDrawResult").append(result);

            $('html, body').animate({
                scrollTop: $("#pbSearchResult").offset().top
            }, 500, 'linear');
        },
        function (error) {

        },
        function (xhr, status, context) {

        },
    );
}

function searchForSeriesPB() {
    const denominationID = $("#pbType").attr("data-value"),
        drawNumber = $("#pbDrawsDDLItem").attr("data-value"),
        pbNumbers = [];
    $("*[data-series='true']").each(function (i, elem) { pbNumbers.push($(elem).val()); });

    if (!checkIsDataValid(pbNumbers)) {
        alert("Invalid data");
        return;
    }

    // also check to see if series are valid (no overlapping, start should be less than end)
    // also check for duplicate data

    const url = "/Home/SearchPrizeBond",
        data = {
            DenominationID: denominationID,
            DrawNumber: drawNumber,
            PrizeBondNumbers : pbNumbers
        };
    AJAXForSearchPrizeBond(
        url, 
        data,
        function (result, context) {
            $("#pbSeriesDrawResult").empty();
            $("#pbSeriesDrawResult").append(result);

            $('html, body').animate({
                scrollTop: $("#pbSearchResult").offset().top
            }, 500, 'linear');
        },
        function (error) {

        },
        function (xhr, status, context) {

        },
    );
}

function AJAXForSearchPrizeBond(url,data, callback, errorHandler, completeHandler) {
    return $.ajax({
        method: "POST",
        data: data,
        url: url,
        success: function (data) {
            if (!callback) {
                return;
            }
            callback(data, this);
            return;
        },
        error: function (xhr, status) {
            var err = { message: "Callback Error: " + status, detail: 'None' };

            if (xhr.readyState == 4) {
                var res = xhr.responseText;

                if (res && res.charAt(0) == '{') {
                    //var err = JSON.parseWithDate(res);
                    err = jQuery.parseJSON(res);
                }

                if (!err) {
                    if (xhr.status && xhr.status != 200) {
                        //err = new CallbackException(xhr.status + " " + xhr.statusText);
                        err.message = xhr.status + " " + xhr.statusText;
                    }
                    else {
                        //err = new CallbackException("Callback Error: " + status);
                        err.message = "Callback Error: " + status;
                    }

                    err.detail = res;
                }

                // If status is 401:  Unauthorized, then reload page
                if (xhr.status && xhr.status == 401) {
                    window.location.reload(true);
                }

                // If status is 500 and in debug mode, then display error
                if (xhr.status && xhr.status == 500 && debug) {
                    alert('An error occurred: \n\n' + err.Message + '\n\nPlease notify development.');
                }
            }

            if (errorHandler)
                errorHandler(err, xhr);
        },
        complete: function (xhr, status) {
            if (completeHandler)
                completeHandler(xhr, status, this);
        }
    });
}

