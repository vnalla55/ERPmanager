function SearchReleaseAndTransferLog() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ReleaseAndTransferLogGrid").data("kendoGrid").dataSource.page(1);
    }
}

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

    $(document).on("change", "#columname", function (e) {
        var grid = $("#ReleaseAndTransferLogGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Log Date", ColumnName)) {
            grid.showColumn("LogDate");
        }
        else {
            grid.hideColumn("LogDate");
        }
        if (findValueInArray("Transfer Date", ColumnName)) {
            grid.showColumn("ReleaseTransferDate");
        }
        else {
            grid.hideColumn("ReleaseTransferDate");
        }
        if (findValueInArray("PO#", ColumnName)) {
            grid.showColumn("PoNumber");
        }
        else {
            grid.hideColumn("PoNumber");
        }
        if (findValueInArray("User", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
        if (findValueInArray("Recipient", ColumnName)) {
            grid.showColumn("RecipientName");
        }
        else {
            grid.hideColumn("RecipientName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingType");
        }
        else {
            grid.hideColumn("BillingType");
        }
        if (findValueInArray("Project", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
    });
    gridLoadHideColumn();
});

function gridLoadHideColumn() {
    var _url = '/POTransferLog/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ReleaseAndTransferLogGrid").data("kendoGrid");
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
                var grid = $("#ReleaseAndTransferLogGrid").data("kendoGrid");

                if (grid != undefined) {
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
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

    var grid = $("#ReleaseAndTransferLogGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'id') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'id') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
    //    }
    //}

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

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/POTransferLog/SaveGridColumnDynamic';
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

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchReleaseAndTransferLog();
    }
});


function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ReleaseAndTransferLogGrid");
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


function StatusFilterList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/POTransferLog/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}



function POTrnasferApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#lblReason").text("Approve Reason ")
        $("#modal-common .modal-title").text("Approve Reason");
        return;
    }
    var statuscode = 2;
    var _url = '/POTransferLog/ChangeApprovedStatusPOTransfer';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#ReleaseAndTransferLogGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function POTrnasferReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/POTransferLog/ChangeApprovedStatusPOTransfer';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#ReleaseAndTransferLogGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
    var statuscode = 3;
    var _url = '/POTransferLog/ChangeApprovedStatusPOTransfer';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $('#ReleaseAndTransferLogGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});


function POTransferNumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/POTransferLog/POTransferNumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POTransferUserNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/POTransferLog/POTransferUserNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POTransferReceiptNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/POTransferLog/POTransferReceiptNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POTransferBillingTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/POTransferLog/POTransferBillingTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POTransferProjectNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/POTransferLog/POTransferProjectNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}