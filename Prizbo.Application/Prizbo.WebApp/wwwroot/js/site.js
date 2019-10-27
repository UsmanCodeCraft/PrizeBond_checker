/// <reference path="../lib/jquery/dist/jquery.js" />
/// <reference path="../lib/underscore/underscore-min.js" />
// Define namespace (global variable)
if (typeof Prizbo == 'undefined' || !Prizbo) var Prizbo = {};

// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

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

Prizbo.Index = {
    _prizeBondSearchURL: "/Home/SearchPrizeBond",
    _denominationSearchURL: "/Home/DenominationDraws",
    //_htmlForNewElementOfMultiplePB: '<div class="col-6 col-md-3 col-lg-2 mb-3">' +
    //    '<div class="mb-3">' +
    //    '    <div class="position-relative">' +
    //    '        <img src="./images/reactions/happy.svg" height="25" class="position-absolute" id="reaction-icon" data-reaction="happy">' +
    //    '            <input type="text" maxlength="6" placeholder="000000" data-multiple="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold pbNumber">' +
    //    '                        </div>' +
    //    '                    </div>' +
    //    '    </div>',
    //_htmlForNewElementOfSeiesPB: '<div class="row">' +
    //    '<div class="col-5 col-md-4 mx-auto mb-3">' +
    //    '    <div class="mb-3">' +
    //    '        <div class="position-relative">' +
    //    '            <input type="text" maxlength="6" placeholder="000000" data-series="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold text-center">' +
    //    '        </div>' +
    //    '    </div>' +
    //    '</div>' +
    //    '<div class="col px-2 px-md-4">' +
    //    '    <hr class="horizontal-divider">' +
    //    '</div>' +
    //    '<div class="col-5 col-md-4 mx-auto mb-3">' +
    //    '    <div class="mb-3">' +
    //    '        <div class="position-relative">' +
    //    '            <input type="text" maxlength="6" placeholder="000000" data-series="true" class="form-control fs-30 pl-15 pr-15 font-caps fw-bold text-center pbNumber">' +
    //    '        </div>' +
    //    '    </div>' +
    //    '</div>' +
    //    '<div class="row">' +
    //    '    <div class="col-auto mx-auto">' +
    //    '        <button onclick="Prizbo.Index.RemoveInputForSeriesPB()" class="btn btn-danger btn-circle">' +
    //    '            <i class="fa fa-times"></i>' +
    //    '        </button>' +
    //    '    </div>' +
    //    '</div>' +
    //    '</div>',

    AddInputForMultiplePB: function () {

        $("#divMultiplePB").append($("#templateMultiplePB").html());

        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });
    },

    AddInputForSeriesPB: function () {
        $("#divSeriesPB").append($("#templateSeriesPB").html());

        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });
    },

    CheckIsDataValid: function (listOfPrizeBond) {

        var isValidData = false;

        if (typeof (listOfPrizeBond) == "object" && listOfPrizeBond.length != undefined)
        {
            for (var i = 0; i < listOfPrizeBond.length; i++)
            {
                if (listOfPrizeBond[i].length != 6 && isNaN(listOfPrizeBond[i]))
                {
                    isValidData = false;
                    break;
                }

                isValidData = true;
            }
        }

        return isValidData;
    },

    SearchForSinglePB: function () {
        const pbNumbers = [];
        pbNumbers.push($("#pbSingleNumber").val());

        if (!Prizbo.Index.CheckIsDataValid(pbNumbers)) {
            alert("Invalid data");
            return;
        }
        const data = {
            DenominationID: $("#pbType").attr("data-value"),
            DrawNumber: $("#pbDrawsDDLItem").attr("data-value"),
            PrizeBondNumbers: pbNumbers
        };

        Prizbo.Index.PostAJAXRequest(
            Prizbo.Index._prizeBondSearchURL,
            data,
            function (result, context) {
                $("#pbSingleDrawResult").empty();
                $("#pbSingleDrawResult").append(result);

                $('html, body').animate({
                    scrollTop: $("#pbSingleDrawResult").offset().top
                }, 500, 'linear');
            },
            function (error) {

            },
            function (xhr, status, context) {

            },
        );
    },

    SearchForMultiplePB: function () {
        const denominationID = $("#pbType").attr("data-value"),
            drawNumber = $("#pbDrawsDDLItem").attr("data-value"),
            pbNumbers = [];
        $("*[data-multiple='true']").each(function (i, elem) { pbNumbers.push($(elem).val()); });

        if (!checkIsDataValid(pbNumbers)) {
            alert("Invalid data");
            return;
        }

        // also check for duplicate data    

        const data = {
            DenominationID: denominationID,
            DrawNumber: drawNumber,
            PrizeBondNumbers: pbNumbers
        };

        Prizbo.Index.PostAJAXRequest(
            Prizbo.Index._prizeBondSearchURL,
            data,
            function (result, context) {
                $("#pbMultipleDrawResult").empty();
                $("#pbMultipleDrawResult").append(result);

                $('html, body').animate({
                    scrollTop: $("#pbMultipleDrawResult").offset().top
                }, 500, 'linear');
            },
            function (error) {

            },
            function (xhr, status, context) {

            },
        );
    },

    SearchForSeriesPB: function () {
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

        const data = {
            DenominationID: denominationID,
            DrawNumber: drawNumber,
            PrizeBondNumbers: pbNumbers
        };
        Prizbo.Index.PostAJAXRequest(
            Prizbo.Index._prizeBondSearchURL,
            data,
            function (result, context) {
                $("#pbSeriesDrawResult").empty();
                $("#pbSeriesDrawResult").append(result);

                $('html, body').animate({
                    scrollTop: $("#pbSeriesDrawResult").offset().top
                }, 500, 'linear');
            },
            function (error) {

            },
            function (xhr, status, context) {

            },
        );
    },

    SubscribePBInfo: function () {
        // Clear old subscriptions
        // Create new subscriptions
        $(".pbDrawListItem").click(function () {
            const _ = this;
            const showValue = $(_).data("show-value"),
                value = $(_).data("value");
            $("#pbDrawsDDLItem").html(value);
            $("#pbDrawsDDLItem").attr("data-value", showValue);
        });
    },

    GetAJAXRequest: function (url, callback, errorHandler, completeHandler) {
        return $.ajax({
            method: "GET",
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

                    // If status is 500, then display error
                    if (xhr.status && xhr.status == 500) {
                        console.error('An error occurred: \n\n' + err.Message + '\n\nPlease notify development.');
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
    },

    PostAJAXRequest: function (url, data, callback, errorHandler, completeHandler) {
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

                    // If status is 500, then display error
                    if (xhr.status && xhr.status == 500) {
                        console.error('An error occurred: \n\n' + err.Message + '\n\nPlease notify development.');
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
    },

    GetSinglePrizeBondNumber: function () {
        var prizeBondNumbers = [];
        prizeBondNumbers.push($("#pbSingleNumber").val());
        return prizeBondNumbers;
    },

    GetMultiplePrizeBondNumbers: function () {
        var prizeBondNumbers = [];
        return prizeBondNumbers;
    },

    GetSeriesPrizeBondNumbers: function () {
        var prizeBondNumbers = [];
        return prizeBondNumbers;
    },

    UpdateSearchResultView: function (htmlToRender) {
        $("#pbSingleDrawResult").empty();
        $("#pbSingleDrawResult").append(htmlToRender);
    },

    init: function () {
        // Custom pill radio select
        $('.pill-group').click(function () {
            $('.custom-pill-radio').removeClass(function (index, className) {
                return (className.match(/(^|\s)select-\S+/g) || []).join(' ');
            });
            $('.custom-pill-radio').addClass('select-' + $(this).attr('data-class'));
        });

        $("#pbSingleNumber").focus();

        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });

        Prizbo.Index.SubscribePBInfo();
        Prizbo.Index.SS = sessionStorage;
        Prizbo.Index.LS = localStorage;

        $(".pdType").click(function () {
            const _ = this;
            const showValue = $(_).data("show-value"),
                value = $(_).data("value");
            $("#pbType").html(value);
            $("#pbType").attr("data-value", showValue);
            $("#pbType").attr("data-show-value", value);

            Prizbo.Index.GetAJAXRequest(
                Prizbo.Index._denominationSearchURL + "?denominationID=" + showValue,
                function (result, context) {
                    $("#pbDrawsDDL").empty();
                    $("#pbDrawsDDL").append(result);
                    Prizbo.Index.SubscribePBInfo();
                },
                function (error) {

                },
                function (xhr, status, context) {

                },
            );
        });

        $("*[data-search='true']").on("keyup", function () {
            if ($(this).val().length == 6) {
                // Sudo:
                // check which prize bond search type is selected
                // gather data from input tags
                // check if that denomination and draw number exits in the array
                // call search API

                const searchType = $('ul#pbSearchOptions > li > label.active').text().toLowerCase();
                var prizeBondNumbers = [];

                switch (searchType) {
                    case "single":
                        prizeBondNumbers = Prizbo.Index.GetSinglePrizeBondNumber();
                        break;
                    case "multiple":
                        prizeBondNumbers = Prizbo.Index.GetMultiplePrizeBondNumbers();
                        break;
                    case "series":
                        prizeBondNumbers = Prizbo.Index.GetSeriesPrizeBondNumbers();
                        break;
                }

                if (!Prizbo.Index.CheckIsDataValid(prizeBondNumbers)) {
                    alert("Invalid data");
                    console.log("data : " + prizeBondNumbers + " for search type : " + searchType);
                    return;
                }
                var pbType = $("#pbType").attr("data-value"),
                    drawNumber = $("#pbDrawsDDLItem").attr("data-value");

                if (Prizbo.Index.SS.getItem(pbType + '-' + drawNumber) != null) {
                    var data = JSON.parse(Prizbo.Index.SS.getItem(pbType + '-' + drawNumber));
                    var searhData = _.filter(data, function (item) {
                        var foundData = _.find(prizeBondNumbers, function (obj) {
                            return obj == item.PrizeBondNumber;
                        });

                        if (foundData) {
                            return item;
                        }
                    });

                    if (searhData && searhData.length > 0) {
                        var template = $("#templateSearchSuccess").html();
                        Prizbo.Index.UpdateSearchResultView(_.template(template, { prizebondResults: searhData }));
                    }
                    else {
                        var template = $("#templateSearchFailure").html();
                        Prizbo.Index.UpdateSearchResultView(template);
                    }

                    
                }
                else {
                    const data = {
                        DenominationID: pbType,
                        DrawNumber: drawNumber,
                        PrizeBondNumbers: prizeBondNumbers
                    };

                    Prizbo.Index.PostAJAXRequest(
                        Prizbo.Index._prizeBondSearchURL,
                        data,
                        function (result, context) {
                            Prizbo.Index.UpdateSearchResultView(result);
                            var pbType = $("#pbType").attr("data-value"),
                                drawNumber = $("#pbDrawsDDLItem").attr("data-value");
                            Prizbo.Index.SS.setItem(pbType + '-' + drawNumber, $("#pbSearchResult").attr("data-additionalData"));
                            $("#pbSearchResult").removeAttr("data-additionalData");
                        },
                        function (error) {

                        },
                        function (xhr, status, context) {

                        },
                    );
                }
            }
        });

        window.scroll(0, 0);
    }
}
//$('html, body').animate({
//    scrollTop: $("#pbSingleDrawResult").offset().top
//}, 500, 'linear');