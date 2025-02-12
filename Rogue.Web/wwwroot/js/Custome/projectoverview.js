
$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    
    $("#txtGrossProfitByProjectSearch").keypress(function (event) {
        if (event.which == 13) {
            SearchGrossProfitByProject();
        }
    });

    $("#txtCostByProjectSearch").keypress(function (event) {
        if (event.which == 13) {
            SearchCostByProject();
        }
    });

    $("#txtStatusByProjectSearch").keypress(function (event) {
        if (event.which == 13) {
            SearchStatusByProject();
        }
    });

    $("#columnameGrossProfitByProject").selectpicker({
        liveSearch: true
    });

    $("#columnameCostByProject").selectpicker({
        liveSearch: true
    });

    $("#columnameStatusByProject").selectpicker({
        liveSearch: true
    });

    $(document).on("change", "#columnameGrossProfitByProject", function (e) {
        var grid = $("#GrossProfitByProjectGrid").data("kendoGrid");
        var ColumnName = $("#columnameGrossProfitByProject").val();
        if (findValueInArray("Project Name", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
        if (findValueInArray("Current Project Total ($)", ColumnName)) {
            grid.showColumn("CurrentProjectTotal");
        }
        else {
            grid.hideColumn("CurrentProjectTotal");
        }
        if (findValueInArray("Total Project Cost ($)", ColumnName)) {
            grid.showColumn("CurrentTotalProjectCost");
        }
        else {
            grid.hideColumn("CurrentTotalProjectCost");
        }
        if (findValueInArray("Current Gross Profit ($)", ColumnName)) {
            grid.showColumn("CurrentGrossProfit");
        }
        else {
            grid.hideColumn("CurrentGrossProfit");
        }
        if (findValueInArray("Current Gross Profit %", ColumnName)) {
            grid.showColumn("CurrentGrossProfitPercentage");
        }
        else {
            grid.hideColumn("CurrentGrossProfitPercentage");
        }
        
    });

    $(document).on("change", "#columnameCostByProject", function (e) {
        var grid = $("#CostByProjectGrid").data("kendoGrid");
        var ColumnName = $("#columnameCostByProject").val();
        if (findValueInArray("Project Name", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
        if (findValueInArray("Total Project Cost ($)", ColumnName)) {
            grid.showColumn("CurrentTotalProjectCost");
        }
        else {
            grid.hideColumn("CurrentTotalProjectCost");
        }
        if (findValueInArray("Current Project Cost ($)", ColumnName)) {
            grid.showColumn("CurrentProjectCost");
        }
        else {
            grid.hideColumn("CurrentProjectCost");
        }
        if (findValueInArray("Open PO Cost ($)", ColumnName)) {
            grid.showColumn("OpenPOCost");
        }
        else {
            grid.hideColumn("OpenPOCost");
        }
        if (findValueInArray("Remaining Cost ($)", ColumnName)) {
            grid.showColumn("RemainingCost");
        }
        else {
            grid.hideColumn("RemainingCost");
        }
        if (findValueInArray("Remaining Cost %", ColumnName)) {
            grid.showColumn("RemainingCostPercentage");
        }
        else {
            grid.hideColumn("RemainingCostPercentage");
        }

    });

    $(document).on("change", "#columnameStatusByProject", function (e) {
        var grid = $("#StatusByProjectGrid").data("kendoGrid");
        var ColumnName = $("#columnameStatusByProject").val();
        if (findValueInArray("Project Name", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
        if (findValueInArray("Original Project Total ($)", ColumnName)) {
            grid.showColumn("OriginalProjectTotal");
        }
        else {
            grid.hideColumn("OriginalProjectTotal");
        }
        if (findValueInArray("Approved Change Order Total ($)", ColumnName)) {
            grid.showColumn("ApprovedChangeOrderTotal");
        }
        else {
            grid.hideColumn("ApprovedChangeOrderTotal");
        }
        if (findValueInArray("No Of Change Orders", ColumnName)) {
            grid.showColumn("NoOfChangeOrders");
        }
        else {
            grid.hideColumn("NoOfChangeOrders");
        }
        if (findValueInArray("Revised Project Total ($)", ColumnName)) {
            grid.showColumn("RevisedProjectTotal");
        }
        else {
            grid.hideColumn("RevisedProjectTotal");
        }

    });

    gridLoadHideColumnList('GrossProfitByProject','GrossProfitByProjectGrid');
    gridLoadHideColumnList('StatusByProject','StatusByProjectGrid');
    gridLoadHideColumnList('CostByProject', 'CostByProjectGrid');

    $(document).on("click", "#tabGrossProfitByProject", function (e) {
        SetTimeOutTabsKendoGridPages("GrossProfitByProjectGrid");
    });

    $(document).on("click", "#tabCostByproject", function (e) {
        SetTimeOutTabsKendoGridPages("CostByProjectGrid");
    });

    $(document).on("click", "#tabStatusByProject", function (e) {
        SetTimeOutTabsKendoGridPages("StatusByProjectGrid");
    });

});


function SetTimeOutTabsKendoGridPages(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}

function ReadParamGrossProfitByProject() {
    var SearchText = document.getElementById('txtGrossProfitByProjectSearch').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


function SearchGrossProfitByProject() {
    if (document.getElementById('txtGrossProfitByProjectSearch').value != null && document.getElementById('txtGrossProfitByProjectSearch').value.trim() != '') {
        $("#GrossProfitByProjectGrid").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearchGrossProfitByProject() {
    $("#txtGrossProfitByProjectSearch").val('');
    ClearAllFilters("GrossProfitByProjectGrid");
}


function ReadParamCostByProject() {
    var SearchText = document.getElementById('txtCostByProjectSearch').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchCostByProject() {
    if (document.getElementById('txtCostByProjectSearch').value != null && document.getElementById('txtCostByProjectSearch').value.trim() != '') {
        $("#CostByProjectGrid").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearchCostByProject() {
    $("#txtCostByProjectSearch").val('');
    ClearAllFilters("CostByProjectGrid");
}


function ReadParamStatusByProject() {
    var SearchText = document.getElementById('txtStatusByProjectSearch').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchStatusByProject() {
    if (document.getElementById('txtStatusByProjectSearch').value != null && document.getElementById('txtStatusByProjectSearch').value.trim() != '') {
        $("#StatusByProjectGrid").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearchStatusByProject() {
    $("#txtStatusByProjectSearch").val('');
    ClearAllFilters("StatusByProjectGrid");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        //$("#" + gridName).data("kendoGrid").dataSource.read();
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}


function GPPProjectNameFilter(element) {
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

function gridLoadHideColumnList(gridName,kendoGridName) {
    var _url = '/Common/GetGridViewColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        data: { gridName:gridName},
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $('#' + kendoGridName).data("kendoGrid");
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
                var grid = $('#' + kendoGridName).data("kendoGrid");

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


function gridSaveColumnDynamic(gridName,kendoGridName) {

    var grid = $('#'+kendoGridName).data("kendoGrid");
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
        //var _url = '/ProjectOverview/SaveGrossProfitByProjectGridColumns';
        var _url = '/Common/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { gridName: gridName,columnList: arr },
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

function ExportGrossProjAllPages() {
    debugger
    var request = GetGridDataSourceRequest("GrossProfitByProjectGrid");
    var dataSource = $("#GrossProfitByProjectGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ProjectOverview/ExportGrossProjAllAssigned' + '?' + request + "&SearchText=" + $('#txtGrossProfitByProjectSearch').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}

function ExportCostProjAllPages() {
    var request = GetGridDataSourceRequest("CostByProjectGrid");
    var dataSource = $("#CostByProjectGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ProjectOverview/ExportCostProjAllAssigned' + '?' + request + "&SearchText=" + $('#txtCostByProjectSearch').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}

function ExportStatusProjAllPages() {
    var request = GetGridDataSourceRequest("StatusByProjectGrid");
    var dataSource = $("#StatusByProjectGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ProjectOverview/ExportStatusProjAllAssigned' + '?' + request + "&SearchText=" + $('#txtStatusByProjectSearch').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}