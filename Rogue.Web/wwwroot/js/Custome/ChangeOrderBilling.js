function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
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
                read: "/ChangeOrderRequest/ChangeOrderProjectNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ChangeOrderNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ChangeOrderRequest/ChangeOrderNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function Search() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ChangeOrderBillingGrid").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ChangeOrderBillingGrid");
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
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#ChangeOrderBillingGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Change Order Name", ColumnName)) {
            grid.showColumn("ChangeOrderName");
        }
        else {
            grid.hideColumn("ChangeOrderName");
        }
        if (findValueInArray("Project Name", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
        if (findValueInArray("Total ($)", ColumnName)) {
            grid.showColumn("ProjectTotal");
        }
        else {
            grid.hideColumn("ProjectTotal");
        }
        if (findValueInArray("Cost ($)", ColumnName)) {
            grid.showColumn("ProjectCost");
        }
        else {
            grid.hideColumn("ProjectCost");
        }
        if (findValueInArray("Margin (%)", ColumnName)) {
            grid.showColumn("Profitmargin");
        }
        else {
            grid.hideColumn("Profitmargin");
        }
        if (findValueInArray("Current Total ($)", ColumnName)) {
            grid.showColumn("CurrentProjectTotal");
        }
        else {
            grid.hideColumn("CurrentProjectTotal");
        }
        if (findValueInArray("Current Cost ($)", ColumnName)) {
            grid.showColumn("CurrentProjectCost");
        }
        else {
            grid.hideColumn("CurrentProjectCost");
        }
        if (findValueInArray("Current Profit Margin (%)", ColumnName)) {
            grid.showColumn("CurrentProfitMargin");
        }
        else {
            grid.hideColumn("CurrentProfitMargin");
        }
        if (findValueInArray("Remaining Total ($)", ColumnName)) {
            grid.showColumn("RemainingTotal");
        }
        else {
            grid.hideColumn("RemainingTotal");
        }
        if (findValueInArray("Remaining Cost ($)", ColumnName)) {
            grid.showColumn("RemainingCost");
        }
        else {
            grid.hideColumn("RemainingCost");
        }
        if (findValueInArray("Tickets", ColumnName)) {
            grid.showColumn("Tickets");
        }
        else {
            grid.hideColumn("Tickets");
        }
        if (findValueInArray("Total Invoiced ($)", ColumnName)) {
            grid.showColumn("TotalBilledOut");
        }
        else {
            grid.hideColumn("TotalBilledOut");
        }
        if (findValueInArray("Remaining ($)", ColumnName)) {
            grid.showColumn("RemainingBillOut");
        }
        else {
            grid.hideColumn("RemainingBillOut");
        }
    });
    gridLoadHideColumn();
});

function gridLoadHideColumn() {
    var _url = '/ChangeOrderRequest/GetGridColumnChangeOrderBillingDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ChangeOrderBillingGrid").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#ChangeOrderBillingGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}


function gridSaveColumn() {

    var grid = $("#ChangeOrderBillingGrid").data("kendoGrid");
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
        var _url = '/ChangeOrderRequest/SaveGridColumnChangeOrderBillingDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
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
$("#columname").selectpicker({
    liveSearch: true
});

function ExportCOBillAllPages() {
    var request = GetGridDataSourceRequest("ChangeOrderBillingGrid");
    var dataSource = $("#ChangeOrderBillingGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ChangeOrderRequest/ExportCOBillAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}