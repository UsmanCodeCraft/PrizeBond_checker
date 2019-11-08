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
    _pbMatchReaction: "./images/reactions/match.svg",
    _pbHappyReaction: "./images/reactions/happy.svg",
    _pbNotMatchReaction: "./images/reactions/sad.svg",
    _searchType: "",
    _prizeBondFound: false,
    _pbSingleNumber: null,
    _singleArrow: null,
    _multipleArrow: null,
    _seriesArrow: null,
    _multipleLang: 'multiple',
    _seriesLang: 'series',
    _singleLang: 'single',

    AddInputForMultiplePB: function () {
        Prizbo.Index._searchType = Prizbo.Index._multipleLang;
        Prizbo.Index.RemoveArrowIcon();
        var template = $("#templateMultiplePB").html();
        var elemId = new Date().getTime();
        var compiled = _.template(template);
        $("#divMultiplePB").append(compiled({ eid: elemId }));
        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });
        Prizbo.Index.SubscribeToPBNumberControl();
    },

    AddInputForSeriesPB: function () {
        Prizbo.Index._searchType = Prizbo.Index._seriesLang;
        Prizbo.Index.RemoveArrowIcon();
        var template = $("#templateSeriesPB").html();
        var elemId = new Date().getTime();
        var compiled = _.template(template);
        $("#divSeriesPB").append(compiled({ eid: elemId }));
        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });
        Prizbo.Index.SubscribeToPBNumberControl();

    },

    CheckIsDataValid: function (listOfPrizeBond) {

        var isValidData = false;

        if (typeof (listOfPrizeBond) == "object" && listOfPrizeBond.length != undefined) {
            for (var i = 0; i < listOfPrizeBond.length; i++) {
                if (listOfPrizeBond[i].length != 6 && isNaN(listOfPrizeBond[i])) {
                    isValidData = false;
                    break;
                }

                isValidData = true;
            }
        }

        return isValidData;
    },

    GetValidData: function (listOfPrizeBond) {

        //var validData = [];
        //var isValidData = true;

        var returnObj = { isValid: true, data: [] };

        if (Prizbo.Index._searchType != Prizbo.Index._seriesLang) {
            if (typeof (listOfPrizeBond) == "object" && listOfPrizeBond.length != undefined) {
                for (var i = 0; i < listOfPrizeBond.length; i++) {
                    if (listOfPrizeBond[i].length == 6 && !isNaN(listOfPrizeBond[i])) {
                        returnObj.data.push(listOfPrizeBond[i]);
                    }
                }
            }
        }
        else {
            var series = $("[id^= 'txtSeriesStart_']");

            _.each(series, function (single) {
                var id = single.id.split("_")[1];
                var start = $("#txtSeriesStart_" + id);
                var end = $("#txtSeriesEnd_" + id);

                if (start.val() > end.val()) {
                    alert("series start number should be greater than series end");
                    returnObj.isValid = false;
                    return returnObj;
                }

                for (var i = start.val(); i <= end.val(); i++)
                {
                    var j = _.clone(i.toString());
                    if (j.length < 6) {
                        if (j.length == 5) {
                            j = "0" + i;
                        }
                        else if (j.length == 4) {
                            j = "00" + i;
                        }
                        else if (j.length == 3) {
                            j = "000" + i;
                        }
                        else if (j.length == 2) {
                            j = "0000" + i;
                        }
                        else if (j.length == 1) {
                            j = "00000" + i;
                        }
                    }
                    returnObj.data.push(j);
                }
            });

        }

        return returnObj;
    },

    SearchForSinglePB: function () {
        const pbNumbers = [];
        pbNumbers.push(Prizbo.Index._pbSingleNumber.val());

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
        prizeBondNumbers.push(Prizbo.Index._pbSingleNumber.val());
        return prizeBondNumbers;
    },

    GetMultiplePrizeBondNumbers: function () {
        var prizeBondNumbers = [];
        $("*[data-multiple='true']").each(function (v, data) { prizeBondNumbers.push($(data).val()); });
        return prizeBondNumbers;
    },

    GetSeriesPrizeBondNumbers: function () {
        var prizeBondNumbers = [];
        $("*[data-series='true']").each(function (v, data) { prizeBondNumbers.push($(data).val()); });
        return prizeBondNumbers;
    },

    UpdateSearchResultView: function (htmlToRender) {
        switch (Prizbo.Index._searchType) {
            case Prizbo.Index._singleLang:
                $("#pbSingleDrawResult").empty();
                $("#pbSingleDrawResult").append(htmlToRender);
                break;
            case Prizbo.Index._multipleLang:
                $("#pbMultipleDrawResult").empty();
                $("#pbMultipleDrawResult").append(htmlToRender);
                break;
            case Prizbo.Index._seriesLang:
                $("#pbSeriesDrawResult").empty();
                $("#pbSeriesDrawResult").append(htmlToRender);
                break;
        }
    },

    SubscribeToPBNumberControl: function () {
        $("*[data-search='true']").on("keyup", function (event) {
            if ($(this).val().length == 6) {
                // Sudo:
                // check which prize bond search type is selected
                // gather data from input tags
                // check if that denomination and draw number exits in the array
                // call search API

                Prizbo.Index._searchType = $('ul#pbSearchOptions > li > label.active').text().toLowerCase();
                var prizeBondNumbersRAW = [];

                switch (Prizbo.Index._searchType) {
                    case Prizbo.Index._singleLang:
                        prizeBondNumbersRAW = Prizbo.Index.GetSinglePrizeBondNumber();
                        Prizbo.Index._singleArrow.remove();
                        break;
                    case Prizbo.Index._multipleLang:
                        prizeBondNumbersRAW = Prizbo.Index.GetMultiplePrizeBondNumbers();
                        Prizbo.Index._multipleArrow.remove();
                        break;
                    case Prizbo.Index._seriesLang:
                        prizeBondNumbersRAW = Prizbo.Index.GetSeriesPrizeBondNumbers();
                        Prizbo.Index._seriesArrow.remove();
                        break;
                }

                var json = Prizbo.Index.GetValidData(prizeBondNumbersRAW);

                if (!json.isValid) {
                    console.log(json.isValid);
                    return;
                }

                var prizeBondNumbers = json.data;
                var pbType = $("#pbType").attr("data-value"),
                    drawNumber = $("#pbDrawsDDLItem").attr("data-value");

                if (Prizbo.Index.SS.getItem(pbType + '-' + drawNumber) != null) {
                    var data = JSON.parse(Prizbo.Index.SS.getItem(pbType + '-' + drawNumber));
                    var searchData = _.filter(data, function (item) {
                        var foundData = _.find(prizeBondNumbers, function (obj) {
                            return obj == item.PrizeBondNumber;
                        });

                        if (foundData) {
                            return item;
                        }
                    });

                    if (searchData && searchData.length > 0) {
                        var template = $("#templateSearchSuccess").html();
                        var compiled = _.template(template);
                        Prizbo.Index.UpdateSearchResultView(compiled({ prizebondResults: searchData }));
                        Prizbo.Index._prizeBondFound = true;

                        switch (Prizbo.Index._searchType) {
                            case 'single':
                                Prizbo.Index._pbSingleNumber.addClass("input-match");
                                var smileyElem = Prizbo.Index._pbSingleNumber.prev();
                                smileyElem[0].src = Prizbo.Index._pbMatchReaction;
                                break;
                            case 'multiple':
                                // get elem where number matches
                                // update those elem color and smiley face
                                var elems = $("*[data-multiple='true']");
                                Prizbo.Index._searchData = searchData;
                                _.forEach(elems, function (elem) {
                                    var pbSearchNumber = elem.value;
                                    var foundData = _.find(Prizbo.Index._searchData, function (obj) {
                                        return obj.PrizeBondNumber == pbSearchNumber;
                                    });

                                    if (foundData) {
                                        $(elem).removeClass("input-nomatch");
                                        $(elem).addClass("input-match");
                                        var smileyElem = elem.previousElementSibling;
                                        smileyElem.src = Prizbo.Index._pbMatchReaction;
                                    }
                                    else if (elem.value.length == 6) {
                                        $(elem).addClass("input-nomatch");
                                        $(elem).removeClass("input-match");
                                        var smileyElem = elem.previousElementSibling;
                                        smileyElem.src = Prizbo.Index._pbNotMatchReaction;
                                    }
                                    else {
                                        $(elem).removeClass("input-nomatch");
                                        $(elem).removeClass("input-match");
                                    }

                                });
                                break;
                        }
                    }
                    else {
                        var template = $("#templateSearchFailure").html();
                        Prizbo.Index.UpdateSearchResultView(template);

                        switch (Prizbo.Index._searchType) {
                            case 'single':
                                Prizbo.Index._pbSingleNumber.addClass("input-nomatch");
                                var upsetElem = Prizbo.Index._pbSingleNumber.prev();
                                upsetElem[0].src = Prizbo.Index._pbNotMatchReaction;
                                break;

                            case 'multiple':
                                // get elem where not number matches
                                // update those elem color and smiley face
                                var elems = $("*[data-multiple='true']");
                                Prizbo.Index._searchData = searchData;

                                _.forEach(elems, function (elem) {
                                    var pbSearchNumber = elem.value;

                                    var foundData = _.find(Prizbo.Index._searchData, function (obj) {
                                        return obj.PrizeBondNumber != pbSearchNumber;
                                    });

                                    if (foundData) {
                                        $(elem).removeClass("input-match");
                                        $(elem).addClass("input-nomatch");
                                        var smileyElem = elem.previousElementSibling;
                                        smileyElem.src = Prizbo.Index._pbNotMatchReaction;
                                    }
                                    else if (elem.value.length == 6) {
                                        $(elem).addClass("input-nomatch");
                                        $(elem).removeClass("input-match");
                                        var smileyElem = elem.previousElementSibling;
                                        smileyElem.src = Prizbo.Index._pbNotMatchReaction;
                                    }
                                    else {
                                        $(elem).removeClass("input-nomatch");
                                        $(elem).removeClass("input-match");
                                    }
                                });
                                break;
                        }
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
            else {
                if (Prizbo.Index._searchType == 'single') {

                    if (Prizbo.Index._pbSingleNumber.hasClass("input-match") || Prizbo.Index._pbSingleNumber.hasClass("input-nomatch")) {
                        Prizbo.Index._pbSingleNumber.removeClass("input-match");
                        Prizbo.Index._pbSingleNumber.removeClass("input-nomatch");
                        var smileyElem = Prizbo.Index._pbSingleNumber.prev();
                        smileyElem[0].src = Prizbo.Index._pbHappyReaction;
                    }

                    Prizbo.Index._singleArrow.remove();
                }
                else if (Prizbo.Index._searchType == 'multiple' && (event.target.className.indexOf("input-match") != -1 || event.target.className.indexOf("input-nomatch") != -1)) {
                    // get elem where number matches
                    // update those elem color and smiley face
                    var element = $("#" + event.target.id);

                    element.removeClass("input-match");
                    element.removeClass("input-nomatch");
                    var smileyElem = element.prev();
                    smileyElem[0].src = Prizbo.Index._pbHappyReaction;
                }
            }
        });
    },

    RemoveInputForSeriesPB: function (elem) {
        $(elem).parent().remove();
    },

    RemoveInputForMultiplePB: function (elem) {
        $(elem).parent().parent().parent().remove();
    },

    RemoveArrowIcon: function () {
        switch (Prizbo.Index._searchType) {
            case Prizbo.Index._multipleLang:
                Prizbo.Index._multipleArrow.remove();
                break;
            case Prizbo.Index._seriesLang:
                Prizbo.Index._seriesArrow.remove();
                break;
        }
    },

    init: function () {
        // Custom pill radio select
        $('.pill-group').click(function () {
            $('.custom-pill-radio').removeClass(function (index, className) {
                return (className.match(/(^|\s)select-\S+/g) || []).join(' ');
            });
            $('.custom-pill-radio').addClass('select-' + $(this).attr('data-class'));
        });

        Prizbo.Index._pbSingleNumber = $("#pbSingleNumber");
        Prizbo.Index._pbSingleNumber.focus();
        Prizbo.Index._multipleArrow = $("#multipleArrow");
        Prizbo.Index._seriesArrow = $("#seriesArrow");
        Prizbo.Index._singleArrow = $("#singleArrow");

        // Restrict input to digits by using a regular expression filter.
        $(".pbNumber").inputFilter(function (value) {
            return /^\d*$/.test(value);
        });

        $(".pbNumber").on("keyup", function (value) {
            Prizbo.Index._searchType = $('ul#pbSearchOptions > li > label.active').text().toLowerCase();

            if ($(this).val().length > 1 && Prizbo.Index._searchType != 'single') {
                Prizbo.Index.RemoveArrowIcon();
            }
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

        Prizbo.Index.SubscribeToPBNumberControl();

        window.scroll(0, 0);
    }
}