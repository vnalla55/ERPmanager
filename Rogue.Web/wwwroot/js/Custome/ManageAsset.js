var checkedIds = {};
var checkedStatus = [];

var EventStatusId;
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

    //GetGridViewColumnDynamic();
    $(document).on("change", "#columname", function (e) {
        var grid = $("#ManageAssetGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Asset ID", ColumnName)) {
            grid.showColumn("AssetId");
        }
        else {
            grid.hideColumn("AssetId");
        }
        if (findValueInArray("Item Description", ColumnName)) {
            grid.showColumn("ItemDescription");
        }
        else {
            grid.hideColumn("ItemDescription");
        }
        if (findValueInArray("Brand", ColumnName)) {
            grid.showColumn("Brand");
        }
        else {
            grid.hideColumn("Brand");
        }
        if (findValueInArray("Purchase Date", ColumnName)) {
            grid.showColumn("PurchaseDate");
        }
        else {
            grid.hideColumn("PurchaseDate");
        }
        if (findValueInArray("cost ($)", ColumnName)) {
            grid.showColumn("Cost");
        }
        else {
            grid.hideColumn("Cost");
        }
        if (findValueInArray("Purchased From", ColumnName)) {
            grid.showColumn("PurchasedFrom");
        }
        else {
            grid.hideColumn("PurchasedFrom");
        }
        if (findValueInArray("Model", ColumnName)) {
            grid.showColumn("Model");
        }
        else {
            grid.hideColumn("Model");
        }
        if (findValueInArray("Serial", ColumnName)) {
            grid.showColumn("SerialOrVin");
        }
        else {
            grid.hideColumn("SerialOrVin");
        }
        if (findValueInArray("Branch Location", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
        if (findValueInArray("Asset Location", ColumnName)) {
            grid.showColumn("AssetLocationName");
        }
        else {
            grid.hideColumn("AssetLocationName");
        }
        if (findValueInArray("Category", ColumnName)) {
            grid.showColumn("AssetCategoryName");
        }
        else {
            grid.hideColumn("AssetCategoryName");
        }
        if (findValueInArray("Department", ColumnName)) {
            grid.showColumn("DepartmentName");
        }
        else {
            grid.hideColumn("DepartmentName");
        }

        if (findValueInArray("Assigned To", ColumnName)) {
            grid.showColumn("AssignedToName");
        }
        else {
            grid.hideColumn("AssignedToName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("Status");
        }
        else {
            grid.hideColumn("Status");
        }
        if (findValueInArray("Relation", ColumnName)) {
            grid.showColumn("Relation");
        }
        else {
            grid.hideColumn("Relation");
        }
        if (findValueInArray("Leased To", ColumnName)) {
            grid.showColumn("LeasedTo");
        }
        else {
            grid.hideColumn("LeasedTo");
        }
        if (findValueInArray("Customer Location", ColumnName)) {
            grid.showColumn("CustomerLocationName");
        }
        else {
            grid.hideColumn("CustomerLocationName");
        }
        if (findValueInArray("Check Out Date", ColumnName)) {
            grid.showColumn("CheckOutDate");
        }
        else {
            grid.hideColumn("CheckOutDate");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Notes", ColumnName)) {
            grid.showColumn("Notes");
        }
        else {
            grid.hideColumn("Notes");
        }
        if (findValueInArray("Date Created", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Created By", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
    });
    gridLoadHideColumn();
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

});
//function gridLoadHideColumn() {
//    var _url = '/ManageAsset/GetGridColumnDynamic';
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != null) {
//                response.Data.forEach(function (item) {
//                    var grid = $("#ManageAssetGrid").data("kendoGrid");
//                    if (grid != undefined) {
//                        var ColumnName = item.ColumnName;
//                        if (item.IsVisible) {
//                            grid.showColumn(ColumnName);
//                        } else {
//                            grid.hideColumn(ColumnName);
//                        }
//                    }
//                });

//            }
//        },
//        error: function () {
//        }
//    });
//}
function gridLoadHideColumn() {
    var _url = '/ManageAsset/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                var grid = $("#ManageAssetGrid").data("kendoGrid");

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

function gridSaveColumn() {

    var grid = $("#ManageAssetGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'Id') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'Id') {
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
        var _url = '/ManageAsset/SaveGridColumnDynamic';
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
        toastr.info("Please select Setup Columns.", "Info");
    }
}

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}
$("#columname").selectpicker({
    liveSearch: true
});


$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(function () {
    $("body").delegate('#datetimepicker1, #datetimepicker2, #datetimepicker3', "focusin", function () {
        $(this).datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });
});

function SearchManageAsset() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ManageAssetGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchManageAsset();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ManageAssetGrid");
}

//DeleteAsset
function DeleteAsset(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageAsset/AssetDelete?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#ManageAssetGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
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

$(document).on("change", "#AssetEvent", function (e) {
    var checked = [];

    for (var i in checkedIds) {
        if (checkedIds[i]) {
            checked.push(i);
        }
    }
    if (checked.length == 0) {
        toastr.info("Please select asset!!");
        $("#AssetEvent").val("");
        return;
    }
    var StatusId = $(this).val();
    var ModelTitle = "";
    if (EventStatusId != 0) {
        if (EventStatusId == parseInt(StatusId)) {
            toastr.info("This event is already performed please select diffrent event!");
            $("#AssetEvent").val("");
            return;
        }
    }

    if (StatusId == "0") {
        if (checked.length == 1) {
            window.location.href = "ManageAsset/Edit?assetId=" + checked[0];
        }
        else {
            toastr.info("Please select only one asset!!");
            $("#AssetEvent").val("");
            return;
        }
    }
    else if (StatusId == "1") {
        ModelTitle = "Check Out";
    }
    else if (StatusId == "2") {
        ModelTitle = "Check In";
    }
    //else if (StatusId == "3") {
    //    ModelTitle = "EOG";
    //}
    else if (StatusId == "3") {
        ModelTitle = "Lost/Missing Asset";
    }
    else if (StatusId == "4") {
        ModelTitle = "Found Asset";
    }
    else if (StatusId == "5") {
        ModelTitle = "Repair Asset";
    }
    else if (StatusId == "6") {
        ModelTitle = "Broken Asset";
    }
    else if (StatusId == "8") {
        ModelTitle = "Dispose Asset";
    }
    else if (StatusId == "10") {
        ModelTitle = "Sell Asset";
    }
    else if (StatusId == "11") {
        ModelTitle = "Lease Start";
    }
    else if (StatusId == "12") {
        ModelTitle = "Lease Return";
    }
    else if (StatusId == "13") {
        ModelTitle = "Lease Transfer";
    }
    else if (StatusId == "14") {
        ModelTitle = "Reserve";
    }
    if (StatusId != " ") {
        var _url = '/ManageAsset/GetEventModel';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { assetStatus: StatusId, assetIds: checked },
            success: function (result) {
                $("#StatusModel").modal('show');
                $("#StatusModel .modal-title").html(ModelTitle);
                $("#StatusModel .modal-body").html(result);

                $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                    format: 'MM/DD/YYYY'
                });


                $(".EmpName").hide();
                $(".EmpAsset").hide();
                $(".IsLocation").hide();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
    $("#AssetEvent").val("");
});

$(document).on("click", "#btnCancel", function (e) {
    $("#StatusModel").modal('hide');
});

$(document).ready(function () {

    $("#EmployeeId").removeClass("ignore");
    $("#BranchLocationId").removeClass("ignore");


    var grid = $("#ManageAssetGrid").data("kendoGrid");
    grid.table.on("click", ".checkbox", selectRow);

    $('input[type=radio][name=IsCheckedOutToEmployee]').change(function () {
        if ($('input[name=IsCheckedOutToEmployee]:checked').val() == "True") {
            $(".IsEmployee").show();
            $(".IsLocation").hide();
        }
        else {
            $(".IsEmployee").hide();
            $(".IsLocation").show();
        }
    });

    $(document).on("submit", "#formCheckOutAsset", function (e) {

        $("#EmployeeId").addClass("ignore");
        $("#BranchLocationId").addClass("ignore");

        CheckOutAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLostAsset", function (e) {
        LostAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formCheckInAsset", function (e) {
        $("#EmployeeId").addClass("ignore");
        $("#BranchLocationId").addClass("ignore");
        CheckInValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formFoundAsset", function (e) {
        FoundAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formBrokenAsset", function (e) {
        BrokenAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formRepairAsset", function (e) {
        RepairAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formDisposeAsset", function (e) {
        DisposeAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formSellAsset", function (e) {
        SellAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLeaseStartAsset", function (e) {
        LeaseStartAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLeaseReturnAsset", function (e) {
        LeaseReturnAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLeaseReserveAsset", function (e) {
        LeaseReserveAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formLeaseTransferAsset", function (e) {
        LeaseTransferAssetValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#StatusModel").modal('hide');
                    window.location.href = "/ManageAsset/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $('input[type=radio][name=IsReserveForCustomer]').change(function () {
        if ($('input[name=IsReserveForCustomer]:checked').val() == "True") {
            $(".EmpName").hide();
            $(".EmpAsset").hide();
            $(".CusRep").show();
            $(".CusLoc").show();
        }
        else {
            $(".EmpName").show();
            $(".EmpAsset").show();
            $(".CusRep").hide();
            $(".CusLoc").hide();
        }
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })
});

$(document).on("change", ".CustomerId", function (e) {
    var _url = '/ManageAsset/CustomerRepDdl?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CustomerRepId").empty();
                $("#CustomerRepId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CustomerRepId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".CusId", function (e) {
    var _url = '/ManageAsset/CustomerRepDdl?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CustomerRepresentativeId").empty();
                $("#CustomerRepresentativeId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CustomerRepresentativeId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".LSACusId", function (e) {
    var _url = '/ManageAsset/CustomerRepAndLeaseDdl?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".LSACusRe").empty();
                $(".LSACusRe").append("<option value>-- Select --</option>");
                $(".LeaseLocation").empty();
                $(".LeaseLocation").append("<option value>-- Select --</option>");
                if (response.Data.ListOfCustomerRepresentative.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomerRepresentative.length; i++) {
                        $(".LSACusRe").append("<option value='" + response.Data.ListOfCustomerRepresentative[i].Value + "'>" + response.Data.ListOfCustomerRepresentative[i].Text + "</option>");
                    }
                }
                if (response.Data.ListOfCustomerLocation.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomerLocation.length; i++) {
                        $(".LeaseLocation").append("<option value='" + response.Data.ListOfCustomerLocation[i].Value + "'>" + response.Data.ListOfCustomerLocation[i].Text + "</option>");
                    }
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".LTCus", function (e) {
    var _url = '/ManageAsset/CustomerRepAndLeaseDdl?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".LTCusRep").empty();
                $(".LTCusRep").append("<option value>-- Select --</option>");
                $(".LTCusLoc").empty();
                $(".LTCusLoc").append("<option value>-- Select --</option>");
                if (response.Data.ListOfCustomerRepresentative.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomerRepresentative.length; i++) {
                        $(".LTCusRep").append("<option value='" + response.Data.ListOfCustomerRepresentative[i].Value + "'>" + response.Data.ListOfCustomerRepresentative[i].Text + "</option>");
                    }
                }
                if (response.Data.ListOfCustomerLocation.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomerLocation.length; i++) {
                        $(".LTCusLoc").append("<option value='" + response.Data.ListOfCustomerLocation[i].Value + "'>" + response.Data.ListOfCustomerLocation[i].Text + "</option>");
                    }
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", 'input[type=radio][name=IsReserveForCustomer]', function () {
    if ($('input[name=IsReserveForCustomer]:checked').val() == "True") {
        $(".EmpName").hide();
        $(".EmpAsset").hide();
        $(".CusRep").show();
        $(".CusLoc").show();
    }
    else {
        $(".EmpName").show();
        $(".EmpAsset").show();
        $(".CusRep").hide();
        $(".CusLoc").hide();
    }
});

$(document).on("change", 'input[type=radio][name=IsCheckedOutToEmployee]', function () {
    if ($('input[name=IsCheckedOutToEmployee]:checked').val() == "True") {
        $(".IsEmployee").show();
        $(".IsLocation").hide();
    }
    else {
        $(".IsEmployee").hide();
        $(".IsLocation").show();
    }
});

function selectRow() {
    var checked = this.checked,
        row = $(this).closest("tr"),
        grid = $("#ManageAssetGrid").data("kendoGrid"),
        dataItem = grid.dataItem(row);

    if (dataItem.IsTransactAsWhole == false) {
        // Update the checkedIds dictionary
        checkedIds[dataItem.id] = checked;
    } else {
        checked = false;
    }

    if (checked) {
        row.addClass("k-state-selected");
    } else {
        row.removeClass("k-state-selected");
        // Remove the ID from the checked list if unchecked
        delete checkedIds[dataItem.id];
    }
}

function CheckOutAssetValidation() {
    $("#formCheckOutAsset").validate({
        ignore: ".ignore",
        rules: {
            CheckOutDate: { required: true },
            AssetLocationId: { required: true },
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function CheckInValidation() {
    $("#formCheckInAsset").validate({
        ignore: ".ignore",
        rules: {
            CheckInDate: { required: true },
            AssetLocationId: { required: true },

        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function LostAssetValidation() {
    $("#formLostAsset").validate({
        rules: {
            LostDate: { required: true },
            Notes: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function FoundAssetValidation() {
    $("#formFoundAsset").validate({
        rules: {
            FoundDate: { required: true },
            Notes: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function BrokenAssetValidation() {
    $("#formBrokenAsset").validate({
        rules: {
            BrokenOn: { required: true },
            Notes: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function RepairAssetValidation() {
    $("#formRepairAsset").validate({
        rules: {
            ScheduleOn: { required: true },
            RepairCost: { required: true },
            CompletedOn: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}


function DisposeAssetValidation() {
    $("#formDisposeAsset").validate({
        rules: {
            DisposedOn: { required: true },
            CustomerId: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function SellAssetValidation() {
    $("#formSellAsset").validate({
        rules: {
            SaleDate: { required: true },
            CustomerId: { required: true },
            SaleAmount: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function LeaseStartAssetValidation() {
    $("#formLeaseStartAsset").validate({
        rules: {
            LeaseBeginsDate: { required: true },
            LeaseEndDate: { required: true },
            CustomerId: { required: true },
            CustomerLocationId: { required: true },
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function LeaseReturnAssetValidation() {
    $("#formLeaseReturnAsset").validate({
        rules: {
            LeaseEndDate: { required: true },
            BranchLocationId: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function LeaseReserveAssetValidation() {
    $("#formLeaseReserveAsset").validate({
        rules: {
            ReserveBeginsDate: { required: true },
            ReserveEndsDate: { required: true },
            ReserveTypeId: { required: true },
            CustomerLocationId: { required: true },
            AssetLocationId: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

function LeaseTransferAssetValidation() {
    $("#formLeaseTransferAsset").validate({
        rules: {
            LeaseBeginsDate: { required: true },
            LeaseEndDate: { required: true },
            CustomerId: { required: true },
            CustomerLocationId: { required: true },
            SupervisorId: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}



function ManageAssetIdsListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetIdsListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAseetItemDescriptionListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAseetItemDescriptionListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetBrandListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetBrandListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetPurchasedFromListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetPurchasedFromListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetModelListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetModelListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetSerialListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetSerialListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetBranchLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetBranchLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetCategoryListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetCategoryListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetDepartmentListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetDepartmentListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetAssignedToListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetAssignedToListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetStatusListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetStatusListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetRelationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetRelationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetLeaseToListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetLeaseToListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetCustomerLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetCustomerLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ManageAssetCreatedByListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageAsset/ManageAssetCreatedByListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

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

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#ManageAssetGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        if (dataItem.ApprovedStatus == 1) {
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ManageAsset/ChangeApprovedStatus',
                    data: { alIdS: idSArr, status: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            CommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            CommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Pending Asset.", "Validation");
    }
}


// SuperAdmin only Grid approve /reject
function ApproveOrReject(JobTicketId, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/ManageAsset/ChangeApprovedStatus',
                data: { alIdS: JobTicketId, status: status },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(JobTicketId);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/ManageAsset/ChangeApprovedStatus',
        data: { alIdS: IdS, status: status, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#ManageAssetGrid').data('kendoGrid').dataSource.read();
}