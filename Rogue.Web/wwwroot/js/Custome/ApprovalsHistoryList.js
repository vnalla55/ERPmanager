function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $("#SearchText").keypress(function (event) {
        if (event.which == 13) {
            SearchWorkFlowApproval();
        }
    });

    gridLoadHideColumnWF();

});


function SearchWorkFlowApproval() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ApprovalsHistoryList").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchWorkFlowApproval() {
    $("#SearchText").val('');
    ClearAllFilters("ApprovalsHistoryList");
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




$(document).on("change", "#columname", function (e) {
    var grid = $("#ApprovalsHistoryList").data("kendoGrid");
    var ColumnName = $("#columname").val();
    if (findValueInArray("Approval Type", ColumnName)) {
        grid.showColumn("ApprovalType");
    }
    else {
        grid.hideColumn("ApprovalType");
    }
    if (findValueInArray("No", ColumnName)) {
        grid.showColumn("No");
    }
    else {
        grid.hideColumn("No");
    }
    if (findValueInArray("Create Date", ColumnName)) {
        grid.showColumn("CreateDate");
    }
    else {
        grid.hideColumn("CreateDate");
    }
    if (findValueInArray("Request By", ColumnName)) {
        grid.showColumn("RequestBy");
    }
    else {
        grid.hideColumn("RequestBy");
    }
    
});




function ApprovalTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ApprovalHistory/ApprovalTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function gridLoadHideColumnWF() {
    var gridName = "ApprovalsHistoryList";
    var _url = '/Common/GetGridViewColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        data: { gridName: gridName },
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ApprovalsHistoryList").data("kendoGrid");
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
                var grid = $("#ApprovalsHistoryList").data("kendoGrid");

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

    var grid = $("#ApprovalsHistoryList").data("kendoGrid");
    var columns = grid.columns;
    var gridName = "ApprovalsHistoryList";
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
            data: { gridName: gridName, columnList: arr },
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

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/Common/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
