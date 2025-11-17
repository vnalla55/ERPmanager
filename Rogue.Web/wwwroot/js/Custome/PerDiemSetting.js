$(document).ready(function () {

    $(document).on("change", "#CustomerId", function (e) {
        var _url = '/PerDiemSetting/GetCustomerUOMOnly?customerId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#UOMId").empty();
                    $("#UOMId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#UOMId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
                $("#UOMId").empty();
                $("#UOMId").append("<option value>-- Select --</option>");
            }
        });

    });

    $("#SearchText").keypress(function (event) {
        if (event.which == 13) {
            SearchPerDiemSetting();
        }
    });

    $(document).on("submit", "#formPerDiemSetting", function (e) {
        PerDiemSettingValidation();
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
                    window.location.href = "/PerDiemSetting/Index";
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
        var _url = '/PerDiemSetting/PerDiemSettingApproveReject';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: status, reason: txtReason },
            success: function (res) {
                if (res.Code == 200) {
                    $('#PerDiemSettingGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                    $("#txtReason").val("");
                    $("##modal-common").modal('hide');
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, Error: function (err) {
                toastr.error(err, "Error");
            }
        });
        $("#modal-common").modal('hide');
    });

    $("body").on("change", "#Billable", function () {
        if ($('#Billable').val() == 'No') {
            $('#BreakEndTime').removeClass('billRate');
            $('#BillableRate').val('0.00')
            //$("#BillableRate").prop('disabled', true);
            $("#BillableRate").prop('readonly', true);
        }
        else {
            $('#BreakEndTime').addClass('billRate');
            //$("#BillableRate").prop('disabled', false);
            $("#BillableRate").prop('readonly', false);
        }
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#PerDiemSettingGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Name", ColumnName)) {
            grid.showColumn("Name");
        }
        else {
            grid.hideColumn("Name");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("Billable");
        }
        else {
            grid.hideColumn("Billable");
        }
        if (findValueInArray("Per Diem Rate ($)", ColumnName)) {
            grid.showColumn("PayDiemRate");
        }
        else {
            grid.hideColumn("PayDiemRate");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Billable Rate ($)", ColumnName)) {
            grid.showColumn("BillableRate");
        }
        else {
            grid.hideColumn("BillableRate");
        }
        if (findValueInArray("UOM", ColumnName)) {
            grid.showColumn("UOMName");
        }
        else {
            grid.hideColumn("UOMName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();

});

function gridLoadHideColumn() {
    var _url = '/PerDiemSetting/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#PerDiemSettingGrid").data("kendoGrid");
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
                var grid = $("#PerDiemSettingGrid").data("kendoGrid");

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

    var grid = $("#PerDiemSettingGrid").data("kendoGrid");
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
        var _url = '/PerDiemSetting/SaveGridColumnDynamic';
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


function PerDiemSettingApprovedStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PerDiemSetting/PerDiemSettingApprovedStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function BillableStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PerDiemSetting/BillableStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function PerDiemSettingValidation() {
    $("#formPerDiemSetting").validate({
        rules: {
            Name: { required: true, maxlength: 50 },
            Billable: { required: true },
            PayDiemRate: { required: true, min: 1 },
            CustomerId: { required: true },
            /* BillableRate: { required: true, min: 1 },*/
            UOMId: { required: true }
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
    jQuery.validator.addClassRules("billRate", {
        required: true,
    });
}


function PerDimSettingApprove(Id) {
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
    var _url = '/PerDiemSetting/PerDiemSettingApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#PerDiemSettingGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function PerDimSettingReject(Id) {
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
    var _url = '/PerDiemSetting/PerDiemSettingApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ItemCodesGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}



function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchPerDiemSetting() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#PerDiemSettingGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("PerDiemSettingGrid");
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

function deletePerDiemSetting(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/PerDiemSetting/Delete?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#PerDiemSettingGrid').data('kendoGrid').dataSource.read();
                }
                else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


function PerDiemSettingNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemSetting/PerDiemSettingNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemSettingUOMFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemSetting/PerDiemSettingUOMFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemCustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemSetting/PerDiemCustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}