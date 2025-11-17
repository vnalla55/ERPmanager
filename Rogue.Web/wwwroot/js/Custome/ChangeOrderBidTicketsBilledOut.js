$('#parentHorizontalTab').easyResponsiveTabs({
    type: 'default', //Types: default, vertical, accordion
    width: 'auto', //auto or any width like 600px
    fit: true, // 100% fit in a container
    tabidentify: 'hor_1', // The tab groups identifier
    activate: function (event) { // Callback function if tab is switched
        var $tab = $(this);
        var $info = $('#nested-tabInfo');
        var $name = $('span', $info);
        $name.text($tab.text());
        $info.show();
    }
});

$(document).on("click", "#ReviewTickets", function (e) {
    SetTimeOut("BidTicketsBilledOut");
});
$(document).on("click", "#InvoicedTickets", function (e) {
    SetTimeOut("InvoicedTicketsGrid");
});
function SetTimeOut(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}

function ReadParamTransport() {
    var ChangeOrderId = $("#ChangeOrderId").val();
    var SearchText = document.getElementById('SearchText').value;
    return {
        changeOrderId: ChangeOrderId,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        Search();
    }
});
function ProjectNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function Search() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#BidTicketsBilledOut").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("BidTicketsBilledOut");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $(document).on("change", "#columnChangeOrderBillingReviewTicket", function (e) {
        var grid = $("#BidTicketsBilledOut").data("kendoGrid");
        var ColumnName = $("#columnChangeOrderBillingReviewTicket").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("ServiceDate");
        }
        else {
            grid.hideColumn("ServiceDate");
        }
        if (findValueInArray("Ticket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Change Order Name", ColumnName)) {
            grid.showColumn("ChangeOrderName");
        }
        else {
            grid.hideColumn("ChangeOrderName");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Order By", ColumnName)) {
            grid.showColumn("OrderBy");
        }
        else {
            grid.hideColumn("OrderBy");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("Supervisor");
        }
        else {
            grid.hideColumn("Supervisor");
        }
        if (findValueInArray("AFE", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
        if (findValueInArray("Bid Class", ColumnName)) {
            grid.showColumn("BidClassName");
        }
        else {
            grid.hideColumn("BidClassName");
        }
        if (findValueInArray("Bid Item", ColumnName)) {
            grid.showColumn("BidItemName");
        }
        else {
            grid.hideColumn("BidItemName");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
    });

    $(document).on("change", "#columnChangeOrderBillingInvocedTickets", function (e) {
        var grid = $("#InvoicedTicketsGrid").data("kendoGrid");
        var ColumnName = $("#columnChangeOrderBillingInvocedTickets").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("ServiceDate");
        }
        else {
            grid.hideColumn("ServiceDate");
        }
        if (findValueInArray("Ticket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Change Order Name", ColumnName)) {
            grid.showColumn("ChangeOrderName");
        }
        else {
            grid.hideColumn("ChangeOrderName");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Order By", ColumnName)) {
            grid.showColumn("OrderBy");
        }
        else {
            grid.hideColumn("OrderBy");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("Supervisor");
        }
        else {
            grid.hideColumn("Supervisor");
        }
        if (findValueInArray("AFE", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
        if (findValueInArray("Bid Class", ColumnName)) {
            grid.showColumn("BidClassName");
        }
        else {
            grid.hideColumn("BidClassName");
        }
        if (findValueInArray("Bid Item", ColumnName)) {
            grid.showColumn("BidItemName");
        }
        else {
            grid.hideColumn("BidItemName");
        }
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
    });

    gridLoadHideTicketsBilledOutColumn("ChangeOrderBillingReviewTickets", "BidTicketsBilledOut");

    gridLoadHideTicketsBilledOutColumn("ChangeOrderBillingInvoicedTickets", "InvoicedTicketsGrid");

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

});

$("#columnChangeOrderBillingReviewTicket").selectpicker({
    liveSearch: true
});

$("#columnChangeOrderBillingInvocedTickets").selectpicker({
    liveSearch: true
});


function ReadParamTransportInvoicedTickets() {
    var ChangeOrderId = $("#ChangeOrderId").val();
    var SearchText = document.getElementById('SearchTextInvoicedTickets').value;
    return {
        changeOrderId: ChangeOrderId,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$("#SearchTextInvoicedTickets").keypress(function (event) {
    if (event.which == 13) {
        SearchTextInvoicedTickets();
    }
});

function SearchTextInvoicedTickets() {
    if (document.getElementById('SearchTextInvoicedTickets').value != null && document.getElementById('SearchTextInvoicedTickets').value.trim() != '') {
        $("#InvoicedTicketsGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchInvoicedTickets() {
    $("#SearchTextInvoicedTickets").val('');
    ClearAllFilters("InvoicedTicketsGrid");
}


function gridLoadHideTicketsBilledOutColumn(gridName, kendoGridName) {
    var _url = '/Common/GetGridViewColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        data: { gridName: gridName },
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                var grid = $('#' + kendoGridName).data("kendoGrid");
                if (grid != undefined) {
                    // Exclude the selection column from reordering
                    var selectionColumn = grid.columns[0]; // Assuming the selection column is the first one
                    var selectionColumnIndex = grid.columns.indexOf(selectionColumn);
                    response.Data.forEach(function (item, index) {
                        var columnName = item.ColumnName;
                        if (columnName !== 'select') {
                            // Show or hide columns
                            if (item.IsVisible) {
                                grid.showColumn(columnName);
                            } else {
                                grid.hideColumn(columnName);
                            }
                            var newIndex = index < selectionColumnIndex ? index : index + 1;
                            grid.reorderColumn(newIndex, grid.columns.find(c => c.field === columnName));
                        }
                    });
                }
            }
        },
        error: function () {
            // Handle errors here
        }
    });
}

function GridReviewTicketsSaveColumn(kendoGridName) {
    var grid = $('#' + kendoGridName).data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: "ChangeOrderBillingReviewTickets", columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}

function GridInvoicedTicketsSaveColumn(kendoGridName) {
    var grid = $('#' + kendoGridName).data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: "ChangeOrderBillingInvoicedTickets", columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
