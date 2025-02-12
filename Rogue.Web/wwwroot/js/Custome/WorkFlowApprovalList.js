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
        $("#WorkFlowApprovalList").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchWorkFlowApproval() {
    $("#SearchText").val('');
    ClearAllFilters("WorkFlowApprovalList");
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
    var grid = $("#WorkFlowApprovalList").data("kendoGrid");
    var ColumnName = $("#columname").val();
    if (findValueInArray("Approval Type", ColumnName)) {
        grid.showColumn("ApprovalType");
    }
    else {
        grid.hideColumn("ApprovalType");
    }
    if (findValueInArray("Level", ColumnName)) {
        grid.showColumn("HierarchyLevel");
    }
    else {
        grid.hideColumn("HierarchyLevel");
    }
    if (findValueInArray("Criteria", ColumnName)) {
        grid.showColumn("Criteria");
    }
    else {
        grid.hideColumn("Criteria");
    }
    if (findValueInArray("Approver", ColumnName)) {
        grid.showColumn("ApproverName");
    }
    else {
        grid.hideColumn("ApproverName");
    }
    if (findValueInArray("Alternate Approver", ColumnName)) {
        grid.showColumn("AlternateApproverName");
    }
    else {
        grid.hideColumn("AlternateApproverName");
    }

});


function deleteWorkFlowApproval(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageWorkFlowApproval/Delete?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#WorkFlowApprovalList').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


function ApprovalTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageWorkFlowApproval/ApprovalTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function LevelFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageWorkFlowApproval/LevelFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function gridLoadHideColumnWF() {
    var gridName = "WorkFlowApprovalList";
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
                    var grid = $("#WorkFlowApprovalList").data("kendoGrid");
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
                var grid = $("#WorkFlowApprovalList").data("kendoGrid");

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

    var grid = $("#WorkFlowApprovalList").data("kendoGrid");
    var columns = grid.columns;
    var gridName = "WorkFlowApprovalList";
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

function showMoreCriteria(data) {
    var ItemClassName = "";
    if (data != null && data != undefined) {
        if (data.Criteria != null && data.Criteria != "" && data.Criteria.length > 1) {
            var top3 = data.Criteria.split('<br/>');  // Split by <br/>
            if (top3.length > 3) {
                // Show the first 3 items
                ItemClassName = top3[0] + '<br/>' +
                    top3[1] + '<br/>' +
                    top3[2] + '<br/>' +
                    ' <a href="javascript:void(0)" onClick="ViewMoreCriteria(`' + data.Criteria + '`)">...show more</a>';
            } else {
                // If there are 3 or fewer, show all
                for (let i = 0; i < top3.length; i++) {
                    ItemClassName += top3[i] + "<br/>";
                }
            }
        }
    }
    return ItemClassName;
}

function showApprover(data) {
    var approverName = "";
    if (data != null && data != undefined) {
        if (data.ApproverName != null && data.ApproverName != "" && data.ApproverName.length > 1) {
            var apr = data.ApproverName.split(',');
            for (let i = 0; i < apr.length; i++) {
                approverName += apr[i] + "<br>";
            }
        }
    }
    return approverName;
}

function showAlternateApprover(data) {
    var approverName = "";
    if (data != null && data != undefined) {
        if (data.AlternateApproverName != null && data.AlternateApproverName != "" && data.AlternateApproverName.length > 1) {
            var apr = data.AlternateApproverName.split(',');
            for (let i = 0; i < apr.length; i++) {
                approverName += apr[i] + "<br>";
            }
        }
    }
    return approverName;
}

function ViewMoreCriteria(ItemClassName) {
    $("#ViewNote").modal('show');
    var finalcrit = "";
    var crit = ItemClassName.split(',,');

    for (let i = 0; i < crit.length; i++) {
        finalcrit += crit[i] + "<br/>";
    }
    $("#ViewNote .modal-body #txtFullNote").html(finalcrit);
}